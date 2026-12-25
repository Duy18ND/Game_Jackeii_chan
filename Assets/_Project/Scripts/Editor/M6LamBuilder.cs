using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace HacHo.Editor
{
    /// <summary>
    /// M6-01/M6-04: data and grey-box of the flashback scene and of the duel arena. Assets are created only when
    /// missing. Run the Man1_HaDe builder first: Truong's guard, unarmed attacks and the white sprite come from it.
    /// </summary>
    public static class M6LamBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/HoiTuong_Lam.unity";
        private const string LamDir = "Assets/_Project/Data/Lam";
        private const string BossesDir = "Assets/_Project/Data/Bosses";
        private const string WeaponsDir = "Assets/_Project/Data/Weapons";
        private const string StoryDir = "Assets/_Project/Data/Story";
        private const string AttacksDir = "Assets/_Project/Data/Attacks";
        private const string WhiteSpritePath = "Assets/_Project/Art/Sprites/pixel_white.png";
        private const string InputActionsPath = "Assets/_Project/Input/HacHoControls.inputactions";
        private const string SceneRootName = "HoiTuongLam_GreyBox";
        private const string DuelRootName = "DuelArena_Lam";

        private const int GroundLayer = 6;
        private const int FighterLayer = 7;
        private const int HitboxLayer = 8;
        private const int HurtboxLayer = 9;

        private const float ArenaHalfWidth = 12f; // one 24-unit screen
        private const float WallThickness = 1f;
        /// <summary>Fighters that cannot be knocked out: HP is only a buffer larger than any single hit.</summary>
        private const int HitReceiverHealth = 1000;

        // Flashback layout (world x).
        private const float StageMinX = -12f;
        private const float StageMaxX = 88f;
        private const float ChestX = 7f;
        private const float TrialSignX = 21f;
        private const float MockCenterX = 72f;
        private static readonly float[] GroundDummyXs = { 27f, 30f, 33f };
        private static readonly float[] LowPostXs = { 38f, 42.5f };
        private static readonly float[] TallPostXs = { 48.5f, 54f };

        private struct Rig
        {
            public GameObject go;
            public Transform visual;
            public SpriteRenderer telegraph;
            public Hitbox2D hitbox;
            public HealthComponent health;
            public FighterMotor motor;
        }

        // ------------------------------------------------------------------ Flashback scene

        [MenuItem("HacHo/M6/Dựng scene Hồi tưởng của Lam", priority = 60)]
        private static void BuildFlashbackFromMenu()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) BuildFlashbackScene();
        }

        /// <summary>Creates or rebuilds Scenes/HoiTuong_Lam.unity and leaves it open. The caller saves open work first.</summary>
        public static void BuildFlashbackScene()
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSpritePath);
            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
            var guard = AssetDatabase.LoadAssetAtPath<GuardConfig>("Assets/_Project/Data/TruongGuardConfig.asset");
            var drum = AssetDatabase.LoadAssetAtPath<DrumCueConfig>("Assets/_Project/Data/DrumCueConfig.asset");
            var difficulty = AssetDatabase.LoadAssetAtPath<DifficultyConfig>("Assets/_Project/Data/Difficulty/DifficultyConfig.asset");
            if (sprite == null || actions == null || guard == null || drum == null || difficulty == null)
            {
                Debug.LogError("[HacHo] Thiếu dữ liệu của Trường: chạy menu dựng Man1_HaDe trước.");
                return;
            }

            FlashbackConfig config = EnsureFlashbackConfig();
            LamPlayerDef lamDef = EnsureLamPlayerDef();

            Scene scene = File.Exists(ScenePath)
                ? EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single)
                : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            foreach (GameObject old in scene.GetRootGameObjects())
            {
                if (old.name == SceneRootName || old.name == "SaveService") Object.DestroyImmediate(old);
            }

            StageCameraController cam = EnsureCameraAndLight();
            new GameObject("SaveService").AddComponent<SaveService>(); // a root object, it survives scene loads

            Transform root = new GameObject(SceneRootName).transform;
            root.gameObject.AddComponent<DrumCueService>().Configure(drum); // the parry clack
            BuildScenery(root, sprite, config.strawTrial);

            PlayerController lam = BuildLam(root, sprite, lamDef, guard, actions, Vector2.zero);
            cam.Configure(lam.transform, 4.25f, StageMinX + ArenaHalfWidth, StageMaxX - ArenaHalfWidth);
            cam.transform.position = new Vector3(2f, 4.25f, -10f);

            var activities = new FlashbackActivity[]
            {
                BuildCopySpot(root, sprite, config, lam, actions),
                BuildStrawTrial(root, sprite, config, lam, actions),
                BuildMockFight(root, sprite, config, lam, actions, cam)
            };

            var hud = root.gameObject.AddComponent<M0HudAndDebugUI>();
            hud.Configure(lam.GetComponent<HealthComponent>(), lam.GetComponent<GuardSystem>(), difficulty, null, null);

            var panels = root.gameObject.AddComponent<StoryPanelPlayer>();
            panels.Configure(actions, EnsureStringTable());
            root.gameObject.AddComponent<FlashbackDirector>().Configure(config, lam, panels,
                EnsureSequence("ke_hoi_tuong_tu_choi", 2), EnsureSequence("ke_hoi_tuong_bat_gap", 3), activities);

            Directory.CreateDirectory("Assets/_Project/Scenes");
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[HacHo] Đã dựng scene HoiTuong_Lam (grey-box).");
        }

        private static void BuildScenery(Transform root, Sprite sprite, StrawTrialSettings trial)
        {
            Transform scenery = new GameObject("Scenery").transform;
            scenery.SetParent(root, false);
            float width = StageMaxX - StageMinX;
            CreateSolid("Ground", scenery, sprite, new Vector2(StageMinX + width * 0.5f, -1f), new Vector2(width + 2f, 2f), DongHoPalette.NauBun);

            // Courtyard: the house is only a backdrop.
            CreateBox("House_Wall", scenery, sprite, new Vector2(4f, 2.6f), new Vector2(14f, 5.2f), DongHoPalette.TrangDiep, -20);
            CreateBox("House_Roof", scenery, sprite, new Vector2(4f, 6f), new Vector2(17f, 1.8f), DongHoPalette.NauDat, -19);
            CreateBox("House_Door", scenery, sprite, new Vector2(4f, 1.8f), new Vector2(2.4f, 3.6f), DongHoPalette.DenThan, -18);
            // Pond along the rest of the stage, behind the path.
            CreateBox("Pond", scenery, sprite, new Vector2(53f, 1.1f), new Vector2(70f, 2.2f), DongHoPalette.XanhCham, -20);
            CreateBox("Pond_Edge", scenery, sprite, new Vector2(53f, 2.3f), new Vector2(70f, 0.2f), DongHoPalette.XanhLa, -19);

            foreach (float x in LowPostXs) CreatePost(scenery, sprite, x, trial.lowPostHeight);
            foreach (float x in TallPostXs) CreatePost(scenery, sprite, x, trial.tallPostHeight);
        }

        private static void CreatePost(Transform parent, Sprite sprite, float x, float height)
        {
            CreateSolid($"Post_{x}", parent, sprite, new Vector2(x, height * 0.5f), new Vector2(2.4f, height), DongHoPalette.NauDat);
        }

        private static PlayerController BuildLam(Transform parent, Sprite sprite, LamPlayerDef def, GuardConfig guardConfig,
            InputActionAsset actions, Vector2 position)
        {
            Rig rig = BuildRig("Lam", parent, sprite, def.movement, position, DongHoPalette.XanhLa, DongHoPalette.DoSon,
                def.maxHealth, isPlayer: true);
            rig.go.tag = "Player";
            rig.motor.SetWorldBounds(StageMinX, StageMaxX);

            var seal = new GameObject("ParrySealEffect");
            seal.transform.SetParent(rig.go.transform, false);
            seal.AddComponent<ParrySealEffect>().Configure(sprite);

            SpriteRenderer shield = CreateBox("GuardShield", rig.visual, sprite, new Vector2(0.625f, 1.5f), new Vector2(0.25f, 2.6f), DongHoPalette.VangHoaHoe, 12);
            shield.enabled = false;
            rig.go.AddComponent<GuardSystem>().Configure(guardConfig, shield);

            SpriteRenderer charge = CreateBox("ChargeAura", rig.visual, sprite, new Vector2(0f, 1.5f), new Vector2(1.2f, 2.2f), DongHoPalette.DenThan, 6);
            charge.enabled = false;
            rig.go.AddComponent<ComboRunner>().Configure(LoadAttack("nhe_1"), LoadAttack("nhe_2"), LoadAttack("nhe_3"),
                LoadAttack("tu_luc"), LoadAttack("quet_chan"), LoadAttack("da_bay"), rig.hitbox, charge);

            SpriteRenderer held = CreateBox("HeldWeapon", rig.visual, sprite, new Vector2(0.5f, 1.6f), Vector2.one, DongHoPalette.VangHoaHoe, 13);
            held.enabled = false;
            rig.go.AddComponent<WeaponHolder>().Configure(rig.hitbox, held, sprite);
            // No moves for Lam: the runner only carries the copied page into the save.
            rig.go.AddComponent<SpecialMoveRunner>().Configure(Array.Empty<SpecialMoveDef>(), Array.Empty<string>());
            rig.go.AddComponent<LamPlayer>().Configure(def);

            var controller = rig.go.AddComponent<PlayerController>();
            controller.SetInputActions(actions);
            return controller;
        }

        private static AttackDef LoadAttack(string id)
        {
            var attack = AssetDatabase.LoadAssetAtPath<AttackDef>($"{AttacksDir}/Attack_{id}.asset");
            if (attack == null) Debug.LogError($"[M6LamBuilder] Missing Attack_{id}: build Man1_HaDe first");
            return attack;
        }

        private static FlashbackActivity BuildCopySpot(Transform parent, Sprite sprite, FlashbackConfig config,
            PlayerController lam, InputActionAsset actions)
        {
            // TODO(thiết kế): the design does not say where Lam gets at the page; here it is the chest by the house.
            Transform spot = CreatePoint("CopySpot_Trang3", parent, ChestX);
            CreateBox("Chest", spot, sprite, new Vector2(0f, 0.5f), new Vector2(1.6f, 1f), DongHoPalette.NauDat, 2);
            CreateBox("Page", spot, sprite, new Vector2(0f, 1.1f), new Vector2(0.7f, 0.2f), DongHoPalette.TrangDiep, 3);
            SpriteRenderer bar = CreateBox("CopyProgress", spot, sprite, new Vector2(0f, 3.8f), new Vector2(1.6f, 0.2f), DongHoPalette.DoSon, 14);

            var copy = spot.gameObject.AddComponent<PageCopySpot>();
            copy.ConfigureActivity(config, lam, actions, 1.2f);
            copy.Configure(bar.transform);
            return copy;
        }

        private static FlashbackActivity BuildStrawTrial(Transform parent, Sprite sprite, FlashbackConfig config,
            PlayerController lam, InputActionAsset actions)
        {
            Transform sign = CreatePoint("StrawTrial", parent, TrialSignX);
            BuildFlag(sign, sprite, DongHoPalette.VangHoaHoe);

            var dummies = new StrawDummy2D[GroundDummyXs.Length + LowPostXs.Length + TallPostXs.Length];
            int next = 0;
            foreach (float x in GroundDummyXs) dummies[next++] = BuildDummy(parent, sprite, config, new Vector2(x, 0f));
            foreach (float x in LowPostXs) dummies[next++] = BuildDummy(parent, sprite, config, new Vector2(x, config.strawTrial.lowPostHeight));
            foreach (float x in TallPostXs) dummies[next++] = BuildDummy(parent, sprite, config, new Vector2(x, config.strawTrial.tallPostHeight));

            var game = sign.gameObject.AddComponent<StrawTrialGame>();
            game.ConfigureActivity(config, lam, actions, 1.5f);
            game.Configure(dummies);
            return game;
        }

        private static StrawDummy2D BuildDummy(Transform parent, Sprite sprite, FlashbackConfig config, Vector2 position)
        {
            var go = new GameObject($"StrawDummy_{position.x}") { layer = FighterLayer };
            go.transform.SetParent(parent, false);
            go.transform.position = position;

            Transform visual = new GameObject("Visual").transform;
            visual.SetParent(go.transform, false);
            CreateBox("Pole", visual, sprite, new Vector2(0f, 0.5f), new Vector2(0.15f, 1f), DongHoPalette.NauDat, 4);
            SpriteRenderer straw = CreateBox("Straw", visual, sprite, new Vector2(0f, 1.35f), new Vector2(0.8f, 1.7f), DongHoPalette.VangHoaHoe, 5);
            CreateBox("Arms", visual, sprite, new Vector2(0f, 1.6f), new Vector2(1.3f, 0.2f), DongHoPalette.NauDat, 6);

            var health = go.AddComponent<HealthComponent>();
            health.Configure(config.strawTrial.dummyHealth, new[] { straw });
            // The hurtbox starts above the pole, so a single jump under a tall post cannot reach it.
            BoxCollider2D hurtbox = BuildHurtbox(go.transform, sprite, health, isPlayer: false, new Vector2(0.8f, 1.7f), new Vector2(0f, 1.35f));

            var dummy = go.AddComponent<StrawDummy2D>();
            dummy.Configure(visual, hurtbox);
            return dummy;
        }

        private static FlashbackActivity BuildMockFight(Transform parent, Sprite sprite, FlashbackConfig config,
            PlayerController lam, InputActionAsset actions, StageCameraController cam)
        {
            Transform sign = CreatePoint("MockFight", parent, MockCenterX - 8f);
            BuildFlag(sign, sprite, DongHoPalette.XanhLa);

            BoxCollider2D left = CreateWall("MockWall_Left", parent, MockCenterX - ArenaHalfWidth + WallThickness * 0.5f);
            BoxCollider2D right = CreateWall("MockWall_Right", parent, MockCenterX + ArenaHalfWidth - WallThickness * 0.5f);

            MovementConfig childMovement = Ensure<MovementConfig>($"{LamDir}/PlaymateMovementConfig.asset", asset =>
            {
                asset.moveSpeed = 2.8f;
                asset.standingWidth = 0.8f;
                asset.standingHeight = 2f;
            });

            Color[] shirts = { DongHoPalette.VangHoaHoe, DongHoPalette.NauDat, DongHoPalette.XanhCham };
            var children = new Playmate[shirts.Length];
            var spawns = new Vector2[shirts.Length];
            for (int i = 0; i < children.Length; i++)
            {
                spawns[i] = new Vector2(MockCenterX + 1f + i * 3f, 0f);
                Rig rig = BuildRig($"Child_{i + 1}", parent, sprite, childMovement, spawns[i], shirts[i], DongHoPalette.TrangDiep,
                    HitReceiverHealth, isPlayer: false);
                rig.motor.SetWorldBounds(MockCenterX - ArenaHalfWidth + 1f, MockCenterX + ArenaHalfWidth - 1f);
                SpriteRenderer raised = CreateBox("RaisedStick", rig.visual, sprite, new Vector2(0.3f, 2.5f), new Vector2(0.12f, 1.1f), DongHoPalette.NauBun, 12);
                raised.enabled = false;
                children[i] = rig.go.AddComponent<Playmate>();
                children[i].Configure(rig.hitbox, rig.visual, raised);
            }

            var game = sign.gameObject.AddComponent<MockFightGame>();
            game.ConfigureActivity(config, lam, actions, 1.5f);
            game.Configure(children, spawns, left, right, MockCenterX, cam);
            return game;
        }

        private static StageCameraController EnsureCameraAndLight()
        {
            Camera cam = Object.FindAnyObjectByType<Camera>();
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
                cam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
                camGo.AddComponent<UniversalAdditionalCameraData>();
            }
            cam.orthographic = true;
            cam.orthographicSize = 6.75f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.Lerp(DongHoPalette.TrangDiep, DongHoPalette.VangHoaHoe, 0.35f); // dusk
            cam.allowHDR = false;
            cam.allowMSAA = false;

            Light2D light = Object.FindAnyObjectByType<Light2D>();
            if (light == null) light = new GameObject("Global Light 2D").AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.intensity = 1f;
            light.color = Color.white;

            var controller = cam.GetComponent<StageCameraController>();
            return controller != null ? controller : cam.gameObject.AddComponent<StageCameraController>();
        }

        // ------------------------------------------------------------------ Duel arena

        [MenuItem("HacHo/M6/Dựng đấu trường Lam vào scene đang mở", priority = 61)]
        private static void BuildDuelIntoOpenScene()
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSpritePath);
            var player = Object.FindAnyObjectByType<PlayerController>();
            var cam = Object.FindAnyObjectByType<StageCameraController>();
            if (sprite == null || player == null || cam == null || player.GetComponent<GrappleSystem>() == null)
            {
                Debug.LogError("[HacHo] Cần mở scene có Trường và camera trước.");
                return;
            }

            GameObject old = GameObject.Find(DuelRootName);
            if (old != null) Object.DestroyImmediate(old);

            float centerX = SceneView.lastActiveSceneView != null ? Mathf.Round(SceneView.lastActiveSceneView.pivot.x) : 0f;
            BuildDuelInto(null, centerX, sprite, cam, player);
            EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            Debug.Log($"[HacHo] Đã dựng đấu trường Lam ở x = {centerX}. Cần nền phẳng 24 đơn vị ở y = 0.");
        }

        /// <summary>
        /// Builds the duel around centerX (world); needs 24 units of flat ground at y = 0. Hook the closing panels
        /// (ke_sau_man3) to OnCleared of the returned arena.
        /// </summary>
        public static LamDuelArena BuildDuelInto(Transform parent, float centerX, Sprite sprite, StageCameraController cam,
            PlayerController truong)
        {
            LamDuelConfig config = EnsureDuelConfig();
            MovementConfig movement = EnsureLamMovement();

            var arena = new GameObject(DuelRootName);
            arena.transform.SetParent(parent, false);
            arena.transform.position = new Vector3(centerX, 0f, 0f);
            var trigger = arena.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(20f, 10f);
            trigger.offset = new Vector2(0f, 5f);

            BoxCollider2D left = CreateWall("ArenaWall_Left", arena.transform, centerX - ArenaHalfWidth);
            BoxCollider2D right = CreateWall("ArenaWall_Right", arena.transform, centerX + ArenaHalfWidth);

            var lamSpawn = new Vector2(centerX + 5f, 0f);
            Rig rig = BuildRig("Lam_Boss", arena.transform, sprite, movement, lamSpawn, DongHoPalette.XanhLa, DongHoPalette.DoSon,
                HitReceiverHealth, isPlayer: false);
            float inner = ArenaHalfWidth - WallThickness * 0.5f;
            rig.motor.SetWorldBounds(centerX - inner, centerX + inner);

            SpriteRenderer redFlash = CreateBox("RedFlash", rig.visual, sprite, new Vector2(0f, movement.standingHeight * 0.5f),
                new Vector2(movement.standingWidth, movement.standingHeight), DongHoPalette.DoSon, 10);
            redFlash.enabled = false;
            var swords = new GameObject("TwinSwords");
            swords.transform.SetParent(rig.visual, false);
            CreateBox("Sword_1", swords.transform, sprite, new Vector2(0.75f, 1.8f), new Vector2(0.9f, 0.1f), DongHoPalette.TrangDiep, 12);
            CreateBox("Sword_2", swords.transform, sprite, new Vector2(0.65f, 1.4f), new Vector2(0.9f, 0.1f), DongHoPalette.TrangDiep, 12);

            var brain = rig.go.AddComponent<LamBossBrain>();
            brain.Configure(config, truong, rig.hitbox, rig.visual, rig.telegraph, redFlash, swords);

            var bar = arena.AddComponent<LamStanceBarUI>();
            bar.Configure(brain);
            bar.enabled = false;

            var duel = arena.AddComponent<LamDuelArena>();
            duel.Configure(cam, centerX, new Vector2(centerX - 9.5f, 0f), left, right, truong, brain, lamSpawn, bar);
            AssetDatabase.SaveAssets();
            return duel;
        }

        // ------------------------------------------------------------------ Shared grey-box parts

        /// <summary>Body, hurtbox, hitbox, HP and motor of a fighter; same set-up as the other grey-box builders.</summary>
        private static Rig BuildRig(string name, Transform parent, Sprite sprite, MovementConfig movement, Vector2 position,
            Color bodyColor, Color sashColor, int maxHealth, bool isPlayer)
        {
            var size = new Vector2(movement.standingWidth, movement.standingHeight);
            var center = new Vector2(0f, size.y * 0.5f);

            var rig = new Rig { go = new GameObject(name) { layer = FighterLayer } };
            rig.go.transform.SetParent(parent, false);
            rig.go.transform.position = position;

            var rb = rig.go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.gravityScale = 0f;
            var body = rig.go.AddComponent<BoxCollider2D>();
            body.size = size;
            body.offset = center;

            rig.visual = new GameObject("Visual").transform;
            rig.visual.SetParent(rig.go.transform, false);
            SpriteRenderer outline = CreateBox("Outline", rig.visual, sprite, center, size + new Vector2(0.125f, 0.125f), DongHoPalette.DenThan, 7);
            SpriteRenderer bodyBox = CreateBox("Body", rig.visual, sprite, center, size, bodyColor, 8);
            SpriteRenderer sash = CreateBox("Sash", rig.visual, sprite, new Vector2(0f, size.y * 0.43f), new Vector2(size.x, 0.35f), sashColor, 9);
            SpriteRenderer eye = CreateBox("FacingEye", rig.visual, sprite, new Vector2(size.x * 0.31f, size.y * 0.83f), new Vector2(0.35f, 0.25f), DongHoPalette.TrangDiep, 9);
            rig.telegraph = CreateBox("Telegraph", rig.visual, sprite, new Vector2(0f, size.y + 0.35f), new Vector2(0.5f, 0.5f), DongHoPalette.VangHoaHoe, 14);
            rig.telegraph.enabled = false;

            var cueIcon = new GameObject("DrumCueIcon");
            cueIcon.transform.SetParent(rig.go.transform, false);
            cueIcon.AddComponent<DrumCueOverheadIcon>().Configure(sprite, new Vector3(0f, size.y + 0.9f, 0f));

            rig.health = rig.go.AddComponent<HealthComponent>();
            rig.health.Configure(maxHealth, new[] { outline, bodyBox, sash, eye }, usePostHitInvuln: isPlayer);
            BoxCollider2D hurtbox = BuildHurtbox(rig.go.transform, sprite, rig.health, isPlayer, size, center);

            var hitboxGo = new GameObject("Hitbox") { layer = HitboxLayer };
            hitboxGo.transform.SetParent(rig.go.transform, false);
            var hitboxCollider = hitboxGo.AddComponent<BoxCollider2D>();
            hitboxCollider.isTrigger = true;
            hitboxCollider.enabled = false;
            SpriteRenderer flash = CreateBox("SlashFlash", hitboxGo.transform, sprite, Vector2.zero, Vector2.one, DongHoPalette.VangHoaHoe, 15);
            flash.enabled = false;
            rig.hitbox = hitboxGo.AddComponent<Hitbox2D>();
            rig.hitbox.SetAttackFlashVisual(flash);
            hitboxGo.AddComponent<DebugBoxOverlay>().Configure(sprite, WithAlpha(DongHoPalette.DoSon, 0.55f), 50, true);

            rig.motor = rig.go.AddComponent<FighterMotor>();
            rig.motor.SetConfig(movement);
            rig.motor.SetReferences(rig.visual, hurtbox);
            return rig;
        }

        private static BoxCollider2D BuildHurtbox(Transform parent, Sprite sprite, HealthComponent health, bool isPlayer,
            Vector2 size, Vector2 offset)
        {
            var go = new GameObject("Hurtbox") { layer = HurtboxLayer };
            go.transform.SetParent(parent, false);
            var hurtbox = go.AddComponent<BoxCollider2D>();
            hurtbox.isTrigger = true;
            hurtbox.size = size;
            hurtbox.offset = offset;
            go.AddComponent<Hurtbox2D>().Configure(health, isPlayer);
            go.AddComponent<DebugBoxOverlay>().Configure(sprite, WithAlpha(DongHoPalette.XanhLa, 0.4f), 45, true);
            return hurtbox;
        }

        private static void BuildFlag(Transform sign, Sprite sprite, Color color)
        {
            CreateBox("Pole", sign, sprite, new Vector2(0f, 1.3f), new Vector2(0.15f, 2.6f), DongHoPalette.NauDat, 1);
            CreateBox("Flag", sign, sprite, new Vector2(0.5f, 2.3f), new Vector2(0.9f, 0.6f), color, 1);
        }

        private static Transform CreatePoint(string name, Transform parent, float worldX)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(worldX, 0f, 0f);
            return go.transform;
        }

        private static void CreateSolid(string name, Transform parent, Sprite sprite, Vector2 center, Vector2 size, Color color)
        {
            var go = new GameObject(name) { layer = GroundLayer };
            go.transform.SetParent(parent, false);
            go.transform.position = center;
            go.AddComponent<BoxCollider2D>().size = size;
            CreateBox("Visual", go.transform, sprite, Vector2.zero, size, color, -5);
        }

        private static BoxCollider2D CreateWall(string name, Transform parent, float worldX)
        {
            var go = new GameObject(name) { layer = GroundLayer };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(worldX, 5f, 0f);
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

        // ------------------------------------------------------------------ Data, created only when missing

        [MenuItem("HacHo/M6/Tạo dữ liệu Lam còn thiếu", priority = 62)]
        private static void CreateMissingData()
        {
            EnsureLamPlayerDef();
            EnsureFlashbackConfig();
            EnsureDuelConfig();
            EnsureStringTable();
            AssetDatabase.SaveAssets();
        }

        private static MovementConfig EnsureLamMovement()
        {
            return Ensure<MovementConfig>($"{LamDir}/LamMovementConfig.asset", asset =>
            {
                asset.moveSpeed = 4.8f; // GDD v2 §3
                asset.maxJumps = 2;
            });
        }

        private static LamPlayerDef EnsureLamPlayerDef()
        {
            MovementConfig movement = EnsureLamMovement();
            WeaponDef swords = EnsureTwinSwords();
            return Ensure<LamPlayerDef>($"{LamDir}/LamPlayerDef.asset", asset =>
            {
                asset.movement = movement;
                asset.twinSwords = swords;
            });
        }

        private static WeaponDef EnsureTwinSwords()
        {
            // GDD v2 §8: reach 1.1, 3 / 8, never breaks. Frames: Đề xuất. Box as in M2DataBuilder: from 0.4 to the reach.
            var size = new Vector2(0.7f, 0.9f);
            var offset = new Vector2(0.75f, 1.7f);
            AttackDef light = M0SceneBuilder.EnsureAttack("Attack_song_kiem_nhe", "song_kiem_nhe", "Song kiếm (nhẹ)", AttackHeight.Giua,
                3, 3, 3, 6, 2.5f, 0.22f, false, false, false, 3, 0f, size, offset, directory: WeaponsDir, overwrite: false);
            AttackDef heavy = M0SceneBuilder.EnsureAttack("Attack_song_kiem_nang", "song_kiem_nang", "Hai kiếm chéo", AttackHeight.Giua,
                8, 9, 4, 15, 6f, 0.45f, true, true, false, 6, 0.1f, size, offset, directory: WeaponsDir, overwrite: false);

            return Ensure<WeaponDef>($"{WeaponsDir}/Weapon_song_kiem.asset", asset =>
            {
                asset.weaponId = "song_kiem";
                asset.displayName = "Song kiếm gỗ"; // docs/04 §4: no real blades in the flashback
                asset.strength = "Rất nhanh, không gãy";
                asset.weakness = "Tầm ngắn, đòn nhẹ";
                asset.reach = 1.1f;
                asset.maxDurability = 0;
                asset.lightAttack = light;
                asset.heavyAttack = heavy;
                asset.throwAttack = null;
                asset.throwMode = WeaponThrowMode.HeavyAttack;
                asset.color = DongHoPalette.VangHoaHoe;
                asset.visualSize = new Vector2(0.95f, 0.22f);
            });
        }

        private static FlashbackConfig EnsureFlashbackConfig()
        {
            AttackDef tap = M0SceneBuilder.EnsureAttack("Attack_que_cham", "que_cham", "Que chạm", AttackHeight.Giua,
                0, 1, 6, 1, 1.2f, 0.12f, false, false, false, 0, 0f, new Vector2(1.1f, 0.6f), new Vector2(0.9f, 1.5f),
                directory: LamDir, overwrite: false);
            return Ensure<FlashbackConfig>($"{LamDir}/FlashbackConfig.asset", asset => asset.stickTap = tap);
        }

        private static LamDuelConfig EnsureDuelConfig()
        {
            var chain = new AttackDef[LamAttackSpecs.SwordChain.Length];
            for (int i = 0; i < chain.Length; i++) chain[i] = EnsureBossAttack(LamAttackSpecs.SwordChain[i]);
            AttackDef xuatSon = EnsureBossAttack(LamAttackSpecs.HoXuatSon);
            AttackDef viTao = EnsureBossAttack(LamAttackSpecs.HoViTao);
            AttackDef trao = EnsureBossAttack(LamAttackSpecs.HoTrao);

            return Ensure<LamDuelConfig>($"{BossesDir}/LamDuelConfig.asset", asset =>
            {
                asset.swordChain = chain;
                asset.hoXuatSon.attack = xuatSon;
                asset.hoViTao.attack = viTao;
                asset.hoTrao.attack = trao;
            });
        }

        private static AttackDef EnsureBossAttack(in StaffAttackSpec spec)
        {
            return M0SceneBuilder.EnsureAttack($"Attack_{spec.AttackId}", spec.AttackId, spec.DisplayName, spec.Height,
                spec.Damage, spec.StartupFrames, spec.ActiveFrames, spec.RecoveryFrames, spec.KnockbackSpeed, spec.HitstunSeconds,
                spec.IsHeavy, breaksGuard: false, knocksDown: spec.Height == AttackHeight.Thap, hitstopFrames: spec.IsHeavy ? 8 : 4,
                screenShake: spec.IsHeavy ? 0.12f : 0f, spec.HitboxSize, spec.HitboxOffset, directory: BossesDir, overwrite: false);
        }

        private static StringTable EnsureStringTable()
        {
            // A table of its own: StringTable_vi already exists and is edited by hand.
            // TODO(thiết kế): placeholder lines after docs/04 §4 (HT-a, HT-d); the real script needs approval.
            return Ensure<StringTable>($"{StoryDir}/StringTable_hoi_tuong_lam_vi.asset", table => table.SetEntries(new[]
            {
                new StringTableEntry(StoryPanelPlayer.AdvanceHintKey, "J / Enter / nút A: xem tiếp"),
                new StringTableEntry(StoryPanelPlayer.SkipHintKey, "Giữ để bỏ qua"),
                new StringTableEntry("story.ke_hoi_tuong_tu_choi.1", "Lam xin ông dạy quyền. (tạm)"),
                new StringTableEntry("story.ke_hoi_tuong_tu_choi.2", "Ông lắc đầu. (tạm)"),
                new StringTableEntry("story.ke_hoi_tuong_bat_gap.1", "Chạng vạng, ông bắt gặp Lam tập bên bờ ao. (tạm)"),
                new StringTableEntry("story.ke_hoi_tuong_bat_gap.2",
                    "Ông giật lấy kiếm gỗ.\nÔng: Quyền này chỉ truyền cho một người. (tạm)"),
                new StringTableEntry("story.ke_hoi_tuong_bat_gap.3", "Lam giấu trang quyền đã chép lén. (tạm)")
            }));
        }

        private static StorySequenceDef EnsureSequence(string id, int panelCount)
        {
            return Ensure<StorySequenceDef>($"{StoryDir}/{id}.asset", sequence =>
            {
                sequence.id = id;
                for (int i = 1; i <= panelCount; i++)
                {
                    sequence.panels.Add(new StoryPanelDef { id = $"{id}_{i}", captionKey = $"story.{id}.{i}" });
                }
            });
        }

        private static T Ensure<T>(string path, Action<T> fill) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;

            Directory.CreateDirectory(Path.GetDirectoryName(path));
            asset = ScriptableObject.CreateInstance<T>();
            fill(asset);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
