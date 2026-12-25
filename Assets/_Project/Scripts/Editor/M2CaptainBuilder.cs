using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HacHo.Editor
{
    /// <summary>
    /// M2-05: builds the sub-boss Đội trưởng Bóng Gậy (SPEC_M2 §3) and his locked arena.
    /// Data assets are created only when missing, so Inspector tuning is never overwritten.
    /// </summary>
    public static class M2CaptainBuilder
    {
        private const string AttacksDir = "Assets/_Project/Data/Attacks";
        private const string EnemiesDir = "Assets/_Project/Data/Enemies";
        private const string EnemyAssetPath = EnemiesDir + "/Enemy_doi_truong_bong_gay.asset";
        private const string WhiteSpritePath = "Assets/_Project/Art/Sprites/pixel_white.png";
        private const string MovementConfigPath = "Assets/_Project/Data/TruongMovementConfig.asset";
        private const string BambooStaffPath = "Assets/_Project/Data/Weapons/Weapon_gay_tre.asset";

        private const string ArenaName = "ArenaSection_DoiTruong";
        private const string ArenaLabel = "Đội trưởng Bóng Gậy";

        // Same layers as M0SceneBuilder.
        private const int GroundLayer = 6;
        private const int FighterLayer = 7;
        private const int HitboxLayer = 8;
        private const int HurtboxLayer = 9;

        // Đề xuất: one screen is 24 units; the captain waits right of the middle.
        private const float HalfScreen = 12f;
        private const float SpawnOffsetX = 4f;
        // TODO(thiết kế): the spec gives no spot for the fight in the grey-box level.
        private const float DefaultCenterX = 74f;

        [MenuItem("HacHo/M2/Dựng Đội trưởng Bóng Gậy", priority = 220)]
        private static void BuildFromMenu()
        {
            var truong = GameObject.Find("Truong");
            var player = truong != null ? truong.GetComponent<PlayerController>() : null;
            var cam = Camera.main != null ? Camera.main.GetComponent<StageCameraController>() : null;
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSpritePath);
            var moveConfig = AssetDatabase.LoadAssetAtPath<MovementConfig>(MovementConfigPath);
            var staff = AssetDatabase.LoadAssetAtPath<WeaponDef>(BambooStaffPath);
            if (player == null || cam == null || sprite == null || moveConfig == null || staff == null)
            {
                Debug.LogError("[HacHo] Hãy dựng scene Man1_HaDe trước (thiếu Truong, camera hoặc dữ liệu).");
                return;
            }

            var old = GameObject.Find(ArenaName);
            if (old != null) Object.DestroyImmediate(old);

            BuildInto(null, DefaultCenterX, sprite, moveConfig, cam, player, staff);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }

        public static CombatArenaSection BuildInto(
            Transform parent,
            float centerX,
            Sprite sprite,
            MovementConfig moveConfig,
            StageCameraController cam,
            PlayerController player,
            WeaponDef bambooStaff)
        {
            EnemyDef def = EnsureDef(bambooStaff);

            var arenaGo = new GameObject(ArenaName);
            if (parent != null) arenaGo.transform.SetParent(parent, false);
            arenaGo.transform.position = new Vector3(centerX, 3f, 0f);

            var trigger = arenaGo.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(20f, 10f);

            GameObject leftWall = CreateWall("ArenaWall_Left", arenaGo.transform, new Vector2(-HalfScreen, 2f));
            GameObject rightWall = CreateWall("ArenaWall_Right", arenaGo.transform, new Vector2(HalfScreen, 2f));
            CreateBox("ArenaMarker_Left", arenaGo.transform, sprite, new Vector2(-11.5f, -1.5f), new Vector2(0.25f, 3f), DongHoPalette.VangHoaHoe, -1);
            CreateBox("ArenaMarker_Right", arenaGo.transform, sprite, new Vector2(11.5f, -1.5f), new Vector2(0.25f, 3f), DongHoPalette.VangHoaHoe, -1);

            var spawn = new Vector2(centerX + SpawnOffsetX, 0f);
            EnemyBrain captain = BuildFighter(arenaGo.transform, sprite, moveConfig, def,
                player != null ? player.transform : null, spawn);
            captain.GetComponent<FighterMotor>().SetWorldBounds(centerX - HalfScreen, centerX + HalfScreen);

            var section = arenaGo.AddComponent<CombatArenaSection>();
            section.SetLabel(ArenaLabel);
            section.Configure(cam, centerX, leftWall, rightWall, new Vector2(centerX - 9.5f, 0f),
                new[] { captain }, new[] { spawn }, player, centerX - 10f);
            return section;
        }

        private static AttackDef EnsureStrike(in CaptainSpec.Strike s)
        {
            return M0SceneBuilder.EnsureAttack($"Attack_{s.Id}", s.Id, s.DisplayName, s.Height, s.Damage,
                s.Startup, s.Active, s.Recovery, s.Knockback, s.Hitstun, false, false, false, 4, 0f,
                s.HitboxSize, s.HitboxOffset, AttackDeliveryKind.AreaOfEffect, AttacksDir, overwrite: false);
        }

        private static EnemyDef EnsureDef(WeaponDef bambooStaff)
        {
            CaptainSpec.Strike[] strikes = CaptainSpec.PatternStrikes();
            bool[] chains = CaptainSpec.PatternChains();
            var attacks = new AttackDef[strikes.Length];
            for (int i = 0; i < strikes.Length; i++) attacks[i] = EnsureStrike(strikes[i]);

            var existing = AssetDatabase.LoadAssetAtPath<EnemyDef>(EnemyAssetPath);
            if (existing != null) return existing; // keep Inspector tuning

            var def = ScriptableObject.CreateInstance<EnemyDef>();
            def.enemyId = "doi_truong_bong_gay";
            def.displayName = ArenaLabel;
            def.archetype = EnemyArchetype.Gay;
            def.dropWeaponId = "gay_tre";
            def.dropWeapon = bambooStaff;
            def.maxHealth = CaptainSpec.MaxHealth;
            // TODO(thiết kế): movement and pacing are not in the spec; these follow Lính Bóng Gậy.
            def.moveSpeedFactor = 0.56f;
            def.preferredRange = 2.2f;
            def.attackRange = 2.45f;
            def.retreatRange = 0f;
            // TODO(thiết kế): rest between the parts of the pattern is not in the spec (boss uses 0.5 s).
            def.attackCooldownSeconds = 0.5f;
            def.primaryAttack = attacks[0];
            def.secondaryAttack = null;
            def.lungeSpeed = 0f;
            def.canGuard = false;
            def.bodyColor = DongHoPalette.XanhCham;
            def.accentColor = DongHoPalette.DoSon; // different sash from the normal staff soldier

            var pattern = new AttackPatternStep[strikes.Length];
            for (int i = 0; i < pattern.Length; i++)
            {
                pattern[i] = new AttackPatternStep { attack = attacks[i], chainNext = chains[i] };
            }

            def.elite = new EliteSettings
            {
                enabled = true,
                pattern = pattern,
                breathSeconds = CaptainSpec.BreathSeconds,
                throwFinishRatio = CaptainSpec.ThrowFinishRatio,
                throwDamage = CaptainSpec.ThrowDamage,
                knockdownSeconds = CaptainSpec.KnockdownSeconds,
                visualScale = CaptainSpec.VisualScale
            };

            Directory.CreateDirectory(EnemiesDir);
            AssetDatabase.CreateAsset(def, EnemyAssetPath);
            return def;
        }

        /// <summary>Same object set-up as M0SceneBuilder.BuildLinhBongEnemy, with a larger visual only.</summary>
        private static EnemyBrain BuildFighter(
            Transform parent,
            Sprite sprite,
            MovementConfig moveConfig,
            EnemyDef def,
            Transform playerTarget,
            Vector2 pos)
        {
            var go = new GameObject($"Arena_{def.enemyId}");
            go.layer = FighterLayer;
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);

            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.gravityScale = 0f;

            var bodyCol = go.AddComponent<BoxCollider2D>();
            bodyCol.size = new Vector2(1.0f, 3.0f);
            bodyCol.offset = new Vector2(0f, 1.5f);

            var visualRoot = new GameObject("Visual");
            visualRoot.transform.SetParent(go.transform, false);
            // Set before FighterMotor.SetReferences: the motor remembers this scale.
            visualRoot.transform.localScale = Vector3.one * def.elite.visualScale;

            Transform visual = visualRoot.transform;
            CreateBox("Outline", visual, sprite, new Vector2(0f, 1.5f), new Vector2(1.125f, 3.125f), DongHoPalette.DenThan, 7);
            GameObject bodyGo = CreateBox("Body_XanhCham", visual, sprite, new Vector2(0f, 1.5f), new Vector2(1.0f, 3.0f), def.bodyColor, 8);
            CreateBox("VariantSash", visual, sprite, new Vector2(0f, 1.3f), new Vector2(1.0f, 0.35f), def.accentColor, 9);
            CreateBox("FacingEye", visual, sprite, new Vector2(0.3125f, 2.5f), new Vector2(0.35f, 0.25f), DongHoPalette.TrangDiep, 9);

            var telegraph = CreateBox("Telegraph", visual, sprite, new Vector2(0f, 3.35f), new Vector2(0.50f, 0.50f), DongHoPalette.VangHoaHoe, 14).GetComponent<SpriteRenderer>();
            telegraph.enabled = false;
            var guardShield = CreateBox("GuardShield", visual, sprite, new Vector2(0.625f, 1.5f), new Vector2(0.22f, 2.4f), DongHoPalette.VangHoaHoe, 13).GetComponent<SpriteRenderer>();
            guardShield.enabled = false;

            var cueIconGo = new GameObject("DrumCueIcon");
            cueIconGo.transform.SetParent(go.transform, false);
            cueIconGo.AddComponent<DrumCueOverheadIcon>().Configure(sprite, new Vector3(0f, 3.9f, 0f));

            var health = go.AddComponent<HealthComponent>();
            health.Configure(def.maxHealth, new[] { bodyGo.GetComponent<SpriteRenderer>() }, usePostHitInvuln: false);

            var hurtboxGo = new GameObject("Hurtbox");
            hurtboxGo.layer = HurtboxLayer;
            hurtboxGo.transform.SetParent(go.transform, false);
            var hurtboxCol = hurtboxGo.AddComponent<BoxCollider2D>();
            hurtboxCol.isTrigger = true;
            hurtboxCol.size = new Vector2(1.0f, 3.0f);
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
            var slashVis = CreateBox("SlashFlash", hitboxGo.transform, sprite, Vector2.zero, Vector2.one, DongHoPalette.DoSon, 14).GetComponent<SpriteRenderer>();
            slashVis.enabled = false;
            var hitbox = hitboxGo.AddComponent<Hitbox2D>();
            hitbox.SetAttackFlashVisual(slashVis);
            Color red = DongHoPalette.DoSon;
            hitboxGo.AddComponent<DebugBoxOverlay>().Configure(sprite, new Color(red.r, red.g, red.b, 0.55f), 50, true);

            var motor = go.AddComponent<FighterMotor>();
            motor.SetConfig(moveConfig);
            motor.SetReferences(visualRoot.transform, hurtboxCol);

            var brain = go.AddComponent<EnemyBrain>();
            brain.Configure(def, hitbox, null, visualRoot.transform, telegraph, guardShield, playerTarget);
            return brain;
        }

        private static GameObject CreateWall(string name, Transform parent, Vector2 localPos)
        {
            var go = new GameObject(name);
            go.layer = GroundLayer;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(localPos.x, localPos.y, 0f);
            go.AddComponent<BoxCollider2D>().size = new Vector2(1f, 16f);
            go.SetActive(false);
            return go;
        }

        private static GameObject CreateBox(string name, Transform parent, Sprite sprite, Vector2 localPos, Vector2 size, Color color, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(localPos.x, localPos.y, 0f);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return go;
        }
    }
}
