using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HacHo.Editor
{
    /// <summary>
    /// M5: the missing special moves, the two sub-bosses of stages 2 and 3, the boat race, the stilt walk and
    /// Bà Lang's herb quest. Data assets are created only when missing. Ground is not created.
    /// </summary>
    public static class M5QuestBuilder
    {
        private const string AttacksDir = "Assets/_Project/Data/Attacks";
        private const string EnemiesDir = "Assets/_Project/Data/Enemies";
        private const string MiniGamesDir = "Assets/_Project/Data/MiniGames";
        private const string QuestsDir = "Assets/_Project/Data/Quests";
        private const string WhiteSpritePath = "Assets/_Project/Art/Sprites/pixel_white.png";
        private const string InputActionsPath = "Assets/_Project/Input/HacHoControls.inputactions";
        private const string MovementConfigPath = "Assets/_Project/Data/TruongMovementConfig.asset";
        private const string DaoPath = "Assets/_Project/Data/Weapons/Weapon_dao.asset";

        // Same layers as M0SceneBuilder.
        private const int GroundLayer = 6;
        private const int FighterLayer = 7;
        private const int HitboxLayer = 8;
        private const int HurtboxLayer = 9;

        private const float HalfScreen = 12f;
        private const float SpawnOffsetX = 4f;
        private const float EntryHalfWidth = 1.5f;
        private const float PickupRadius = 0.6f;

        [MenuItem("HacHo/M5/Gán đủ 5 chiêu cho Trường")]
        private static void MovesFromMenu()
        {
            var truong = GameObject.Find("Truong");
            var runner = truong != null ? truong.GetComponent<SpecialMoveRunner>() : null;
            if (runner == null)
            {
                Debug.LogError("[HacHo] Không thấy Truong có SpecialMoveRunner trong scene.");
                return;
            }
            BuildMovesInto(runner);
            EditorSceneManager.MarkSceneDirty(runner.gameObject.scene);
        }

        [MenuItem("HacHo/M5/Dựng trùm phụ màn 2 và 3")]
        private static void SubBossesFromMenu()
        {
            var truong = GameObject.Find("Truong");
            var player = truong != null ? truong.GetComponent<PlayerController>() : null;
            var cam = Camera.main != null ? Camera.main.GetComponent<StageCameraController>() : null;
            if (player == null || cam == null)
            {
                Debug.LogError("[HacHo] Hãy mở scene có Truong và camera trước.");
                return;
            }
            // TODO(thiết kế): test placement; the integrator picks the spots in stages 2 and 3.
            BuildDaoDoiInto(null, 100f, cam, player);
            BuildVatLucSiInto(null, 130f, cam, player);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }

        [MenuItem("HacHo/M5/Tạo đua thuyền, cà kheo, thuốc nam")]
        private static void ExtrasFromMenu()
        {
            // TODO(thiết kế): test placement only.
            BuildBoatRaceInto(null, 20f);
            BuildStiltWalkInto(null, 40f);
            BuildHerbQuestInto(null, 55f);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }

        // --- Special moves ---

        /// <summary>Gives the runner all 5 moves. Pages still decide which ones work.</summary>
        public static void BuildMovesInto(SpecialMoveRunner runner, params string[] startingPageIds)
        {
            M2DataBuilder.Content content = M2DataBuilder.EnsureAll();
            if (startingPageIds == null || startingPageIds.Length == 0) startingPageIds = new[] { "trang_1", "trang_4" };
            runner.Configure(M2DataBuilder.Moves(content), startingPageIds);
            EditorUtility.SetDirty(runner);
        }

        // --- Sub-bosses ---

        public static CombatArenaSection BuildDaoDoiInto(Transform parent, float centerX, StageCameraController cam,
            PlayerController player)
        {
            return BuildArena(parent, centerX, cam, player, EnsureDaoDoi(), "Bóng Dao Đôi");
        }

        public static CombatArenaSection BuildVatLucSiInto(Transform parent, float centerX, StageCameraController cam,
            PlayerController player)
        {
            return BuildArena(parent, centerX, cam, player, EnsureVatLucSi(), "Bóng Vật Lực Sĩ");
        }

        private static AttackDef Strike(string id, string name, AttackHeight height, int damage, int startup,
            int active, int recovery, float knockback)
        {
            return M0SceneBuilder.EnsureAttack($"Attack_{id}", id, name, height, damage, startup, active, recovery,
                knockback, 0.25f, false, false, false, 4, 0f, new Vector2(1.5f, 0.85f), new Vector2(1.15f, 1.7f),
                directory: AttacksDir, overwrite: false);
        }

        private static EnemyDef EnsureDaoDoi()
        {
            // Đề xuất: each stab lands more than Truong's 36 invulnerable frames after the one before it.
            AttackDef first = Strike("bdd_dam_1", "Đâm nhát một (Giữa)", AttackHeight.Giua, 8, 24, 4, 14, 3.2f);
            AttackDef second = Strike("bdd_dam_2", "Đâm nhát hai (Giữa)", AttackHeight.Giua, 8, 22, 4, 14, 3.2f);
            AttackDef third = Strike("bdd_dam_chop_do", "Đâm nhát ba (Chớp đỏ)", AttackHeight.ChopDo, 14, 30, 5, 30, 5f);

            string path = EnemiesDir + "/Enemy_bong_dao_doi.asset";
            var existing = AssetDatabase.LoadAssetAtPath<EnemyDef>(path);
            if (existing != null) return existing;

            var def = ScriptableObject.CreateInstance<EnemyDef>();
            def.enemyId = "bong_dao_doi";
            def.displayName = "Bóng Dao Đôi";
            def.archetype = EnemyArchetype.Dao;
            def.dropWeaponId = "dao";
            def.dropWeapon = AssetDatabase.LoadAssetAtPath<WeaponDef>(DaoPath);
            def.maxHealth = 70;
            // TODO(thiết kế): movement, pacing and rest are not in the GDD.
            def.moveSpeedFactor = 0.66f;
            def.preferredRange = 1.8f;
            def.attackRange = 2.2f;
            def.attackCooldownSeconds = 0.6f;
            def.primaryAttack = first;
            def.lungeSpeed = 5f;
            def.accentColor = DongHoPalette.DoSon;
            def.elite = new EliteSettings
            {
                enabled = true,
                pattern = new[]
                {
                    new AttackPatternStep { attack = first, chainNext = true },
                    new AttackPatternStep { attack = second, chainNext = true },
                    new AttackPatternStep { attack = third, chainNext = false }
                },
                breathSeconds = 1.2f,
                throwFinishRatio = 0.5f,
                throwDamage = 20,
                visualScale = 1.15f
            };
            return SaveDef(def, path);
        }

        private static EnemyDef EnsureVatLucSi()
        {
            string path = EnemiesDir + "/Enemy_bong_vat_luc_si.asset";
            var existing = AssetDatabase.LoadAssetAtPath<EnemyDef>(path);
            if (existing != null) return existing;

            var def = ScriptableObject.CreateInstance<EnemyDef>();
            def.enemyId = "bong_vat_luc_si";
            def.displayName = "Bóng Vật Lực Sĩ";
            def.archetype = EnemyArchetype.Vat;
            def.maxHealth = 90;
            // TODO(thiết kế): movement, pacing and rest are not in the GDD.
            def.moveSpeedFactor = 0.55f;
            def.preferredRange = 1.9f;
            def.attackRange = 2.0f;
            def.attackCooldownSeconds = 1.2f;
            def.accentColor = DongHoPalette.DoSon;
            def.elite = new EliteSettings
            {
                enabled = true,
                grabsInRow = 2,
                throwsToWin = 2,
                breathSeconds = 1.6f,
                throwDamage = 45,
                visualScale = 1.25f
            };
            return SaveDef(def, path);
        }

        private static EnemyDef SaveDef(EnemyDef def, string path)
        {
            Directory.CreateDirectory(EnemiesDir);
            AssetDatabase.CreateAsset(def, path);
            return def;
        }

        private static CombatArenaSection BuildArena(Transform parent, float centerX, StageCameraController cam,
            PlayerController player, EnemyDef def, string label)
        {
            var moveConfig = AssetDatabase.LoadAssetAtPath<MovementConfig>(MovementConfigPath);
            var arena = new GameObject("ArenaSection_" + def.enemyId);
            arena.transform.SetParent(parent, false);
            arena.transform.position = new Vector3(centerX, 3f, 0f);
            var trigger = arena.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(20f, 10f);

            GameObject leftWall = Wall("ArenaWall_Left", arena.transform, -HalfScreen);
            GameObject rightWall = Wall("ArenaWall_Right", arena.transform, HalfScreen);
            Box("ArenaMarker_Left", arena.transform, new Vector2(-11.5f, -1.5f), new Vector2(0.25f, 3f), DongHoPalette.VangHoaHoe, -1);
            Box("ArenaMarker_Right", arena.transform, new Vector2(11.5f, -1.5f), new Vector2(0.25f, 3f), DongHoPalette.VangHoaHoe, -1);

            var spawn = new Vector2(centerX + SpawnOffsetX, 0f);
            EnemyBrain brain = BuildFighter(arena.transform, moveConfig, def,
                player != null ? player.transform : null, spawn);
            brain.GetComponent<FighterMotor>().SetWorldBounds(centerX - HalfScreen, centerX + HalfScreen);

            var section = arena.AddComponent<CombatArenaSection>();
            section.SetLabel(label);
            section.Configure(cam, centerX, leftWall, rightWall, new Vector2(centerX - 9.5f, 0f),
                new[] { brain }, new[] { spawn }, player, centerX - 10f);
            return section;
        }

        /// <summary>Same object set-up as the Lính Bóng in the grey-box scene, scaled by the elite settings.</summary>
        private static EnemyBrain BuildFighter(Transform parent, MovementConfig moveConfig, EnemyDef def,
            Transform playerTarget, Vector2 position)
        {
            var go = new GameObject("Arena_" + def.enemyId);
            go.layer = FighterLayer;
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(position.x, position.y, 0f);

            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.gravityScale = 0f;
            var bodyCollider = go.AddComponent<BoxCollider2D>();
            bodyCollider.size = new Vector2(1f, 3f);
            bodyCollider.offset = new Vector2(0f, 1.5f);

            var visual = new GameObject("Visual").transform;
            visual.SetParent(go.transform, false);
            // Set before FighterMotor.SetReferences: the motor remembers this scale.
            visual.localScale = Vector3.one * def.elite.visualScale;

            Box("Outline", visual, new Vector2(0f, 1.5f), new Vector2(1.125f, 3.125f), DongHoPalette.DenThan, 7);
            SpriteRenderer torso = Box("Body_XanhCham", visual, new Vector2(0f, 1.5f), new Vector2(1f, 3f), def.bodyColor, 8);
            Box("VariantSash", visual, new Vector2(0f, 1.3f), new Vector2(1f, 0.35f), def.accentColor, 9);
            Box("FacingEye", visual, new Vector2(0.3125f, 2.5f), new Vector2(0.35f, 0.25f), DongHoPalette.TrangDiep, 9);
            SpriteRenderer telegraph = Box("Telegraph", visual, new Vector2(0f, 3.35f), new Vector2(0.5f, 0.5f), DongHoPalette.VangHoaHoe, 14);
            telegraph.enabled = false;
            SpriteRenderer shield = Box("GuardShield", visual, new Vector2(0.625f, 1.5f), new Vector2(0.22f, 2.4f), DongHoPalette.VangHoaHoe, 13);
            shield.enabled = false;

            var cueIcon = new GameObject("DrumCueIcon");
            cueIcon.transform.SetParent(go.transform, false);
            cueIcon.AddComponent<DrumCueOverheadIcon>().Configure(WhiteSprite(), new Vector3(0f, 3.9f, 0f));

            var health = go.AddComponent<HealthComponent>();
            health.Configure(def.maxHealth, new[] { torso }, usePostHitInvuln: false);

            var hurtbox = new GameObject("Hurtbox");
            hurtbox.layer = HurtboxLayer;
            hurtbox.transform.SetParent(go.transform, false);
            var hurtboxCollider = hurtbox.AddComponent<BoxCollider2D>();
            hurtboxCollider.isTrigger = true;
            hurtboxCollider.size = new Vector2(1f, 3f);
            hurtboxCollider.offset = new Vector2(0f, 1.5f);
            hurtbox.AddComponent<Hurtbox2D>().Configure(health, isPlayer: false);
            Color green = DongHoPalette.XanhLa;
            hurtbox.AddComponent<DebugBoxOverlay>().Configure(WhiteSprite(), new Color(green.r, green.g, green.b, 0.4f), 45, true);

            var hitboxGo = new GameObject("Hitbox");
            hitboxGo.layer = HitboxLayer;
            hitboxGo.transform.SetParent(go.transform, false);
            var hitboxCollider = hitboxGo.AddComponent<BoxCollider2D>();
            hitboxCollider.isTrigger = true;
            hitboxCollider.enabled = false;
            SpriteRenderer slash = Box("SlashFlash", hitboxGo.transform, Vector2.zero, Vector2.one, DongHoPalette.DoSon, 14);
            slash.enabled = false;
            var hitbox = hitboxGo.AddComponent<Hitbox2D>();
            hitbox.SetAttackFlashVisual(slash);
            Color red = DongHoPalette.DoSon;
            hitboxGo.AddComponent<DebugBoxOverlay>().Configure(WhiteSprite(), new Color(red.r, red.g, red.b, 0.55f), 50, true);

            var motor = go.AddComponent<FighterMotor>();
            motor.SetConfig(moveConfig);
            motor.SetReferences(visual, hurtboxCollider);

            var brain = go.AddComponent<EnemyBrain>();
            brain.Configure(def, hitbox, null, visual, telegraph, shield, playerTarget);
            return brain;
        }

        // --- Mini games ---

        public static BoatRaceGame BuildBoatRaceInto(Transform parent, float originX, float groundY = 0f)
        {
            var config = EnsureAsset<BoatRaceConfig>(MiniGamesDir, "BoatRaceConfig");
            GameObject go = MiniGameRoot("MiniGame_DuaThuyen", parent, originX, groundY, out Transform stand);
            var boat = new GameObject("Boat").transform;
            boat.SetParent(go.transform, false);
            boat.localPosition = new Vector3(2f, 0f, 0f);
            Box("Hull", boat, new Vector2(0f, 0.35f), new Vector2(2.4f, 0.5f), DongHoPalette.NauDat, 4);
            Box("Water", go.transform, new Vector2(6f, -0.2f), new Vector2(12f, 0.4f), DongHoPalette.XanhCham, 1);

            var game = go.AddComponent<BoatRaceGame>();
            game.ConfigureEntry(Actions(), EntryHalfWidth);
            game.Configure(config, go.GetComponent<MiniGameRewards>(), boat, stand);
            return game;
        }

        public static StiltWalkGame BuildStiltWalkInto(Transform parent, float originX, float groundY = 0f)
        {
            var config = EnsureAsset<StiltWalkConfig>(MiniGamesDir, "StiltWalkConfig");
            GameObject go = MiniGameRoot("MiniGame_CaKheo", parent, originX, groundY, out Transform stand);
            var walker = new GameObject("Walker").transform;
            walker.SetParent(go.transform, false);
            walker.localPosition = new Vector3(2f, 0f, 0f);
            Box("Stilt_Left", walker, new Vector2(-0.3f, 0.9f), new Vector2(0.15f, 1.8f), DongHoPalette.NauDat, 3);
            Box("Stilt_Right", walker, new Vector2(0.3f, 0.9f), new Vector2(0.15f, 1.8f), DongHoPalette.NauDat, 3);
            Box("Fisher", walker, new Vector2(0f, 2.8f), new Vector2(0.8f, 2f), DongHoPalette.XanhLa, 4);

            var game = go.AddComponent<StiltWalkGame>();
            game.ConfigureEntry(Actions(), EntryHalfWidth);
            game.Configure(config, go.GetComponent<MiniGameRewards>(), walker, stand);
            return game;
        }

        private static GameObject MiniGameRoot(string name, Transform parent, float originX, float groundY,
            out Transform stand)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(originX, groundY, 0f);
            go.AddComponent<MiniGameRewards>();
            Box("EntrySign_Post", go.transform, new Vector2(0f, 1.2f), new Vector2(0.2f, 2.4f), DongHoPalette.NauDat, 0);
            Box("EntrySign_Flag", go.transform, new Vector2(0.6f, 2.1f), new Vector2(1.1f, 0.7f), DongHoPalette.DoSon, 0);
            stand = new GameObject("StandPoint").transform;
            stand.SetParent(go.transform, false);
            return go;
        }

        // --- Herb quest ---

        /// <summary>Bà Lang at originX, the 5 herbs at originX + herbOffsetsX.</summary>
        public static BaLang BuildHerbQuestInto(Transform parent, float originX, float groundY = 0f,
            float[] herbOffsetsX = null)
        {
            var config = EnsureAsset<HerbQuestConfig>(QuestsDir, "HerbQuestConfig");
            var root = new GameObject("M5_ThuocNam").transform;
            root.SetParent(parent, false);

            var go = new GameObject("BaLang");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(originX, groundY, 0f);
            Box("Body", go.transform, new Vector2(0f, 1.3f), new Vector2(0.9f, 2.6f), DongHoPalette.NauDat, 4);
            var baLang = go.AddComponent<BaLang>();
            baLang.Configure(config);

            herbOffsetsX ??= new[] { 4f, 7f, 10f, 13f, 16f };
            for (int i = 0; i < herbOffsetsX.Length; i++)
            {
                var herb = new GameObject("Pickup_cay_" + (i + 1));
                herb.transform.SetParent(root, false);
                herb.transform.position = new Vector3(originX + herbOffsetsX[i], groundY, 0f);
                var trigger = herb.AddComponent<CircleCollider2D>();
                trigger.isTrigger = true;
                trigger.radius = PickupRadius;
                trigger.offset = new Vector2(0f, PickupRadius);
                var visual = new GameObject("Visual").transform;
                visual.SetParent(herb.transform, false);
                Box("Herb", visual, new Vector2(0f, 0.35f), new Vector2(0.5f, 0.7f), DongHoPalette.XanhLa, 6);
                herb.AddComponent<HerbPickup2D>().Configure("cay_" + (i + 1), baLang, visual.gameObject);
            }
            return baLang;
        }

        // --- Helpers ---

        private static Sprite WhiteSprite() => AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSpritePath);

        private static InputActionAsset Actions() => AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);

        private static GameObject Wall(string name, Transform parent, float localX)
        {
            var go = new GameObject(name);
            go.layer = GroundLayer;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(localX, 2f, 0f);
            go.AddComponent<BoxCollider2D>().size = new Vector2(1f, 16f);
            go.SetActive(false);
            return go;
        }

        private static SpriteRenderer Box(string name, Transform parent, Vector2 localPosition, Vector2 size,
            Color color, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(localPosition.x, localPosition.y, 0f);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = WhiteSprite();
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private static T EnsureAsset<T>(string directory, string name) where T : ScriptableObject
        {
            string path = $"{directory}/{name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;

            Directory.CreateDirectory(directory);
            AssetDatabase.Refresh();
            var asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
