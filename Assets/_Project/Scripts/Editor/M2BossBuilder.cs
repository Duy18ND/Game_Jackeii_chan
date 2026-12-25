using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HacHo.Editor
{
    /// <summary>
    /// M2-04: data assets and grey-box arena of Gã Đầu Lĩnh. Assets are created only when missing, so numbers tuned
    /// in the Inspector survive every rebuild. The arena needs 24 units of flat ground at y = 0 around its centre.
    /// </summary>
    public static class M2BossBuilder
    {
        private const string BossesDir = "Assets/_Project/Data/Bosses";
        private const string WhiteSpritePath = "Assets/_Project/Art/Sprites/pixel_white.png";
        private const string MovementConfigPath = "Assets/_Project/Data/TruongMovementConfig.asset";
        private const string MinionDefPath = "Assets/_Project/Data/Enemies/Enemy_linh_bong_tay_khong.asset";
        private const string MinionId = "linh_bong_tay_khong";
        private const string RootName = "BossArena_GaDauLinh";

        private const int GroundLayer = 6;
        private const int FighterLayer = 7;
        private const int HitboxLayer = 8;
        private const int HurtboxLayer = 9;

        private const float HalfWidth = 12f; // one 24-unit screen
        private const float WallThickness = 1f;

        /// <summary>The parts of a grey-box fighter that its brain needs.</summary>
        private struct Rig
        {
            public GameObject go;
            public Transform visual;
            public SpriteRenderer body;
            public SpriteRenderer telegraph;
            public Hitbox2D hitbox;
            public HealthComponent health;
            public FighterMotor motor;
        }

        [MenuItem("HacHo/M2/Dựng đấu trường Gã Đầu Lĩnh vào scene đang mở", priority = 20)]
        private static void BuildIntoOpenScene()
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSpritePath);
            var moveConfig = AssetDatabase.LoadAssetAtPath<MovementConfig>(MovementConfigPath);
            var minionDef = AssetDatabase.LoadAssetAtPath<EnemyDef>(MinionDefPath);
            var player = FindInOpenScene<PlayerController>();
            var cam = FindInOpenScene<StageCameraController>();
            if (sprite == null || moveConfig == null || minionDef == null || player == null || cam == null)
            {
                Debug.LogError("[HacHo] Thiếu Trường, camera hoặc dữ liệu M1: chạy menu dựng Man1_HaDe trước.");
                return;
            }

            GameObject old = GameObject.Find(RootName);
            float centerX = SceneView.lastActiveSceneView != null ? Mathf.Round(SceneView.lastActiveSceneView.pivot.x) : 0f;
            Transform parent = null;
            if (old != null)
            {
                // A rebuild stays where the arena was.
                centerX = old.transform.position.x;
                parent = old.transform.parent;
                Object.DestroyImmediate(old);
            }

            BossArenaSection section = BuildInto(parent, centerX, sprite, moveConfig, minionDef, cam, player, M2DataBuilder.EnsureAll().con);

            // The stage ends on this arena: without the new reference it would never finish.
            var flow = FindInOpenScene<StageFlow>();
            if (flow != null)
            {
                var serialized = new SerializedObject(flow);
                serialized.FindProperty("lastFight").objectReferenceValue = section;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            Debug.Log($"[HacHo] Đã dựng đấu trường Gã Đầu Lĩnh ở x = {centerX} (giữa khung Scene). Cần nền phẳng 24 đơn vị.");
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

        [MenuItem("HacHo/M2/Tạo dữ liệu Gã Đầu Lĩnh còn thiếu", priority = 21)]
        private static void CreateMissingData()
        {
            EnsureBossDef();
            EnsureConfig();
            AssetDatabase.SaveAssets();
        }

        /// <summary>Builds the whole boss arena around centerX (world) and returns its section for OnCleared hooks.</summary>
        public static BossArenaSection BuildInto(Transform parent, float centerX, Sprite sprite, MovementConfig moveConfig,
            EnemyDef minionDef, StageCameraController cam, PlayerController player, WeaponDef staff)
        {
            // SPEC_M2 §2.3: only bare-handed minions, so no dropped weapon gets in the way of the final throw.
            if (minionDef.enemyId != MinionId || minionDef.dropWeapon != null)
            {
                Debug.LogError($"[M2BossBuilder] {minionDef.name}: minions must be {MinionId} without a weapon drop");
            }

            BossDef bossDef = EnsureBossDef();
            GaDauLinhConfig config = EnsureConfig();

            var arena = new GameObject(RootName);
            arena.transform.SetParent(parent, false);
            arena.transform.position = new Vector3(centerX, 0f, 0f);
            var trigger = arena.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(20f, 10f);
            trigger.offset = new Vector2(0f, 5f);

            BoxCollider2D leftWall = CreateWall("ArenaWall_Left", arena.transform, -HalfWidth);
            BoxCollider2D rightWall = CreateWall("ArenaWall_Right", arena.transform, HalfWidth);

            // Minions: one per edge, just inside the walls. TODO(thiết kế): they appear there instead of walking in.
            var spawns = new[] { new Vector2(centerX - 10.5f, 0f), new Vector2(centerX + 10.5f, 0f) };
            var minions = new EnemyBrain[spawns.Length];
            for (int i = 0; i < minions.Length; i++)
            {
                minions[i] = BuildMinion($"Minion_{i + 1}", arena.transform, sprite, moveConfig, minionDef, player.transform, spawns[i]);
            }
            var squad = arena.AddComponent<BossMinionSquad>();
            squad.Configure(minions, spawns);

            var bossSpawn = new Vector2(centerX + 5f, 0f);
            GaDauLinhBrain boss = BuildBoss(arena.transform, sprite, moveConfig, bossDef, config, player, squad, staff, bossSpawn, centerX);

            var bar = arena.AddComponent<BossHealthBarUI>();
            bar.SetBoss(boss.GetComponent<BossPhaseController>());
            bar.enabled = false;
            arena.AddComponent<GaDauLinhHintUI>().Configure(boss);

            var section = arena.AddComponent<BossArenaSection>();
            section.Configure(cam, centerX, centerX - 10f, new Vector2(centerX - 9.5f, 0f), leftWall, rightWall,
                player, boss, bossSpawn, bar, staff, sprite);
            return section;
        }

        private static GaDauLinhBrain BuildBoss(Transform parent, Sprite sprite, MovementConfig moveConfig, BossDef bossDef,
            GaDauLinhConfig config, PlayerController player, BossMinionSquad squad, WeaponDef staff, Vector2 position, float centerX)
        {
            Rig rig = BuildFighter("GaDauLinh", parent, sprite, moveConfig, position, DongHoPalette.NauBun, DongHoPalette.DoSon, bossDef.maxHealth);
            float inner = HalfWidth - WallThickness * 0.5f;
            rig.motor.SetWorldBounds(centerX - inner, centerX + inner);

            Color staffColor = staff != null ? staff.color : DongHoPalette.DenThan;
            Vector2 staffSize = staff != null ? staff.visualSize : new Vector2(1.5f, 0.22f);
            SpriteRenderer staffVisual = CreateBox("Staff_Con", rig.visual, sprite, new Vector2(0.7f, 1.6f), staffSize, staffColor, 12);

            rig.go.AddComponent<BossPhaseController>().Configure(bossDef);
            var brain = rig.go.AddComponent<GaDauLinhBrain>();
            brain.Configure(config, player, squad, rig.hitbox, rig.visual, rig.telegraph, staffVisual);
            return brain;
        }

        private static EnemyBrain BuildMinion(string name, Transform parent, Sprite sprite, MovementConfig moveConfig,
            EnemyDef def, Transform target, Vector2 position)
        {
            Rig rig = BuildFighter(name, parent, sprite, moveConfig, position, def.bodyColor, def.accentColor, def.maxHealth);
            rig.motor.SetWorldBounds(position.x - 40f, position.x + 40f); // the walls hold them in; free to flee afterwards

            SpriteRenderer guard = CreateBox("GuardShield", rig.visual, sprite, new Vector2(0.625f, 1.5f), new Vector2(0.22f, 2.4f), DongHoPalette.VangHoaHoe, 13);
            guard.enabled = false;

            var brain = rig.go.AddComponent<EnemyBrain>();
            brain.Configure(def, rig.hitbox, null, rig.visual, rig.telegraph, guard, target);
            return brain;
        }

        /// <summary>Same object set-up as M0SceneBuilder.BuildLinhBongEnemy, without a brain.</summary>
        private static Rig BuildFighter(string name, Transform parent, Sprite sprite, MovementConfig moveConfig, Vector2 position,
            Color bodyColor, Color sashColor, int maxHealth)
        {
            var size = new Vector2(moveConfig.standingWidth, moveConfig.standingHeight);
            var center = new Vector2(0f, size.y * 0.5f);

            var rig = new Rig { go = new GameObject(name) };
            rig.go.layer = FighterLayer;
            rig.go.transform.SetParent(parent, false);
            rig.go.transform.position = position;

            var rb = rig.go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.gravityScale = 0f;

            var bodyCollider = rig.go.AddComponent<BoxCollider2D>();
            bodyCollider.size = size;
            bodyCollider.offset = center;

            rig.visual = new GameObject("Visual").transform;
            rig.visual.SetParent(rig.go.transform, false);
            CreateBox("Outline", rig.visual, sprite, center, size + new Vector2(0.125f, 0.125f), DongHoPalette.DenThan, 7);
            rig.body = CreateBox("Body", rig.visual, sprite, center, size, bodyColor, 8);
            CreateBox("Sash", rig.visual, sprite, new Vector2(0f, 1.3f), new Vector2(size.x, 0.35f), sashColor, 9);
            CreateBox("FacingEye", rig.visual, sprite, new Vector2(0.3125f, 2.5f), new Vector2(0.35f, 0.25f), DongHoPalette.TrangDiep, 9);
            rig.telegraph = CreateBox("Telegraph", rig.visual, sprite, new Vector2(0f, 3.35f), new Vector2(0.5f, 0.5f), DongHoPalette.VangHoaHoe, 14);
            rig.telegraph.enabled = false;

            var cueIcon = new GameObject("DrumCueIcon");
            cueIcon.transform.SetParent(rig.go.transform, false);
            cueIcon.AddComponent<DrumCueOverheadIcon>().Configure(sprite, new Vector3(0f, 3.9f, 0f));

            rig.health = rig.go.AddComponent<HealthComponent>();
            rig.health.Configure(maxHealth, new[] { rig.body }, usePostHitInvuln: false);

            var hurtboxGo = new GameObject("Hurtbox") { layer = HurtboxLayer };
            hurtboxGo.transform.SetParent(rig.go.transform, false);
            var hurtbox = hurtboxGo.AddComponent<BoxCollider2D>();
            hurtbox.isTrigger = true;
            hurtbox.size = size;
            hurtbox.offset = center;
            hurtboxGo.AddComponent<Hurtbox2D>().Configure(rig.health, isPlayer: false);
            hurtboxGo.AddComponent<DebugBoxOverlay>().Configure(sprite, WithAlpha(DongHoPalette.XanhLa, 0.4f), 45, true);

            var hitboxGo = new GameObject("Hitbox") { layer = HitboxLayer };
            hitboxGo.transform.SetParent(rig.go.transform, false);
            var hitboxCollider = hitboxGo.AddComponent<BoxCollider2D>();
            hitboxCollider.isTrigger = true;
            hitboxCollider.enabled = false;
            SpriteRenderer flash = CreateBox("SlashFlash", hitboxGo.transform, sprite, Vector2.zero, Vector2.one, DongHoPalette.DoSon, 14);
            flash.enabled = false;
            rig.hitbox = hitboxGo.AddComponent<Hitbox2D>();
            rig.hitbox.SetAttackFlashVisual(flash);
            hitboxGo.AddComponent<DebugBoxOverlay>().Configure(sprite, WithAlpha(DongHoPalette.DoSon, 0.55f), 50, true);

            rig.motor = rig.go.AddComponent<FighterMotor>();
            rig.motor.SetConfig(moveConfig);
            rig.motor.SetReferences(rig.visual, hurtbox);
            return rig;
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

        private static BossDef EnsureBossDef()
        {
            string path = $"{BossesDir}/Boss_ga_dau_linh.asset";
            var asset = AssetDatabase.LoadAssetAtPath<BossDef>(path);
            if (asset != null) return asset;

            asset = ScriptableObject.CreateInstance<BossDef>();
            asset.bossId = "ga_dau_linh";
            asset.displayName = "Gã Đầu Lĩnh";
            asset.maxHealth = 160;
            asset.phases = new[]
            {
                new BossPhase { phaseName = "Pha 1", startHpRatio = 1f },
                new BossPhase { phaseName = "Pha 2", startHpRatio = 0.5f }
            };
            Directory.CreateDirectory(BossesDir);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static GaDauLinhConfig EnsureConfig()
        {
            string path = $"{BossesDir}/GaDauLinhConfig.asset";
            var asset = AssetDatabase.LoadAssetAtPath<GaDauLinhConfig>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<GaDauLinhConfig>();
                Directory.CreateDirectory(BossesDir);
                AssetDatabase.CreateAsset(asset, path);
            }

            // Only empty slots are filled, so an attack swapped in the Inspector stays.
            if (asset.quetCon == null) asset.quetCon = EnsureAttack(GaDauLinhAttackSpecs.QuetCon);
            if (asset.boCon == null) asset.boCon = EnsureAttack(GaDauLinhAttackSpecs.BoCon);
            if (asset.damLao == null) asset.damLao = EnsureAttack(GaDauLinhAttackSpecs.DamLao);
            EditorUtility.SetDirty(asset);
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
