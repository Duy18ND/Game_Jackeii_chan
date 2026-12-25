using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HacHo.Editor
{
    /// <summary>
    /// M3-02/M3-04: grey-box village content of stage 1. Data assets are created only when missing.
    /// Ground is not created. The scene needs DrumCueService, TamService and EnemyDirector.
    /// Call EnsureProgress once per scene and pass it to the four builders.
    /// </summary>
    public static class M3VillageBuilder
    {
        private const string DataDir = "Assets/_Project/Data/Village";
        private const string WhiteSpritePath = "Assets/_Project/Art/Sprites/pixel_white.png";
        private const string InputActionsPath = "Assets/_Project/Input/HacHoControls.inputactions";
        private const string GrappleConfigPath = "Assets/_Project/Data/TruongGrappleConfig.asset";
        private const string MovementConfigPath = "Assets/_Project/Data/TruongMovementConfig.asset";
        private const string EnemiesDir = "Assets/_Project/Data/Enemies";

        // Same layers as M0SceneBuilder.
        private const int GroundLayer = 6;
        private const int FighterLayer = 7;
        private const int HitboxLayer = 8;
        private const int HurtboxLayer = 9;

        private const float HalfScreen = 12f;

        [MenuItem("HacHo/M3/Tạo nội dung làng (vào scene đang mở)")]
        private static void BuildFromMenu()
        {
            var truong = GameObject.Find("Truong");
            var player = truong != null ? truong.GetComponent<PlayerController>() : null;
            var cam = Camera.main != null ? Camera.main.GetComponent<StageCameraController>() : null;
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSpritePath);
            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
            var grapple = AssetDatabase.LoadAssetAtPath<GrappleConfig>(GrappleConfigPath);
            var move = AssetDatabase.LoadAssetAtPath<MovementConfig>(MovementConfigPath);
            var guardA = AssetDatabase.LoadAssetAtPath<EnemyDef>(EnemiesDir + "/Enemy_linh_bong_tay_khong.asset");
            var guardB = AssetDatabase.LoadAssetAtPath<EnemyDef>(EnemiesDir + "/Enemy_linh_bong_dao.asset");
            if (player == null || cam == null || sprite == null || actions == null || grapple == null
                || move == null || guardA == null || guardB == null)
            {
                Debug.LogError("[HacHo] Hãy dựng scene Man1_HaDe trước (thiếu Truong, camera hoặc dữ liệu).");
                return;
            }

            GameObject old = GameObject.Find("M3_Village");
            if (old != null) Undo.DestroyObjectImmediate(old);

            var root = new GameObject("M3_Village");
            // TODO(thiết kế): test spots inside the grey-box strip; the integrator picks the real ones.
            VillageProgress progress = EnsureProgress(root.transform, player);
            BuildTutorialInto(root.transform, 8f, sprite, actions, grapple, player, progress);
            BuildContestInto(root.transform, 28f, sprite, actions, grapple, player, progress);
            BuildSideRingInto(root.transform, 50f, sprite, actions, grapple, player, progress);
            BuildRescueInto(root.transform, 90f, sprite, move, guardA, guardB, cam, player, progress);
            Undo.RegisterCreatedObjectUndo(root, "Tạo nội dung làng");
            EditorSceneManager.MarkSceneDirty(root.scene);
        }

        public static VillageProgress EnsureProgress(Transform parent, PlayerController player)
        {
            var go = new GameObject("VillageProgress");
            go.transform.SetParent(parent, false);
            var progress = go.AddComponent<VillageProgress>();
            progress.Configure(player.GetComponent<HealthComponent>());
            return progress;
        }

        public static KeoVatTutorialRing BuildTutorialInto(Transform parent, float originX, Sprite sprite,
            InputActionAsset actions, GrappleConfig normalGrapple, PlayerController player, VillageProgress progress)
        {
            VillageConfig config = EnsureConfig();
            // TODO(thiết kế): "slower than a normal match" numbers: 3 s struggle, weak push, 2.5 s arrow window.
            GrappleConfig slowGrapple = EnsureGrapple("GrappleConfig_keo_vat_tho", normalGrapple, g =>
            {
                g.struggleMinSeconds = 3f;
                g.struggleMaxSeconds = 3f;
                g.enemyPushRatePerSecond = 0.04f;
                g.maxStruggleRounds = 5;
            });
            DifficultyConfig slowTiming = EnsureAsset<DifficultyConfig>(DataDir + "/Difficulty_keo_vat_tho.asset", d =>
            {
                d.easy.sapNgaWindowSeconds = 2.5f;
                d.normal.sapNgaWindowSeconds = 2.5f;
                d.hard.sapNgaWindowSeconds = 2.5f;
            });

            GameObject root = CreateRing("Village_KeoVatTho", parent, originX, sprite);
            FriendlyWrestler elder = BuildWrestler("OngDoVat", root.transform, sprite, 2f, DongHoPalette.NauDat);
            var ring = root.AddComponent<KeoVatTutorialRing>();
            ring.ConfigureRing(actions, config, player, progress, slowGrapple, normalGrapple);
            ring.Configure(elder, slowTiming);
            return ring;
        }

        public static FriendlyMatchRing BuildContestInto(Transform parent, float originX, Sprite sprite,
            InputActionAsset actions, GrappleConfig normalGrapple, PlayerController player, VillageProgress progress)
        {
            GameObject root = CreateRing("Village_ThiVat", parent, originX, sprite);
            FriendlyWrestler one = BuildWrestler("TraiLang_1", root.transform, sprite, 2.5f, DongHoPalette.XanhLa);
            FriendlyWrestler two = BuildWrestler("TraiLang_2", root.transform, sprite, 4.5f, DongHoPalette.VangHoaHoe);
            return AddMatch(root, new[] { one, two }, VillageQuestIds.ThiVat, false, "Thi vật với trai làng",
                actions, normalGrapple, player, progress);
        }

        public static FriendlyMatchRing BuildSideRingInto(Transform parent, float originX, Sprite sprite,
            InputActionAsset actions, GrappleConfig normalGrapple, PlayerController player, VillageProgress progress)
        {
            GameObject root = CreateRing("Village_SoiVatGocGao", parent, originX, sprite);
            Box("GocGao_Trunk", root.transform, sprite, new Vector2(-4f, 3f), new Vector2(1.4f, 6f), DongHoPalette.NauDat, -2);
            Box("GocGao_Crown", root.transform, sprite, new Vector2(-4f, 6.6f), new Vector2(5f, 2f), DongHoPalette.DoSon, -2);
            FriendlyWrestler rival = BuildWrestler("DoVatGocGao", root.transform, sprite, 2.5f, DongHoPalette.XanhCham);
            return AddMatch(root, new[] { rival }, VillageQuestIds.SoiVatGocGao, true, "Sới vật gốc gạo",
                actions, normalGrapple, player, progress);
        }

        /// <summary>The optional wrestling ring of a later stage; questId keeps its reward separate.</summary>
        public static FriendlyMatchRing BuildStageRingInto(Transform parent, float originX, Sprite sprite,
            InputActionAsset actions, GrappleConfig normalGrapple, PlayerController player, VillageProgress progress,
            string objectName, string questId, string title)
        {
            GameObject root = CreateRing(objectName, parent, originX, sprite);
            FriendlyWrestler rival = BuildWrestler("DoVat", root.transform, sprite, 2.5f, DongHoPalette.XanhCham);
            return AddMatch(root, new[] { rival }, questId, true, title, actions, normalGrapple, player, progress);
        }

        /// <summary>One screen-wide locked arena centred on originX with two villagers and two guards each.</summary>
        public static VillagerRescueQuest BuildRescueInto(Transform parent, float originX, Sprite sprite,
            MovementConfig moveConfig, EnemyDef guardA, EnemyDef guardB, StageCameraController cam,
            PlayerController player, VillageProgress progress)
        {
            VillageConfig config = EnsureConfig();

            var root = new GameObject("Village_CuuDanLang");
            root.transform.SetParent(parent, false);

            var arenaGo = new GameObject("ArenaSection_CuuDanLang");
            arenaGo.transform.SetParent(root.transform, false);
            arenaGo.transform.position = new Vector3(originX, 3f, 0f);
            var trigger = arenaGo.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(20f, 10f);
            GameObject leftWall = CreateWall("ArenaWall_Left", arenaGo.transform, -HalfScreen);
            GameObject rightWall = CreateWall("ArenaWall_Right", arenaGo.transform, HalfScreen);

            // TODO(thiết kế): guard mix and spots are not specified.
            EnemyDef[] defs = { guardA, guardB, guardA, guardB };
            float[] offsets = { -0.5f, 2.5f, 5.5f, 8.5f };
            var guards = new EnemyBrain[defs.Length];
            var spawns = new Vector2[defs.Length];
            for (int i = 0; i < defs.Length; i++)
            {
                spawns[i] = new Vector2(originX + offsets[i], 0f);
                guards[i] = BuildGuard($"Guard_{i + 1}_{defs[i].enemyId}", arenaGo.transform, sprite, moveConfig,
                    defs[i], player.transform, spawns[i]);
                guards[i].GetComponent<FighterMotor>().SetWorldBounds(originX - HalfScreen, originX + HalfScreen);
            }

            var section = arenaGo.AddComponent<CombatArenaSection>();
            section.SetLabel("Cứu dân làng");
            section.Configure(cam, originX, leftWall, rightWall, new Vector2(originX - 9.5f, 0f), guards, spawns,
                player, originX - 10f);

            // Villagers sit outside the arena object: they stay visible after it is switched off.
            var groups = new[]
            {
                new HostageGroup
                {
                    villager = BuildVillager("DanLang_1", root.transform, sprite, originX + 1f),
                    guards = new[] { guards[0], guards[1] }
                },
                new HostageGroup
                {
                    villager = BuildVillager("DanLang_2", root.transform, sprite, originX + 7f),
                    guards = new[] { guards[2], guards[3] }
                }
            };

            var quest = root.AddComponent<VillagerRescueQuest>();
            quest.Configure(config, groups, section, player, progress);
            return quest;
        }

        private static FriendlyMatchRing AddMatch(GameObject root, FriendlyWrestler[] wrestlers, string questId,
            bool payCoins, string title, InputActionAsset actions, GrappleConfig normalGrapple,
            PlayerController player, VillageProgress progress)
        {
            VillageConfig config = EnsureConfig();
            GrappleConfig friendly = EnsureGrapple("GrappleConfig_keo_hoi", normalGrapple, null);
            var ring = root.AddComponent<FriendlyMatchRing>();
            ring.ConfigureRing(actions, config, player, progress, friendly, normalGrapple);
            ring.Configure(wrestlers, questId, payCoins, title);
            return ring;
        }

        private static VillageConfig EnsureConfig() => EnsureAsset<VillageConfig>(DataDir + "/VillageConfig.asset", null);

        /// <summary>A copy of the normal grapple tuning with no throw damage.</summary>
        private static GrappleConfig EnsureGrapple(string name, GrappleConfig source, System.Action<GrappleConfig> change)
        {
            string path = $"{DataDir}/{name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<GrappleConfig>(path);
            if (existing != null) return existing;

            Directory.CreateDirectory(DataDir);
            AssetDatabase.Refresh();
            GrappleConfig copy = source != null ? Object.Instantiate(source) : ScriptableObject.CreateInstance<GrappleConfig>();
            copy.name = name;
            copy.playerFailedThrowDamage = 0;
            copy.enemyGrabThrowDamage = 0;
            change?.Invoke(copy);
            AssetDatabase.CreateAsset(copy, path);
            return copy;
        }

        private static T EnsureAsset<T>(string path, System.Action<T> init) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;

            Directory.CreateDirectory(DataDir);
            AssetDatabase.Refresh();
            var asset = ScriptableObject.CreateInstance<T>();
            init?.Invoke(asset);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static GameObject CreateRing(string name, Transform parent, float originX, Sprite sprite)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(originX, 0f, 0f);
            Box("SoiVat", root.transform, sprite, new Vector2(1.5f, 0.04f), new Vector2(10f, 0.08f), DongHoPalette.VangHoaHoe, 3);
            Box("Flag_Post", root.transform, sprite, new Vector2(0f, 1.2f), new Vector2(0.2f, 2.4f), DongHoPalette.NauDat, 0);
            Box("Flag", root.transform, sprite, new Vector2(0.6f, 2.1f), new Vector2(1.1f, 0.7f), DongHoPalette.DoSon, 0);
            return root;
        }

        private static FriendlyWrestler BuildWrestler(string name, Transform parent, Sprite sprite, float localX, Color color)
        {
            var go = new GameObject(name);
            go.layer = FighterLayer;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(localX, 0f, 0f);

            // Only for the grab search: no Hurtbox, so strikes pass him by.
            var body = go.AddComponent<BoxCollider2D>();
            body.isTrigger = true;
            body.size = new Vector2(1f, 3f);
            body.offset = new Vector2(0f, 1.5f);

            Transform visual = BuildBody(go.transform, sprite, color, out SpriteRenderer torso);
            go.AddComponent<HealthComponent>().Configure(100, new[] { torso });
            AddCueIcon(go.transform, sprite);
            var wrestler = go.AddComponent<FriendlyWrestler>();
            wrestler.Configure(visual);
            return wrestler;
        }

        private static VillagerHostage BuildVillager(string name, Transform parent, Sprite sprite, float x)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, 0f, 0f);

            Transform visual = BuildBody(go.transform, sprite, DongHoPalette.TrangDiep, out SpriteRenderer torso);
            var health = go.AddComponent<HealthComponent>();
            health.Configure(1, new[] { torso });

            var hurtboxGo = new GameObject("Hurtbox");
            hurtboxGo.layer = HurtboxLayer;
            hurtboxGo.transform.SetParent(go.transform, false);
            var hurtbox = hurtboxGo.AddComponent<BoxCollider2D>();
            hurtbox.isTrigger = true;
            hurtbox.size = new Vector2(1f, 3f);
            hurtbox.offset = new Vector2(0f, 1.5f);

            // Hurtbox2D looks up the protection on the health owner, so the villager goes on first.
            var villager = go.AddComponent<VillagerHostage>();
            villager.Configure(visual, hurtbox);
            hurtboxGo.AddComponent<Hurtbox2D>().Configure(health, isPlayer: false);
            return villager;
        }

        private static Transform BuildBody(Transform parent, Sprite sprite, Color color, out SpriteRenderer torso)
        {
            var visual = new GameObject("Visual").transform;
            visual.SetParent(parent, false);
            Box("Outline", visual, sprite, new Vector2(0f, 1.5f), new Vector2(1.125f, 3.125f), DongHoPalette.DenThan, 7);
            torso = Box("Body", visual, sprite, new Vector2(0f, 1.5f), new Vector2(1f, 3f), color, 8);
            return visual;
        }

        // Its own child: the icon moves the object it sits on to the overhead offset.
        private static void AddCueIcon(Transform fighter, Sprite sprite)
        {
            var icon = new GameObject("DrumCueIcon");
            icon.transform.SetParent(fighter, false);
            icon.AddComponent<DrumCueOverheadIcon>().Configure(sprite, new Vector3(0f, 3.9f, 0f));
        }

        /// <summary>Same object set-up as M0SceneBuilder.BuildLinhBongEnemy, without the mud ball variant.</summary>
        private static EnemyBrain BuildGuard(string name, Transform parent, Sprite sprite, MovementConfig moveConfig,
            EnemyDef def, Transform playerTarget, Vector2 pos)
        {
            var go = new GameObject(name);
            go.layer = FighterLayer;
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);

            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.gravityScale = 0f;

            var bodyCol = go.AddComponent<BoxCollider2D>();
            bodyCol.size = new Vector2(1f, 3f);
            bodyCol.offset = new Vector2(0f, 1.5f);

            Transform visual = BuildBody(go.transform, sprite, def.bodyColor, out SpriteRenderer torso);
            Box("VariantSash", visual, sprite, new Vector2(0f, 1.3f), new Vector2(1f, 0.35f), def.accentColor, 9);
            Box("FacingEye", visual, sprite, new Vector2(0.3125f, 2.5f), new Vector2(0.35f, 0.25f), DongHoPalette.TrangDiep, 9);
            SpriteRenderer telegraph = Box("Telegraph", visual, sprite, new Vector2(0f, 3.35f), new Vector2(0.5f, 0.5f), DongHoPalette.VangHoaHoe, 14);
            telegraph.enabled = false;
            SpriteRenderer shield = Box("GuardShield", visual, sprite, new Vector2(0.625f, 1.5f), new Vector2(0.22f, 2.4f), DongHoPalette.VangHoaHoe, 13);
            shield.enabled = false;

            AddCueIcon(go.transform, sprite);

            var health = go.AddComponent<HealthComponent>();
            health.Configure(def.maxHealth, new[] { torso }, usePostHitInvuln: false);

            var hurtboxGo = new GameObject("Hurtbox");
            hurtboxGo.layer = HurtboxLayer;
            hurtboxGo.transform.SetParent(go.transform, false);
            var hurtboxCol = hurtboxGo.AddComponent<BoxCollider2D>();
            hurtboxCol.isTrigger = true;
            hurtboxCol.size = new Vector2(1f, 3f);
            hurtboxCol.offset = new Vector2(0f, 1.5f);
            hurtboxGo.AddComponent<Hurtbox2D>().Configure(health, isPlayer: false);
            Color green = DongHoPalette.XanhLa;
            hurtboxGo.AddComponent<DebugBoxOverlay>().Configure(sprite, new Color(green.r, green.g, green.b, 0.40f), 45, true);

            var hitboxGo = new GameObject("Hitbox");
            hitboxGo.layer = HitboxLayer;
            hitboxGo.transform.SetParent(go.transform, false);
            var hitboxCol = hitboxGo.AddComponent<BoxCollider2D>();
            hitboxCol.isTrigger = true;
            hitboxCol.enabled = false;
            SpriteRenderer slash = Box("SlashFlash", hitboxGo.transform, sprite, Vector2.zero, Vector2.one, DongHoPalette.DoSon, 14);
            slash.enabled = false;
            var hitbox = hitboxGo.AddComponent<Hitbox2D>();
            hitbox.SetAttackFlashVisual(slash);
            Color red = DongHoPalette.DoSon;
            hitboxGo.AddComponent<DebugBoxOverlay>().Configure(sprite, new Color(red.r, red.g, red.b, 0.55f), 50, true);

            var motor = go.AddComponent<FighterMotor>();
            motor.SetConfig(moveConfig);
            motor.SetReferences(visual, hurtboxCol);

            var brain = go.AddComponent<EnemyBrain>();
            brain.Configure(def, hitbox, null, visual, telegraph, shield, playerTarget);
            return brain;
        }

        private static GameObject CreateWall(string name, Transform parent, float localX)
        {
            var go = new GameObject(name);
            go.layer = GroundLayer;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(localX, 2f, 0f);
            go.AddComponent<BoxCollider2D>().size = new Vector2(1f, 16f);
            go.SetActive(false);
            return go;
        }

        private static SpriteRenderer Box(string name, Transform parent, Sprite sprite, Vector2 localPosition,
            Vector2 size, Color color, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(localPosition.x, localPosition.y, 0f);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }
    }
}
