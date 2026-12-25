using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HacHo.Editor
{
    /// <summary>
    /// M6-02, M6-03, M6-05: grey-box tide zone, Lão Cà Kheo arena, salt workers, page 4 keeper and page 5 of stage 3.
    /// Everything stands on flat ground at groundY, which is not created here. Data assets are created only when missing.
    /// </summary>
    public static class M6StageBuilder
    {
        private const string BossesDir = "Assets/_Project/Data/Bosses";
        private const string StagesDir = "Assets/_Project/Data/Stages";
        private const string WhiteSpritePath = "Assets/_Project/Art/Sprites/pixel_white.png";
        private const string MovementConfigPath = "Assets/_Project/Data/TruongMovementConfig.asset";
        private const string RootName = "M6_ConMuoi";

        private const int GroundLayer = 6;
        private const int FighterLayer = 7;
        private const int HitboxLayer = 8;
        private const int HurtboxLayer = 9;

        private const float HalfWidth = 12f; // one 24-unit screen
        private const float WallThickness = 1f;

        /// <summary>What BuildInto made, for the integrator's hooks.</summary>
        public struct Parts
        {
            public GameObject root;
            public SaltWorkerRescue rescue;
            public TideDirector tide;
            public LaoCaKheoArenaSection bossArena;
            public PagePickup2D page5;
        }

        [MenuItem("HacHo/M6/Dựng thủy triều, Lão Cà Kheo, trang 4 và 5 vào scene đang mở", priority = 60)]
        private static void BuildIntoOpenScene()
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSpritePath);
            var moveConfig = AssetDatabase.LoadAssetAtPath<MovementConfig>(MovementConfigPath);
            var player = FindInOpenScene<PlayerController>();
            var cam = FindInOpenScene<StageCameraController>();
            if (sprite == null || moveConfig == null || player == null || cam == null)
            {
                Debug.LogError("[HacHo] Thiếu Trường, camera hoặc dữ liệu M1: chạy menu dựng Man1_HaDe trước.");
                return;
            }

            GameObject old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);

            float originX = SceneView.lastActiveSceneView != null ? Mathf.Round(SceneView.lastActiveSceneView.pivot.x) : 0f;
            var rescueArena = FindInOpenScene<CombatArenaSection>();
            BuildInto(null, originX, sprite, moveConfig, cam, player, M2DataBuilder.EnsureAll().gayTre, rescueArena);
            EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            Debug.Log($"[HacHo] Đã dựng phần Cồn Muối từ x = {originX}, cần nền phẳng 110 đơn vị. "
                + (rescueArena != null ? $"Diêm dân được cứu khi sạch địch ở '{rescueArena.name}'." : "Chưa có đoạn khóa nào để cứu diêm dân."));
        }

        private static T FindInOpenScene<T>() where T : Component
        {
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                T found = root.GetComponentInChildren<T>(true);
                if (found != null) return found;
            }
            return null;
        }

        /// <summary>
        /// All of it in stage order over 110 units: workers, mangrove, keeper, boss, salt store. rescueArena is the
        /// wave that guards the workers. List every other lockable section of the stage in otherLockSections.
        /// </summary>
        public static Parts BuildInto(Transform parent, float originX, Sprite sprite, MovementConfig moveConfig,
            StageCameraController cam, PlayerController player, WeaponDef gayTre, CombatArenaSection rescueArena,
            params MonoBehaviour[] otherLockSections)
        {
            var parts = new Parts { root = new GameObject(RootName) };
            Transform root = parts.root.transform;
            root.SetParent(parent, false);

            parts.rescue = BuildSaltWorkersInto(root, originX, sprite, rescueArena, player);
            parts.bossArena = BuildBossArenaInto(root, originX + 72f, sprite, moveConfig, cam, player, gayTre);

            var sections = new MonoBehaviour[otherLockSections.Length + 2];
            sections[0] = rescueArena;
            sections[1] = parts.bossArena;
            otherLockSections.CopyTo(sections, 2);
            parts.tide = BuildTideDirectorInto(root, sections);

            BuildMangroveInto(root, originX + 8f, sprite, parts.tide, player);
            BuildPageKeeperInto(root, originX + 54f, sprite, parts.rescue, player);
            parts.page5 = BuildSaltStoreInto(root, originX + 90f, sprite, parts.tide, player);
            return parts;
        }

        // --- Tide ---

        /// <summary>One per stage. The tide stands still while any listed section is locked.</summary>
        public static TideDirector BuildTideDirectorInto(Transform parent, MonoBehaviour[] lockSections)
        {
            var go = new GameObject("TideDirector");
            go.transform.SetParent(parent, false);
            var director = go.AddComponent<TideDirector>();
            director.Configure(EnsureAsset<TideConfig>(StagesDir, "TideConfig"), lockSections);
            return director;
        }

        /// <summary>3b: roots and bridges over a mudflat, TideLayout.MangroveWidth wide from its left edge originX.</summary>
        public static TideZone BuildMangroveInto(Transform parent, float originX, Sprite sprite, TideDirector director,
            PlayerController player, float groundY = 0f)
        {
            Transform root = NewRoot("TideZone_RungSuVet", parent, originX, groundY);
            foreach (float[] r in TideLayout.Roots) BuildSolid("ReSuVet", root, sprite, r[0], r[1], 0f, TideLayout.RootTop, DongHoPalette.XanhLa);
            foreach (float[] b in TideLayout.Bridges) BuildSolid("CauGo", root, sprite, b[0], b[1], TideLayout.BridgeTop - TideLayout.Thickness, TideLayout.BridgeTop, DongHoPalette.NauDat);

            float left = TideLayout.Roots[0][0];
            float right = TideLayout.Roots[TideLayout.Roots.Length - 1][1];
            CreateBox("BaiBun", root, sprite, new Vector2((left + right) * 0.5f, 0.05f), new Vector2(right - left, 0.1f), DongHoPalette.NauBun, 3);
            return BuildZone(root, sprite, director, player, left, right, TideLayout.MangroveHighWater, muddy: true);
        }

        /// <summary>3e: board the raft at low water, ride the tide up to the beam, take page 5.</summary>
        public static PagePickup2D BuildSaltStoreInto(Transform parent, float originX, Sprite sprite, TideDirector director,
            PlayerController player, float groundY = 0f)
        {
            Transform root = NewRoot("TideZone_KhoMuoi", parent, originX, groundY);
            TideZone zone = BuildZone(root, sprite, director, player, TideLayout.StoreWaterLeft, TideLayout.StoreWaterRight,
                TideLayout.StoreHighWater, muddy: false);
            BuildSolid("XaNha", root, sprite, TideLayout.BeamLeft, TideLayout.BeamRight,
                TideLayout.BeamTop - TideLayout.Thickness, TideLayout.BeamTop, DongHoPalette.NauDat);

            BoxCollider2D raftBox = BuildSolid("BeNoi", root, sprite, TideLayout.RaftLeft, TideLayout.RaftRight, 0f,
                TideLayout.RaftRestTop, DongHoPalette.VangHoaHoe);
            var body = raftBox.gameObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            raftBox.gameObject.AddComponent<TideRaft>().Configure(zone, player.GetComponent<FighterMotor>(),
                groundY + TideLayout.RaftRestTop, TideLayout.RaftFreeboard);

            return M3CompanionBuilder.BuildPagePickupInto(root, originX + TideLayout.PageX, 5, groundY + TideLayout.BeamTop);
        }

        private static TideZone BuildZone(Transform root, Sprite sprite, TideDirector director, PlayerController player,
            float left, float right, float highWater, bool muddy)
        {
            float width = right - left;
            float middle = (left + right) * 0.5f;
            Vector2 origin = root.position;

            SpriteRenderer waterBox = CreateBox("Nuoc", root, sprite, new Vector2(middle, 0f), new Vector2(width, 0.01f), WithAlpha(DongHoPalette.XanhCham, 0.6f), 20);
            waterBox.enabled = false;
            SpriteRenderer line = CreateBox("VachBaoNuoc", root, sprite, new Vector2(middle, highWater), new Vector2(width, 0.08f), DongHoPalette.TrangDiep, 21);
            line.enabled = false;
            var water = root.gameObject.AddComponent<TideWater>();
            water.Configure(waterBox, origin.y);

            var source = root.gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;

            var zone = root.gameObject.AddComponent<TideZone>();
            zone.Configure(director, player, origin.x + left, origin.x + right, origin.y, origin.y + highWater, muddy,
                new Vector2(origin.x + left - 1f, origin.y), water, line, source);
            return zone;
        }

        // --- Rescue and pages ---

        /// <summary>Three workers around originX. They are saved when arena (their guards) is cleared.</summary>
        public static SaltWorkerRescue BuildSaltWorkersInto(Transform parent, float originX, Sprite sprite,
            CombatArenaSection arena, PlayerController player, float groundY = 0f)
        {
            Transform root = NewRoot("CuuDiemDan", parent, originX, groundY);
            var workers = new Transform[3];
            for (int i = 0; i < workers.Length; i++)
            {
                workers[i] = NewRoot("DiemDan_" + (i + 1), root, originX + (i - 1) * 1.4f, groundY);
                BuildPerson(workers[i], sprite, DongHoPalette.TrangDiep, 0f);
            }

            var rescue = root.gameObject.AddComponent<SaltWorkerRescue>();
            rescue.Configure(arena, player.GetComponent<HealthComponent>(), workers);
            return rescue;
        }

        /// <summary>3c: a fisherman on stilts; page 4 appears next to him after the rescue.</summary>
        public static PageKeeper BuildPageKeeperInto(Transform parent, float originX, Sprite sprite, SaltWorkerRescue rescue,
            PlayerController player, float groundY = 0f)
        {
            Transform root = NewRoot("DanChai_GiuTrang4", parent, originX, groundY);
            BuildStilts(root, sprite);
            BuildPerson(root, sprite, DongHoPalette.XanhLa, LaoCaKheoBrain.StiltHeight);
            PagePickup2D page = M3CompanionBuilder.BuildPagePickupInto(root, originX + 2f, 4, groundY);

            var keeper = root.gameObject.AddComponent<PageKeeper>();
            keeper.Configure(rescue, page, player.transform);
            return keeper;
        }

        // --- Boss ---

        /// <summary>3d: the locked arena, 24 units of flat ground around centerX. Hook OnCleared for save and story.</summary>
        public static LaoCaKheoArenaSection BuildBossArenaInto(Transform parent, float centerX, Sprite sprite,
            MovementConfig moveConfig, StageCameraController cam, PlayerController player, WeaponDef gayTre, float groundY = 0f)
        {
            Transform arena = NewRoot("BossArena_LaoCaKheo", parent, centerX, groundY);
            var trigger = arena.gameObject.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(20f, 10f);
            trigger.offset = new Vector2(0f, 5f);

            BoxCollider2D leftWall = CreateWall("ArenaWall_Left", arena, -HalfWidth);
            BoxCollider2D rightWall = CreateWall("ArenaWall_Right", arena, HalfWidth);

            var bossSpawn = new Vector2(centerX + 5f, groundY);
            LaoCaKheoBrain boss = BuildBoss(arena, sprite, moveConfig, player, bossSpawn, centerX);

            SpriteRenderer waterBox = CreateBox("NuocTrieu", arena, sprite, Vector2.zero, new Vector2(HalfWidth * 2f, 0.01f), WithAlpha(DongHoPalette.XanhCham, 0.6f), 20);
            waterBox.enabled = false;
            var water = arena.gameObject.AddComponent<TideWater>();
            water.Configure(waterBox, groundY);

            var bar = arena.gameObject.AddComponent<BossHealthBarUI>();
            bar.SetBoss(boss.GetComponent<BossPhaseController>());
            bar.enabled = false;
            arena.gameObject.AddComponent<LaoCaKheoHud>().Configure(boss);

            var section = arena.gameObject.AddComponent<LaoCaKheoArenaSection>();
            section.Configure(cam, centerX, centerX - 10f, new Vector2(centerX - 9.5f, groundY), leftWall, rightWall,
                player, boss, bossSpawn, bar, water, gayTre, sprite);
            return section;
        }

        private static LaoCaKheoBrain BuildBoss(Transform parent, Sprite sprite, MovementConfig moveConfig,
            PlayerController player, Vector2 position, float centerX)
        {
            BossDef def = EnsureBossDef();
            LaoCaKheoConfig config = EnsureConfig();
            var size = new Vector2(moveConfig.standingWidth, moveConfig.standingHeight);

            GameObject go = NewRoot("LaoCaKheo", parent, position.x, position.y).gameObject;
            go.layer = FighterLayer;
            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.gravityScale = 0f;
            var bodyCollider = go.AddComponent<BoxCollider2D>();
            bodyCollider.size = size;
            bodyCollider.offset = new Vector2(0f, size.y * 0.5f);

            Transform visual = NewRoot("Visual", go.transform, position.x, position.y);
            GameObject stilts = BuildStilts(visual, sprite);
            Transform rider = NewRoot("Rider", visual, position.x, position.y + LaoCaKheoBrain.StiltHeight);
            SpriteRenderer torso = BuildPerson(rider, sprite, DongHoPalette.NauBun, 0f);
            CreateBox("Staff_Con", rider, sprite, new Vector2(1.1f, 1.7f), new Vector2(3.2f, 0.18f), DongHoPalette.DenThan, 12);
            SpriteRenderer telegraph = CreateBox("Telegraph", rider, sprite, new Vector2(0f, 3.6f), new Vector2(0.5f, 0.5f), DongHoPalette.DoSon, 14);
            telegraph.enabled = false;

            var health = go.AddComponent<HealthComponent>();
            health.Configure(def.maxHealth, new[] { torso }, usePostHitInvuln: false);

            var hurtboxGo = NewRoot("Hurtbox", go.transform, position.x, position.y).gameObject;
            hurtboxGo.layer = HurtboxLayer;
            var hurtbox = hurtboxGo.AddComponent<BoxCollider2D>();
            hurtbox.isTrigger = true;
            hurtbox.size = config.stiltHurtboxSize;
            hurtbox.offset = new Vector2(0f, config.stiltHurtboxSize.y * 0.5f);
            hurtboxGo.AddComponent<Hurtbox2D>().Configure(health, isPlayer: false);
            hurtboxGo.AddComponent<DebugBoxOverlay>().Configure(sprite, WithAlpha(DongHoPalette.XanhLa, 0.4f), 45, true);

            var hitboxGo = NewRoot("Hitbox", go.transform, position.x, position.y).gameObject;
            hitboxGo.layer = HitboxLayer;
            var hitboxCollider = hitboxGo.AddComponent<BoxCollider2D>();
            hitboxCollider.isTrigger = true;
            hitboxCollider.enabled = false;
            SpriteRenderer flash = CreateBox("SlashFlash", hitboxGo.transform, sprite, Vector2.zero, Vector2.one, DongHoPalette.DoSon, 14);
            flash.enabled = false;
            var hitbox = hitboxGo.AddComponent<Hitbox2D>();
            hitbox.SetAttackFlashVisual(flash);
            hitboxGo.AddComponent<DebugBoxOverlay>().Configure(sprite, WithAlpha(DongHoPalette.DoSon, 0.55f), 50, true);

            float inner = HalfWidth - WallThickness * 0.5f;
            var motor = go.AddComponent<FighterMotor>();
            motor.SetConfig(moveConfig);
            motor.SetReferences(visual, null); // the brain sizes the hurtbox: stilts, then the whole body
            motor.SetWorldBounds(centerX - inner, centerX + inner);

            go.AddComponent<BossPhaseController>().Configure(def);
            var brain = go.AddComponent<LaoCaKheoBrain>();
            float standInner = inner - size.x * 0.5f;
            brain.Configure(config, player, hitbox, hurtbox, visual, rider, stilts, telegraph, centerX - standInner, centerX + standInner);
            return brain;
        }

        // --- Grey-box parts ---

        /// <summary>World position in, so nested roots do not depend on where parent stands.</summary>
        private static Transform NewRoot(string name, Transform parent, float x, float y)
        {
            Transform t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.position = new Vector3(x, y, 0f);
            return t;
        }

        private static SpriteRenderer BuildPerson(Transform parent, Sprite sprite, Color color, float feetY)
        {
            CreateBox("Outline", parent, sprite, new Vector2(0f, feetY + 1.5f), new Vector2(1.125f, 3.125f), DongHoPalette.DenThan, 7);
            SpriteRenderer body = CreateBox("Body", parent, sprite, new Vector2(0f, feetY + 1.5f), new Vector2(1f, 3f), color, 8);
            CreateBox("FacingEye", parent, sprite, new Vector2(0.31f, feetY + 2.5f), new Vector2(0.35f, 0.25f), DongHoPalette.VangHoaHoe, 9);
            return body;
        }

        private static GameObject BuildStilts(Transform parent, Sprite sprite)
        {
            var stilts = new GameObject("CaKheo");
            stilts.transform.SetParent(parent, false);
            const float length = LaoCaKheoBrain.StiltHeight + 0.6f;
            CreateBox("Left", stilts.transform, sprite, new Vector2(-0.4f, length * 0.5f), new Vector2(0.18f, length), DongHoPalette.VangHoaHoe, 6);
            CreateBox("Right", stilts.transform, sprite, new Vector2(0.4f, length * 0.5f), new Vector2(0.18f, length), DongHoPalette.VangHoaHoe, 10);
            return stilts;
        }

        /// <summary>Walkable box between left and right, local to parent; the size is on the collider, not the scale.</summary>
        private static BoxCollider2D BuildSolid(string name, Transform parent, Sprite sprite, float left, float right,
            float bottom, float top, Color color)
        {
            var go = new GameObject(name) { layer = GroundLayer };
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3((left + right) * 0.5f, (bottom + top) * 0.5f, 0f);
            var size = new Vector2(right - left, top - bottom);
            var box = go.AddComponent<BoxCollider2D>();
            box.size = size;
            CreateBox("Visual", go.transform, sprite, Vector2.zero, size, color, 4);
            return box;
        }

        private static BoxCollider2D CreateWall(string name, Transform parent, float localX)
        {
            var go = new GameObject(name) { layer = GroundLayer };
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(localX, 5f, 0f);
            var wall = go.AddComponent<BoxCollider2D>();
            wall.size = new Vector2(WallThickness, 16f);
            wall.enabled = false;
            return wall;
        }

        private static SpriteRenderer CreateBox(string name, Transform parent, Sprite sprite, Vector2 localPosition, Vector2 size,
            Color color, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var box = go.AddComponent<SpriteRenderer>();
            box.sprite = sprite;
            box.color = color;
            box.sortingOrder = sortingOrder;
            return box;
        }

        private static Color WithAlpha(Color color, float alpha) => new Color(color.r, color.g, color.b, alpha);

        // --- Data assets, created only when missing ---

        private static T EnsureAsset<T>(string directory, string assetName) where T : ScriptableObject
        {
            string path = $"{directory}/{assetName}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;

            asset = ScriptableObject.CreateInstance<T>();
            Directory.CreateDirectory(directory);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static BossDef EnsureBossDef()
        {
            string path = $"{BossesDir}/Boss_lao_ca_kheo.asset";
            var asset = AssetDatabase.LoadAssetAtPath<BossDef>(path);
            if (asset != null) return asset;

            asset = ScriptableObject.CreateInstance<BossDef>();
            asset.bossId = "lao_ca_kheo";
            asset.displayName = "Lão Cà Kheo";
            asset.maxHealth = 150;
            // His phases follow Vững, not HP (LaoCaKheoFight), so the HP bar has no phase mark.
            asset.phases = new[] { new BossPhase { phaseName = "Pha 1", startHpRatio = 1f } };
            Directory.CreateDirectory(BossesDir);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static LaoCaKheoConfig EnsureConfig()
        {
            var asset = EnsureAsset<LaoCaKheoConfig>(BossesDir, "LaoCaKheoConfig");
            if (asset.boCon != null) return asset;

            StaffAttackSpec spec = LaoCaKheoAttackSpecs.BoCon;
            asset.boCon = M0SceneBuilder.EnsureAttack($"Attack_{spec.AttackId}", spec.AttackId, spec.DisplayName, spec.Height,
                spec.Damage, spec.StartupFrames, spec.ActiveFrames, spec.RecoveryFrames, spec.KnockbackSpeed, spec.HitstunSeconds,
                spec.IsHeavy, breaksGuard: false, knocksDown: false, hitstopFrames: 8, screenShake: 0.14f,
                spec.HitboxSize, spec.HitboxOffset, overwrite: false);
            EditorUtility.SetDirty(asset);
            return asset;
        }
    }
}
