using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HacHo.Editor
{
    /// <summary>
    /// M5-01 and M5-03: grey-box boat row and the Thủy Xà arena. Assets are created only when missing. Both need a
    /// hole in the ground over their whole length: nothing on the Ground layer except the boats.
    /// </summary>
    public static class M5BossBuilder
    {
        private const string BossesDir = "Assets/_Project/Data/Bosses";
        private const string StagesDir = "Assets/_Project/Data/Stages";
        private const string WhiteSpritePath = "Assets/_Project/Art/Sprites/pixel_white.png";
        private const string MovementConfigPath = "Assets/_Project/Data/TruongMovementConfig.asset";
        private const string RowName = "BoatRow";
        private const string ArenaName = "BossArena_ThuyXa";

        private const int GroundLayer = 6;
        private const int FighterLayer = 7;
        private const int HitboxLayer = 8;
        private const int HurtboxLayer = 9;

        private const float HullHeight = 0.8f;
        private const float WallThickness = 1f;
        private const float WaterDepth = 6f;

        [MenuItem("HacHo/M5/Dựng dãy thuyền và trùm Thủy Xà vào scene đang mở", priority = 40)]
        private static void BuildIntoOpenScene()
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSpritePath);
            var moveConfig = AssetDatabase.LoadAssetAtPath<MovementConfig>(MovementConfigPath);
            var player = FindInOpenScene<PlayerController>();
            var cam = FindInOpenScene<StageCameraController>();
            if (sprite == null || moveConfig == null || player == null || cam == null)
            {
                Debug.LogError("[HacHo] Thiếu Trường, camera hoặc dữ liệu: chạy menu dựng Man1_HaDe trước.");
                return;
            }

            foreach (string name in new[] { RowName, ArenaName })
            {
                GameObject old = GameObject.Find(name);
                if (old != null) Object.DestroyImmediate(old);
            }

            float originX = SceneView.lastActiveSceneView != null ? Mathf.Round(SceneView.lastActiveSceneView.pivot.x) : 0f;
            BoatRow2D row = BuildBoatRowInto(null, originX, 4, sprite);
            BuildThuyXaArenaInto(null, row.MaxX - ThuyXaArenaLayout.TruongBoatMinX, sprite, moveConfig, cam, player,
                M2DataBuilder.EnsureAll().xich);
            EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            Debug.Log($"[HacHo] Đã dựng dãy thuyền từ x = {originX} và trùm Thủy Xà. Cần khoét nền suốt đoạn này.");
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

        [MenuItem("HacHo/M5/Tạo dữ liệu thuyền và Thủy Xà còn thiếu", priority = 41)]
        private static void CreateMissingData()
        {
            EnsureBoatConfig();
            EnsureBossDef();
            EnsureConfig();
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// Boats with a water gap before, between and after them. The ground before must end at originX; what comes
        /// next starts at the returned row's MaxX. For an enemy on a boat call row.Boats[i].Confine(motor).
        /// </summary>
        public static BoatRow2D BuildBoatRowInto(Transform parent, float originX, int boatCount, Sprite sprite,
            float boatWidth = 5f, float gap = 1.5f, float deckY = 0f)
        {
            RockingBoatConfig config = EnsureBoatConfig();
            GameObject root = CreateRoot(RowName, parent, originX, deckY);

            var boats = new RockingBoat2D[Mathf.Max(1, boatCount)];
            for (int i = 0; i < boats.Length; i++)
            {
                float x = originX + gap + boatWidth * 0.5f + i * (boatWidth + gap);
                boats[i] = BuildBoat($"Boat_{i + 1}", root.transform, sprite, config, x, deckY, boatWidth);
            }

            float endX = originX + BoatRules.RowLength(boats.Length, boatWidth, gap);
            return AddWater(root, sprite, config, boats, originX, endX, deckY);
        }

        /// <summary>
        /// Two boats, the locked screen (24 units around centerX) and the boss. The platform before must end at
        /// centerX - 10.5 (or be a boat row whose MaxX is centerX - 9); the ground after may start at centerX + 11.
        /// Hook the save point and story 2.x to OnCleared.
        /// </summary>
        public static ThuyXaArenaSection BuildThuyXaArenaInto(Transform parent, float centerX, Sprite sprite,
            MovementConfig moveConfig, StageCameraController cam, PlayerController player, WeaponDef xich, float deckY = 0f)
        {
            RockingBoatConfig boatConfig = EnsureBoatConfig();
            BossDef bossDef = EnsureBossDef();
            ThuyXaConfig config = EnsureConfig();

            GameObject arena = CreateRoot(ArenaName, parent, centerX, deckY);
            RockingBoat2D truongBoat = BuildBoat("Boat_Truong", arena.transform, sprite, boatConfig,
                centerX + ThuyXaArenaLayout.TruongBoatX, deckY, ThuyXaArenaLayout.TruongBoatWidth);
            RockingBoat2D bossBoat = BuildBoat("Boat_ThuyXa", arena.transform, sprite, boatConfig,
                centerX + ThuyXaArenaLayout.BossBoatX, deckY, ThuyXaArenaLayout.BossBoatWidth);
            BoatRow2D water = AddWater(arena, sprite, boatConfig, new[] { truongBoat, bossBoat },
                centerX + ThuyXaArenaLayout.WaterMinX, centerX + ThuyXaArenaLayout.WaterMaxX, deckY);

            BoxCollider2D leftWall = CreateWall("ArenaWall_Left", arena.transform, ThuyXaArenaLayout.LeftWallX);
            BoxCollider2D rightWall = CreateWall("ArenaWall_Right", arena.transform, ThuyXaArenaLayout.WallX);

            float homeX = centerX + ThuyXaArenaLayout.BossHomeX;
            ThuyXaBrain boss = BuildBoss(arena.transform, sprite, moveConfig, bossDef, config, player, water, truongBoat,
                bossBoat, xich, new Vector2(homeX, deckY));

            var bar = arena.AddComponent<BossHealthBarUI>();
            bar.SetBoss(boss.GetComponent<BossPhaseController>());
            bar.enabled = false;

            // Fixed reward: trang_1 (Hổ Xuất Sơn), in the middle of Truong's boat, hidden until he has won.
            PagePickup2D page = M3CompanionBuilder.BuildPagePickupInto(arena.transform, truongBoat.CenterX, 1, deckY);

            var section = arena.AddComponent<ThuyXaArenaSection>();
            section.Configure(cam, centerX, leftWall, rightWall, player, boss, water, truongBoat, bossBoat, homeX, bar,
                page, xich, sprite);
            return section;
        }

        // --- Boats and water ---

        private static RockingBoat2D BuildBoat(string name, Transform parent, Sprite sprite, RockingBoatConfig config,
            float x, float deckY, float width)
        {
            var go = new GameObject(name) { layer = GroundLayer };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, deckY, 0f);

            var deck = go.AddComponent<BoxCollider2D>();
            deck.size = new Vector2(width, HullHeight);
            deck.offset = new Vector2(0f, -HullHeight * 0.5f);

            Transform visual = new GameObject("Visual").transform;
            visual.SetParent(go.transform, false);
            CreateBox("Outline", visual, sprite, new Vector2(0f, -HullHeight * 0.5f), new Vector2(width + 0.125f, HullHeight + 0.125f), DongHoPalette.DenThan, 3);
            SpriteRenderer hull = CreateBox("Hull", visual, sprite, new Vector2(0f, -HullHeight * 0.5f), new Vector2(width, HullHeight), DongHoPalette.NauBun, 4);
            CreateBox("Rim", visual, sprite, new Vector2(0f, -0.06f), new Vector2(width, 0.12f), DongHoPalette.VangHoaHoe, 5);

            var boat = go.AddComponent<RockingBoat2D>();
            boat.Configure(config, width, visual, hull);
            return boat;
        }

        private static BoatRow2D AddWater(GameObject root, Sprite sprite, RockingBoatConfig config, RockingBoat2D[] boats,
            float minX, float maxX, float deckY)
        {
            SpriteRenderer water = CreateBox("Water", root.transform, sprite, Vector2.zero, new Vector2(maxX - minX, WaterDepth), DongHoPalette.XanhCham, 2);
            water.transform.position = new Vector3((minX + maxX) * 0.5f, deckY - HullHeight * 0.7f - WaterDepth * 0.5f, 0f);

            var row = root.AddComponent<BoatRow2D>();
            row.Configure(config, boats, minX, maxX);
            return row;
        }

        // --- Boss ---

        /// <summary>Same object set-up as M2BossBuilder.BuildFighter.</summary>
        private static ThuyXaBrain BuildBoss(Transform parent, Sprite sprite, MovementConfig moveConfig, BossDef bossDef,
            ThuyXaConfig config, PlayerController player, BoatRow2D water, RockingBoat2D truongBoat, RockingBoat2D bossBoat,
            WeaponDef xich, Vector2 position)
        {
            var size = new Vector2(moveConfig.standingWidth, moveConfig.standingHeight);
            var center = new Vector2(0f, size.y * 0.5f);

            var go = new GameObject("ThuyXa") { layer = FighterLayer };
            go.transform.SetParent(parent, false);
            go.transform.position = position;

            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.gravityScale = 0f;

            var bodyCollider = go.AddComponent<BoxCollider2D>();
            bodyCollider.size = size;
            bodyCollider.offset = center;

            Transform visual = new GameObject("Visual").transform;
            visual.SetParent(go.transform, false);
            CreateBox("Outline", visual, sprite, center, size + new Vector2(0.125f, 0.125f), DongHoPalette.DenThan, 7);
            SpriteRenderer body = CreateBox("Body", visual, sprite, center, size, DongHoPalette.XanhCham, 8);
            CreateBox("Sash", visual, sprite, new Vector2(0f, 1.3f), new Vector2(size.x, 0.35f), DongHoPalette.XanhLa, 9);
            CreateBox("FacingEye", visual, sprite, new Vector2(0.3125f, 2.5f), new Vector2(0.35f, 0.25f), DongHoPalette.TrangDiep, 9);
            Vector2 chainSize = xich != null ? xich.visualSize : new Vector2(1.4f, 0.08f);
            SpriteRenderer chain = CreateBox("Chain", visual, sprite, new Vector2(0.9f, 1.6f), chainSize, DongHoPalette.DenThan, 12);
            SpriteRenderer telegraph = CreateBox("Telegraph", visual, sprite, new Vector2(0f, 3.35f), new Vector2(0.5f, 0.5f), DongHoPalette.VangHoaHoe, 14);
            telegraph.enabled = false;

            var cueIcon = new GameObject("DrumCueIcon");
            cueIcon.transform.SetParent(go.transform, false);
            cueIcon.AddComponent<DrumCueOverheadIcon>().Configure(sprite, new Vector3(0f, 3.9f, 0f));

            var health = go.AddComponent<HealthComponent>();
            health.Configure(bossDef.maxHealth, new[] { body }, usePostHitInvuln: false);

            var hurtboxGo = new GameObject("Hurtbox") { layer = HurtboxLayer };
            hurtboxGo.transform.SetParent(go.transform, false);
            var hurtbox = hurtboxGo.AddComponent<BoxCollider2D>();
            hurtbox.isTrigger = true;
            hurtbox.size = size;
            hurtbox.offset = center;
            hurtboxGo.AddComponent<Hurtbox2D>().Configure(health, isPlayer: false);
            hurtboxGo.AddComponent<DebugBoxOverlay>().Configure(sprite, WithAlpha(DongHoPalette.XanhLa, 0.4f), 45, true);

            var hitboxGo = new GameObject("Hitbox") { layer = HitboxLayer };
            hitboxGo.transform.SetParent(go.transform, false);
            var hitboxCollider = hitboxGo.AddComponent<BoxCollider2D>();
            hitboxCollider.isTrigger = true;
            hitboxCollider.enabled = false;
            SpriteRenderer flash = CreateBox("SlashFlash", hitboxGo.transform, sprite, Vector2.zero, Vector2.one, DongHoPalette.DoSon, 14);
            flash.enabled = false;
            var hitbox = hitboxGo.AddComponent<Hitbox2D>();
            hitbox.SetAttackFlashVisual(flash);
            hitboxGo.AddComponent<DebugBoxOverlay>().Configure(sprite, WithAlpha(DongHoPalette.DoSon, 0.55f), 50, true);

            var motor = go.AddComponent<FighterMotor>();
            motor.SetConfig(moveConfig);
            motor.SetReferences(visual, hurtbox);

            go.AddComponent<BossPhaseController>().Configure(bossDef);
            var brain = go.AddComponent<ThuyXaBrain>();
            brain.Configure(config, player, water, truongBoat, bossBoat, hitbox, visual, telegraph, chain);
            return brain;
        }

        // --- Scene helpers ---

        private static GameObject CreateRoot(string name, Transform parent, float x, float y)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(x, y, 0f);
            return root;
        }

        private static BoxCollider2D CreateWall(string name, Transform parent, float localX)
        {
            var go = new GameObject(name) { layer = GroundLayer };
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(localX, 5f, 0f);
            var wall = go.AddComponent<BoxCollider2D>();
            wall.size = new Vector2(WallThickness, 24f);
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

        private static RockingBoatConfig EnsureBoatConfig()
        {
            return EnsureAsset<RockingBoatConfig>(StagesDir, "RockingBoatConfig", null);
        }

        private static BossDef EnsureBossDef()
        {
            return EnsureAsset<BossDef>(BossesDir, "Boss_thuy_xa", asset =>
            {
                asset.bossId = "thuy_xa";
                asset.displayName = "Thủy Xà";
                asset.maxHealth = 180;
                asset.phases = new[]
                {
                    new BossPhase { phaseName = "Pha 1", startHpRatio = 1f },
                    new BossPhase { phaseName = "Pha 2", startHpRatio = 0.55f }
                };
            });
        }

        private static ThuyXaConfig EnsureConfig()
        {
            ThuyXaConfig asset = EnsureAsset<ThuyXaConfig>(BossesDir, "ThuyXaConfig", null);
            // Only empty slots are filled, so an attack swapped in the Inspector stays.
            if (asset.xichThang == null) asset.xichThang = EnsureAttack(ThuyXaAttackSpecs.XichThang);
            if (asset.xichVong == null) asset.xichVong = EnsureAttack(ThuyXaAttackSpecs.XichVong);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static T EnsureAsset<T>(string directory, string fileName, System.Action<T> fill) where T : ScriptableObject
        {
            string path = $"{directory}/{fileName}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;

            asset = ScriptableObject.CreateInstance<T>();
            fill?.Invoke(asset);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
                AssetDatabase.Refresh();
            }
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static AttackDef EnsureAttack(in StaffAttackSpec spec)
        {
            return M0SceneBuilder.EnsureAttack($"Attack_{spec.AttackId}", spec.AttackId, spec.DisplayName, spec.Height,
                spec.Damage, spec.StartupFrames, spec.ActiveFrames, spec.RecoveryFrames, spec.KnockbackSpeed, spec.HitstunSeconds,
                spec.IsHeavy, breaksGuard: false, knocksDown: false, hitstopFrames: spec.IsHeavy ? 8 : 4,
                screenShake: spec.IsHeavy ? 0.14f : 0f, spec.HitboxSize, spec.HitboxOffset, overwrite: false);
        }
    }
}
