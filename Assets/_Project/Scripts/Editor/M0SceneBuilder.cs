using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace HacHo.Editor
{
    /// <summary>
    /// Auto-builds and opens the complete GDD v2 M0 + M1 grey-box scene (Man1_HaDe.unity):
    /// M0 movement/combo/guard/parry/charge + M1 Grapple, 4 Drum Cues, InnerEnergy, Parry Seal,
    /// EnemyDirector (3/4/5 & 1 during grapple), all 5 Lính Bóng variants, and hidden Tâm.
    /// </summary>
    [InitializeOnLoad]
    public static partial class M0SceneBuilder
    {
        private const string VersionPrefKey = "HacHo_M0_AutoBuildVersion";
        private const string CurrentBuildVersion = "M2_boss_v1"; // enemy weapon drops, autosave after the locked area, M2 test scene

        private const string ScenePath = "Assets/_Project/Scenes/Man1_HaDe.unity";
        private const string WhiteSpritePath = "Assets/_Project/Art/Sprites/pixel_white.png";
        private const string MovementConfigPath = "Assets/_Project/Data/TruongMovementConfig.asset";
        private const string GuardConfigPath = "Assets/_Project/Data/TruongGuardConfig.asset";
        private const string InnerEnergyConfigPath = "Assets/_Project/Data/TruongInnerEnergyConfig.asset";
        private const string GrappleConfigPath = "Assets/_Project/Data/TruongGrappleConfig.asset";
        private const string DrumCueConfigPath = "Assets/_Project/Data/DrumCueConfig.asset";
        private const string TamConfigPath = "Assets/_Project/Data/TamConfig.asset";
        private const string DifficultyConfigPath = "Assets/_Project/Data/Difficulty/DifficultyConfig.asset";
        private const string InputActionsPath = "Assets/_Project/Input/HacHoControls.inputactions";
        private const string AttacksDir = "Assets/_Project/Data/Attacks";
        private const string EnemiesDir = "Assets/_Project/Data/Enemies";
        private const string PickupsDir = "Assets/_Project/Data/Pickups";

        private const int GroundLayer = 6;
        private const int FighterLayer = 7;
        private const int HitboxLayer = 8;
        private const int HurtboxLayer = 9;

        static M0SceneBuilder()
        {
            EditorApplication.delayCall += AutoBuildOnceOnReload;
        }

        private static void AutoBuildOnceOnReload()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += AutoBuildOnceOnReload;
                return;
            }

            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorPrefs.GetString(VersionPrefKey, "") == CurrentBuildVersion) return;

            BuildM2TestScene(); // also builds Man1_HaDe
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            EditorPrefs.SetString(VersionPrefKey, CurrentBuildVersion);
        }

        [MenuItem("HacHo/M1/Dựng lại Scene Man1_HaDe (M0 + M1 5 Lính Bóng)", priority = 9)]
        [MenuItem("HacHo/M0/Dựng lại toàn bộ Scene Man1_HaDe (GDD v2 M0)", priority = 10)]
        public static void BuildFullM0Scene()
        {
            Sprite whiteSprite = EnsureWhitePixelSprite();
            MovementConfig moveConfig = EnsureTruongMovementConfig();
            GuardConfig guardConfig = EnsureTruongGuardConfig();
            InnerEnergyConfig innerEnergyConfig = EnsureInnerEnergyConfig();
            GrappleConfig grappleConfig = EnsureGrappleConfig();
            DrumCueConfig drumCueConfig = EnsureDrumCueConfig();
            TamConfig tamConfig = EnsureTamConfig();
            DifficultyConfig diffConfig = EnsureDifficultyConfig();
            InputActionAsset inputAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);

            M3PickupDataBuilder.EnsureAll(); // after the white sprite: PickupConfig references it

            // GDD v2 §4.1: 6 unarmed player AttackDefs
            AttackDef atkNhe1 = EnsureAttack("Attack_nhe_1", "nhe_1", "Đấm nhẹ 1", AttackHeight.Giua, 4, 4, 3, 8, 2.5f, 0.22f, false, false, false, 4, 0f, new Vector2(1.1f, 0.9f), new Vector2(0.95f, 1.75f));
            AttackDef atkNhe2 = EnsureAttack("Attack_nhe_2", "nhe_2", "Đấm nhẹ 2", AttackHeight.Giua, 4, 4, 3, 9, 2.8f, 0.24f, false, false, false, 4, 0f, new Vector2(1.15f, 0.9f), new Vector2(1.0f, 1.75f));
            AttackDef atkNhe3 = EnsureAttack("Attack_nhe_3", "nhe_3", "Đấm nhẹ 3 (Choáng)", AttackHeight.Giua, 6, 6, 3, 14, 4.5f, 0.60f, false, false, false, 4, 0f, new Vector2(1.3f, 1.0f), new Vector2(1.1f, 1.75f));
            AttackDef atkTuLuc = EnsureAttack("Attack_tu_luc", "tu_luc", "Đòn tụ lực", AttackHeight.Giua, 16, 8, 4, 18, 9.5f, 0.50f, true, true, false, 8, 0.14f, new Vector2(1.45f, 1.15f), new Vector2(1.15f, 1.7f));
            AttackDef atkQuetChan = EnsureAttack("Attack_quet_chan", "quet_chan", "Quét chân (S+J)", AttackHeight.Thap, 5, 6, 3, 14, 3.5f, 0.65f, false, false, true, 4, 0f, new Vector2(1.35f, 0.65f), new Vector2(1.05f, 0.55f));
            AttackDef atkDaBay = EnsureAttack("Attack_da_bay", "da_bay", "Đá bay", AttackHeight.Giua, 6, 5, 6, 10, 4.5f, 0.35f, false, false, false, 4, 0f, new Vector2(1.15f, 1.1f), new Vector2(0.9f, 0.95f));

            // M1-07: Lính Bóng AttackDefs matching GDD v2 §13.1
            AttackDef atkLbPunch1 = EnsureAttack("Attack_lb_tay_khong_1", "lb_dam_1", "Lính Bóng đấm 1 (Giữa)", AttackHeight.Giua, 6, 16, 4, 12, 3.2f, 0.22f, false, false, false, 4, 0f, new Vector2(1.1f, 0.9f), new Vector2(0.95f, 1.7f));
            AttackDef atkLbPunch2 = EnsureAttack("Attack_lb_tay_khong_2", "lb_dam_2", "Lính Bóng đấm 2 (Giữa)", AttackHeight.Giua, 8, 14, 4, 18, 4.5f, 0.28f, false, false, false, 4, 0f, new Vector2(1.2f, 0.95f), new Vector2(1.0f, 1.7f));
            AttackDef atkLbDao = EnsureAttack("Attack_lb_dao_dam", "lb_dao_dam", "Lính Bóng Dao đâm nhanh (Giữa)", AttackHeight.Giua, 10, 14, 4, 18, 4.2f, 0.28f, false, false, false, 4, 0f, new Vector2(1.4f, 0.85f), new Vector2(1.15f, 1.7f));
            AttackDef atkLbGay = EnsureAttack("Attack_lb_gay_quet", "lb_gay_quet", "Lính Bóng Gậy quét xa (Cao)", AttackHeight.Cao, 10, 22, 5, 20, 4.8f, 0.30f, false, false, false, 4, 0f, new Vector2(2.0f, 0.65f), new Vector2(1.35f, 2.35f), AttackDeliveryKind.AreaOfEffect);
            AttackDef atkLbNemBun = EnsureAttack("Attack_lb_nem_bun", "lb_nem_bun", "Ném bùn (Giữa, chậm 1s)", AttackHeight.Giua, 5, 20, 4, 24, 2.0f, 0.18f, false, false, false, 2, 0f, new Vector2(0.45f, 0.45f), new Vector2(0.8f, 1.75f));

            // M1-07: 5 Lính Bóng EnemyDef ScriptableObjects (HP: 20, 18, 24, 14, 30)
            EnemyDef defTayKhong = EnsureEnemyDef(
                "Enemy_linh_bong_tay_khong", "linh_bong_tay_khong", "Lính Bóng Tay Không", EnemyArchetype.TayKhong, "",
                maxHp: 20, moveFactor: 0.62f, preferredRange: 1.55f, attackRange: 1.75f, retreatRange: 0f, cooldown: 1.55f,
                primary: atkLbPunch1, secondary: atkLbPunch2, lungeSpeed: 0f, canGuard: true,
                bodyColor: DongHoPalette.XanhCham, accentColor: DongHoPalette.TrangDiep);

            EnemyDef defDao = EnsureEnemyDef(
                "Enemy_linh_bong_dao", "linh_bong_dao", "Lính Bóng Dao", EnemyArchetype.Dao, "dao",
                maxHp: 18, moveFactor: 0.78f, preferredRange: 2.3f, attackRange: 2.8f, retreatRange: 0f, cooldown: 1.65f,
                primary: atkLbDao, secondary: null, lungeSpeed: 6.5f, canGuard: false,
                bodyColor: DongHoPalette.XanhCham, accentColor: DongHoPalette.DoSon);

            EnemyDef defGay = EnsureEnemyDef(
                "Enemy_linh_bong_gay", "linh_bong_gay", "Lính Bóng Gậy", EnemyArchetype.Gay, "gay_tre",
                maxHp: 24, moveFactor: 0.56f, preferredRange: 2.2f, attackRange: 2.45f, retreatRange: 0f, cooldown: 1.95f,
                primary: atkLbGay, secondary: null, lungeSpeed: 0f, canGuard: false,
                bodyColor: DongHoPalette.XanhCham, accentColor: DongHoPalette.VangHoaHoe);

            EnemyDef defNemBun = EnsureEnemyDef(
                "Enemy_linh_bong_nem_bun", "linh_bong_nem_bun", "Lính Bóng Ném Bùn", EnemyArchetype.NemBun, "",
                maxHp: 14, moveFactor: 0.58f, preferredRange: 6.5f, attackRange: 8.5f, retreatRange: 3.4f, cooldown: 2.4f,
                primary: atkLbNemBun, secondary: null, lungeSpeed: 0f, canGuard: false,
                bodyColor: DongHoPalette.XanhCham, accentColor: DongHoPalette.NauBun);

            EnemyDef defVat = EnsureEnemyDef(
                "Enemy_linh_bong_vat", "linh_bong_vat", "Lính Bóng Vật", EnemyArchetype.Vat, "",
                maxHp: 30, moveFactor: 0.52f, preferredRange: 1.6f, attackRange: 2.2f, retreatRange: 0f, cooldown: 2.3f,
                primary: atkLbPunch1, secondary: null, lungeSpeed: 0f, canGuard: false,
                bodyColor: DongHoPalette.XanhCham, accentColor: DongHoPalette.XanhLa);

            M2DataBuilder.Content m2 = M2DataBuilder.EnsureAll();
            LinkDropWeapons(m2, defDao, defGay);

            Scene scene = File.Exists(ScenePath)
                ? EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single)
                : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            DestroyRootIfExists("M2_Pickups");
            DestroyRootIfExists("Environment");
            DestroyRootIfExists("Parallax");
            DestroyRootIfExists("M1_Services");
            DestroyRootIfExists("Truong");
            DestroyRootIfExists("TrainingDummy");
            DestroyRootIfExists("Enemy_GuardTest");
            DestroyRootIfExists("ArenaSection_01");
            DestroyRootIfExists("M0_HudAndDebug");
            DestroyRootIfExists("M3_Breakables");
            DestroyRootIfExists("SaveService");
            DestroyRootIfExists("SaveStation_man1_khu1_dau");

            Camera mainCam = EnsureCameraAndLight();

            // M1 runtime services (DrumCueService, EnemyDirector, TamService)
            var servicesGo = new GameObject("M1_Services");
            servicesGo.AddComponent<DrumCueService>().Configure(drumCueConfig);
            servicesGo.AddComponent<EnemyDirector>();
            servicesGo.AddComponent<TamService>().Configure(tamConfig);

            var envRoot = new GameObject("Environment");
            BuildGroundAndPlatforms(envRoot.transform, whiteSprite);

            var parallaxRoot = new GameObject("Parallax");
            BuildParallaxLayers(parallaxRoot.transform, mainCam.transform, whiteSprite);

            GameObject truong = BuildTruong(
                whiteSprite,
                moveConfig,
                guardConfig,
                innerEnergyConfig,
                grappleConfig,
                inputAsset,
                atkNhe1,
                atkNhe2,
                atkNhe3,
                atkTuLuc,
                atkQuetChan,
                atkDaBay);

            // M2-01/02/08: weapons, special moves and two test pickups
            M2DataBuilder.AddToTruong(truong, whiteSprite, m2);
            M2DataBuilder.BuildPickups(whiteSprite, m2);

            // M3-05/06: wallet, breakables and the start rest hut. StoryPanelPlayer waits for a pause flow.
            truong.AddComponent<CoinWallet>();
            truong.AddComponent<CoinSaveBinding>();
            new GameObject("SaveService").AddComponent<SaveService>();
            BuildBreakables(whiteSprite);
            BuildSaveStation(whiteSprite, new Vector2(2f, 0f), "man1_ha_de", "man1_khu1_dau");

            var camController = mainCam.GetComponent<StageCameraController>()
                                ?? mainCam.gameObject.AddComponent<StageCameraController>();
            camController.Configure(truong.transform, 4.25f, 2.0f, 98.0f);
            mainCam.transform.position = new Vector3(2.0f, 4.25f, -10f);

            BuildTrainingDummy(whiteSprite, new Vector2(6.5f, 0f));

            // Solo practice enemy at x=17: linh_bong_tay_khong (test Guard, Parry, Feint, Stagger -> Grapple!)
            BuildLinhBongEnemy("Enemy_GuardTest", null, whiteSprite, moveConfig, defTayKhong, truong.transform, new Vector2(17f, 0f));

            // M1 Locked Arena Section at x=36..58 containing ALL 5 Lính Bóng variants!
            BuildM1ArenaSection(
                whiteSprite,
                moveConfig,
                new[] { defTayKhong, defDao, defGay, defNemBun, defVat },
                camController,
                truong.transform);

            var hudGo = new GameObject("M0_HudAndDebug");
            var hud = hudGo.AddComponent<M0HudAndDebugUI>();
            hud.Configure(
                truong.GetComponent<HealthComponent>(),
                truong.GetComponent<GuardSystem>(),
                diffConfig,
                truong.GetComponent<InnerEnergy>(),
                truong.GetComponent<GrappleSystem>());

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();

            Selection.activeGameObject = truong;
            if (SceneView.lastActiveSceneView != null)
            {
                SceneView.lastActiveSceneView.in2DMode = true;
                SceneView.lastActiveSceneView.LookAt(new Vector3(4f, 3f, 0f), Quaternion.identity, 10f);
                SceneView.lastActiveSceneView.Repaint();
            }

            Debug.Log("[HacHo] ĐÃ DỰNG XONG SCENE MAN1_HADE (M0 + M1 ĐỦ 5 LÍNH BÓNG, VẬT, 4 NHỊP TRỐNG, HÓA GIẢI DẤU SON, NỘI KHÍ 3 VẠCH, TÂM ẨN)!");
        }

        /// <summary>Fills EnemyDef.dropWeapon from dropWeaponId; keeps a weapon chosen by hand.</summary>
        private static void LinkDropWeapons(M2DataBuilder.Content content, params EnemyDef[] defs)
        {
            foreach (EnemyDef def in defs)
            {
                if (def == null || def.dropWeapon != null) continue;
                foreach (WeaponDef weapon in new[] { content.gayTre, content.con, content.xich, content.dao })
                {
                    if (weapon == null || weapon.weaponId != def.dropWeaponId) continue;
                    def.dropWeapon = weapon;
                    EditorUtility.SetDirty(def);
                }
            }
        }

        private static Camera EnsureCameraAndLight()
        {
            Camera cam = Object.FindAnyObjectByType<Camera>();
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
                camGo.AddComponent<UniversalAdditionalCameraData>();
            }

            cam.orthographic = true;
            cam.orthographicSize = 216f / 2f / 16f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = DongHoPalette.TrangDiep;
            cam.allowHDR = false;
            cam.allowMSAA = false;
            cam.allowDynamicResolution = false;

            // HD art, no Pixel Perfect Camera (user decision 23/12): drop one left by an older build.
            var pixelPerfect = cam.GetComponent<PixelPerfectCamera>();
            if (pixelPerfect != null) Object.DestroyImmediate(pixelPerfect);

            Light2D light = Object.FindAnyObjectByType<Light2D>();
            if (light == null)
            {
                var lightGo = new GameObject("Global Light 2D");
                light = lightGo.AddComponent<Light2D>();
            }

            light.lightType = Light2D.LightType.Global;
            light.intensity = 1f;
            light.color = Color.white;

            return cam;
        }

        private static void BuildGroundAndPlatforms(Transform parent, Sprite sprite)
        {
            CreateSolidBox("Ground_Main_120u", parent, sprite, new Vector2(50f, -1.5f), new Vector2(120f, 3.0f), DongHoPalette.NauBun, 0, GroundLayer, true);
            CreateSolidBox("Ground_TopEdge", parent, sprite, new Vector2(50f, -0.0625f), new Vector2(120f, 0.125f), DongHoPalette.DenThan, 1, 0, false);

            // Jump apex is 2.5 units (TruongMovementConfig.jumpHeight). A platform top is at most 1.85 above the
            // surface it is jumped from, leaving 0.65 of the arc to drift onto it (user 23/12: 2.25 and 2.5 were too high).
            CreatePlatform("Platform_01_Low", parent, sprite, new Vector2(12f, 1.35f), new Vector2(4.5f, 0.5f));
            CreatePlatform("Platform_02_Mid", parent, sprite, new Vector2(24f, 1.6f), new Vector2(5f, 0.5f));
            CreatePlatform("Platform_03_ArenaHigh", parent, sprite, new Vector2(46f, 1.6f), new Vector2(6f, 0.5f));
            CreatePlatform("Platform_04_StepA", parent, sprite, new Vector2(66f, 1.35f), new Vector2(4.5f, 0.5f));
            CreatePlatform("Platform_05_StepB", parent, sprite, new Vector2(73f, 2.70f), new Vector2(5f, 0.5f));  // top 2.95: reached from StepA (+1.35), not from the ground
            CreatePlatform("Platform_06_End", parent, sprite, new Vector2(90f, 1.6f), new Vector2(6f, 0.5f));

            CreateSolidBox("HighAttackRef_Line", parent, sprite, new Vector2(-4f, 2.2f), new Vector2(3.5f, 0.125f), DongHoPalette.DoSon, -1, 0, false);

            for (int x = 0; x <= 100; x += 20)
            {
                var marker = new GameObject($"FestivalFlag_{x}u");
                marker.transform.SetParent(parent, false);
                marker.transform.position = new Vector3(x, 0f, 0f);

                CreateSolidBox("Pole", marker.transform, sprite, new Vector2(0f, 2.25f), new Vector2(0.1875f, 4.5f), DongHoPalette.DenThan, -2, 0, false);
                CreateSolidBox("Banner", marker.transform, sprite, new Vector2(0.625f, 3.875f), new Vector2(1.125f, 0.875f), DongHoPalette.DoSon, -2, 0, false);
                CreateSolidBox("Trim", marker.transform, sprite, new Vector2(0.625f, 3.5f), new Vector2(1.125f, 0.1875f), DongHoPalette.VangHoaHoe, -1, 0, false);
            }
        }

        private static void CreatePlatform(string name, Transform parent, Sprite sprite, Vector2 center, Vector2 size)
        {
            var container = new GameObject(name);
            container.layer = GroundLayer;
            container.transform.SetParent(parent, false);
            container.transform.localPosition = new Vector3(center.x, center.y, 0f);

            var col = container.AddComponent<BoxCollider2D>();
            col.size = size;

            CreateSolidBox("Fill", container.transform, sprite, Vector2.zero, size, DongHoPalette.NauBun, 0, 0, false);
            CreateSolidBox("Edge", container.transform, sprite, new Vector2(0f, size.y * 0.5f - 0.0625f), new Vector2(size.x, 0.125f), DongHoPalette.DenThan, 1, 0, false);
        }

        private static void BuildParallaxLayers(Transform parent, Transform camTransform, Sprite sprite)
        {
            var farLayer = new GameObject("Parallax_01_FarHorizon");
            farLayer.transform.SetParent(parent, false);
            farLayer.AddComponent<ParallaxLayer>().Configure(camTransform, 0.75f);

            Color farTint = Color.Lerp(DongHoPalette.XanhCham, DongHoPalette.TrangDiep, 0.55f);
            Color roofTint = Color.Lerp(DongHoPalette.NauDat, DongHoPalette.TrangDiep, 0.45f);

            CreateSolidBox("DistantDike", farLayer.transform, sprite, new Vector2(30f, 1.2f), new Vector2(160f, 2.4f), farTint, -20, 0, false);
            for (int i = -1; i <= 5; i++)
            {
                float bx = i * 24f + 8f;
                CreateSolidBox($"FarHouse_{i}", farLayer.transform, sprite, new Vector2(bx, 3.0f), new Vector2(5.5f, 2.0f), farTint, -19, 0, false);
                CreateSolidBox($"FarRoof_{i}", farLayer.transform, sprite, new Vector2(bx, 4.25f), new Vector2(6.5f, 0.75f), roofTint, -18, 0, false);
            }

            var midLayer = new GameObject("Parallax_02_MidBamboo");
            midLayer.transform.SetParent(parent, false);
            midLayer.AddComponent<ParallaxLayer>().Configure(camTransform, 0.40f);

            Color bambooLight = Color.Lerp(DongHoPalette.XanhLa, DongHoPalette.TrangDiep, 0.25f);
            for (int i = -1; i <= 10; i++)
            {
                float tx = i * 13f;
                float h = 3.5f + (i % 3) * 1.1f;
                CreateSolidBox($"BambooCluster_{i}", midLayer.transform, sprite, new Vector2(tx, h * 0.5f), new Vector2(3.2f, h), DongHoPalette.XanhLa, -10, 0, false);
                CreateSolidBox($"BambooAccent_{i}", midLayer.transform, sprite, new Vector2(tx + 1.8f, h * 0.35f), new Vector2(2.0f, h * 0.7f), bambooLight, -11, 0, false);
            }
        }

        private static GameObject BuildTruong(
            Sprite sprite,
            MovementConfig moveConfig,
            GuardConfig guardConfig,
            InnerEnergyConfig innerEnergyConfig,
            GrappleConfig grappleConfig,
            InputActionAsset inputAsset,
            AttackDef nhe1,
            AttackDef nhe2,
            AttackDef nhe3,
            AttackDef tuLuc,
            AttackDef quetChan,
            AttackDef daBay)
        {
            var truong = new GameObject("Truong");
            truong.tag = "Player";
            truong.layer = FighterLayer;
            truong.transform.position = Vector3.zero;

            var rb = truong.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.gravityScale = 0f;

            var bodyCol = truong.AddComponent<BoxCollider2D>();
            bodyCol.size = new Vector2(moveConfig.standingWidth, moveConfig.standingHeight);
            bodyCol.offset = new Vector2(0f, moveConfig.standingHeight * 0.5f);

            var visualRoot = new GameObject("Visual");
            visualRoot.transform.SetParent(truong.transform, false);

            GameObject outlineGo = CreateSolidBox("Outline", visualRoot.transform, sprite, new Vector2(0f, 1.5f), new Vector2(1.125f, 3.125f), DongHoPalette.DenThan, 9, 0, false);
            GameObject bodyGo = CreateSolidBox("Body_NauDat", visualRoot.transform, sprite, new Vector2(0f, 1.5f), new Vector2(1.0f, 3.0f), DongHoPalette.NauDat, 10, 0, false);
            GameObject beltGo = CreateSolidBox("Belt_VangHoaHoe", visualRoot.transform, sprite, new Vector2(0f, 1.25f), new Vector2(1.0f, 0.3125f), DongHoPalette.VangHoaHoe, 11, 0, false);
            GameObject eyeGo = CreateSolidBox("FacingIndicator", visualRoot.transform, sprite, new Vector2(0.3125f, 2.5f), new Vector2(0.375f, 0.3125f), DongHoPalette.TrangDiep, 11, 0, false);

            GameObject guardVisGo = CreateSolidBox("GuardShield", visualRoot.transform, sprite, new Vector2(0.625f, 1.5f), new Vector2(0.25f, 2.6f), DongHoPalette.VangHoaHoe, 12, 0, false);
            var guardRenderer = guardVisGo.GetComponent<SpriteRenderer>();
            guardRenderer.enabled = false;

            GameObject chargeAuraGo = CreateSolidBox("ChargeAura", visualRoot.transform, sprite, new Vector2(0f, 1.5f), new Vector2(1.2f, 2.2f), DongHoPalette.DenThan, 8, 0, false);
            var chargeRenderer = chargeAuraGo.GetComponent<SpriteRenderer>();
            chargeRenderer.enabled = false;

            // M1-04: Vermilion Parry Seal Effect child
            var sealGo = new GameObject("ParrySealEffect");
            sealGo.transform.SetParent(truong.transform, false);
            var parrySeal = sealGo.AddComponent<ParrySealEffect>();
            parrySeal.Configure(sprite);

            // M1-02: Drum Cue Overhead Icon child (for muted players)
            var cueIconGo = new GameObject("DrumCueIcon");
            cueIconGo.transform.SetParent(truong.transform, false);
            cueIconGo.AddComponent<DrumCueOverheadIcon>().Configure(sprite, new Vector3(0f, 3.65f, 0f));

            var innerEnergy = truong.AddComponent<InnerEnergy>();
            innerEnergy.Configure(innerEnergyConfig);

            var health = truong.AddComponent<HealthComponent>();
            health.Configure(
                100,
                new[]
                {
                    outlineGo.GetComponent<SpriteRenderer>(),
                    bodyGo.GetComponent<SpriteRenderer>(),
                    beltGo.GetComponent<SpriteRenderer>(),
                    eyeGo.GetComponent<SpriteRenderer>()
                },
                usePostHitInvuln: true,
                invulnDuration: 0.6f);
            health.SetParrySealEffect(parrySeal);

            var guard = truong.AddComponent<GuardSystem>();
            guard.Configure(guardConfig, guardRenderer);

            var hurtboxGo = new GameObject("Hurtbox");
            hurtboxGo.layer = HurtboxLayer;
            hurtboxGo.transform.SetParent(truong.transform, false);
            var hurtboxCol = hurtboxGo.AddComponent<BoxCollider2D>();
            hurtboxCol.isTrigger = true;
            hurtboxCol.size = new Vector2(moveConfig.standingWidth, moveConfig.standingHeight);
            hurtboxCol.offset = new Vector2(0f, moveConfig.standingHeight * 0.5f);
            hurtboxGo.AddComponent<Hurtbox2D>().Configure(health, isPlayer: true);
            hurtboxGo.AddComponent<DebugBoxOverlay>().Configure(sprite, new Color(DongHoPalette.XanhLa.r, DongHoPalette.XanhLa.g, DongHoPalette.XanhLa.b, 0.40f), 45, true);

            var hitboxGo = new GameObject("Hitbox");
            hitboxGo.layer = HitboxLayer;
            hitboxGo.transform.SetParent(truong.transform, false);
            var hitboxCol = hitboxGo.AddComponent<BoxCollider2D>();
            hitboxCol.isTrigger = true;
            hitboxCol.enabled = false;
            var slashVis = CreateSolidBox("SlashFlash", hitboxGo.transform, sprite, Vector2.zero, Vector2.one, DongHoPalette.DoSon, 15, 0, false).GetComponent<SpriteRenderer>();
            slashVis.enabled = false;
            var hitbox = hitboxGo.AddComponent<Hitbox2D>();
            hitbox.SetAttackFlashVisual(slashVis);
            hitboxGo.AddComponent<DebugBoxOverlay>().Configure(sprite, new Color(DongHoPalette.DoSon.r, DongHoPalette.DoSon.g, DongHoPalette.DoSon.b, 0.55f), 50, true);

            var motor = truong.AddComponent<FighterMotor>();
            motor.SetConfig(moveConfig);
            motor.SetReferences(visualRoot.transform, hurtboxCol);
            motor.SetWorldBounds(-9.5f, 109.5f);

            var combo = truong.AddComponent<ComboRunner>();
            combo.Configure(nhe1, nhe2, nhe3, tuLuc, quetChan, daBay, hitbox, chargeRenderer);

            var grapple = truong.AddComponent<GrappleSystem>();
            grapple.Configure(grappleConfig);

            var controller = truong.AddComponent<PlayerController>();
            controller.SetInputActions(inputAsset);

            return truong;
        }

        private static GameObject BuildTrainingDummy(Sprite sprite, Vector2 pos)
        {
            var dummy = new GameObject("TrainingDummy");
            dummy.transform.position = new Vector3(pos.x, pos.y, 0f);

            var visualRoot = new GameObject("Visual");
            visualRoot.transform.SetParent(dummy.transform, false);

            CreateSolidBox("Stand", visualRoot.transform, sprite, new Vector2(0f, 0.25f), new Vector2(1.2f, 0.5f), DongHoPalette.DenThan, 5, 0, false);
            CreateSolidBox("Outline", visualRoot.transform, sprite, new Vector2(0f, 1.6f), new Vector2(1.0f, 2.75f), DongHoPalette.DenThan, 6, 0, false);
            GameObject bodyGo = CreateSolidBox("StrawBody", visualRoot.transform, sprite, new Vector2(0f, 1.6f), new Vector2(0.875f, 2.625f), DongHoPalette.VangHoaHoe, 7, 0, false);
            CreateSolidBox("TargetBand", visualRoot.transform, sprite, new Vector2(0f, 1.75f), new Vector2(0.875f, 0.35f), DongHoPalette.DoSon, 8, 0, false);

            var health = dummy.AddComponent<HealthComponent>();
            health.Configure(50, new[] { bodyGo.GetComponent<SpriteRenderer>() }, usePostHitInvuln: false);

            var hurtboxGo = new GameObject("Hurtbox");
            hurtboxGo.layer = HurtboxLayer;
            hurtboxGo.transform.SetParent(dummy.transform, false);
            var hurtboxCol = hurtboxGo.AddComponent<BoxCollider2D>();
            hurtboxCol.isTrigger = true;
            hurtboxCol.size = new Vector2(1.0f, 2.8f);
            hurtboxCol.offset = new Vector2(0f, 1.4f);
            hurtboxGo.AddComponent<Hurtbox2D>().Configure(health, isPlayer: false);
            hurtboxGo.AddComponent<DebugBoxOverlay>().Configure(sprite, new Color(DongHoPalette.XanhLa.r, DongHoPalette.XanhLa.g, DongHoPalette.XanhLa.b, 0.40f), 45, true);

            dummy.AddComponent<TrainingDummy>().SetVisualRoot(visualRoot.transform, hurtboxCol);
            return dummy;
        }

        private static EnemyBrain BuildLinhBongEnemy(
            string name,
            Transform parent,
            Sprite sprite,
            MovementConfig moveConfig,
            EnemyDef enemyDef,
            Transform playerTarget,
            Vector2 pos)
        {
            var go = new GameObject(name);
            go.layer = FighterLayer;
            if (parent != null) go.transform.SetParent(parent, false);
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

            CreateSolidBox("Outline", visualRoot.transform, sprite, new Vector2(0f, 1.5f), new Vector2(1.125f, 3.125f), DongHoPalette.DenThan, 7, 0, false);
            GameObject bodyGo = CreateSolidBox("Body_XanhCham", visualRoot.transform, sprite, new Vector2(0f, 1.5f), new Vector2(1.0f, 3.0f), enemyDef.bodyColor, 8, 0, false);
            CreateSolidBox("VariantSash", visualRoot.transform, sprite, new Vector2(0f, 1.3f), new Vector2(1.0f, 0.35f), enemyDef.accentColor, 9, 0, false);
            CreateSolidBox("FacingEye", visualRoot.transform, sprite, new Vector2(0.3125f, 2.5f), new Vector2(0.35f, 0.25f), DongHoPalette.TrangDiep, 9, 0, false);

            var telegraph = CreateSolidBox("Telegraph", visualRoot.transform, sprite, new Vector2(0f, 3.35f), new Vector2(0.50f, 0.50f), DongHoPalette.VangHoaHoe, 14, 0, false).GetComponent<SpriteRenderer>();
            telegraph.enabled = false;

            var guardShield = CreateSolidBox("GuardShield", visualRoot.transform, sprite, new Vector2(0.625f, 1.5f), new Vector2(0.22f, 2.4f), DongHoPalette.VangHoaHoe, 13, 0, false).GetComponent<SpriteRenderer>();
            guardShield.enabled = false;

            // Overhead drum cue icon for linh_bong_vat (and any enemy participating in drum warnings)
            var cueIconGo = new GameObject("DrumCueIcon");
            cueIconGo.transform.SetParent(go.transform, false);
            cueIconGo.AddComponent<DrumCueOverheadIcon>().Configure(sprite, new Vector3(0f, 3.9f, 0f));

            var health = go.AddComponent<HealthComponent>();
            health.Configure(enemyDef.maxHealth, new[] { bodyGo.GetComponent<SpriteRenderer>() }, usePostHitInvuln: false);

            var hurtboxGo = new GameObject("Hurtbox");
            hurtboxGo.layer = HurtboxLayer;
            hurtboxGo.transform.SetParent(go.transform, false);
            var hurtboxCol = hurtboxGo.AddComponent<BoxCollider2D>();
            hurtboxCol.isTrigger = true;
            hurtboxCol.size = new Vector2(1.0f, 3.0f);
            hurtboxCol.offset = new Vector2(0f, 1.5f);
            hurtboxGo.AddComponent<Hurtbox2D>().Configure(health, isPlayer: false);
            hurtboxGo.AddComponent<DebugBoxOverlay>().Configure(sprite, new Color(DongHoPalette.XanhLa.r, DongHoPalette.XanhLa.g, DongHoPalette.XanhLa.b, 0.40f), 45, true);

            var hitboxGo = new GameObject("Hitbox");
            hitboxGo.layer = HitboxLayer;
            hitboxGo.transform.SetParent(go.transform, false);
            var hitboxCol = hitboxGo.AddComponent<BoxCollider2D>();
            hitboxCol.isTrigger = true;
            hitboxCol.enabled = false;
            var slashVis = CreateSolidBox("SlashFlash", hitboxGo.transform, sprite, Vector2.zero, Vector2.one, DongHoPalette.DoSon, 14, 0, false).GetComponent<SpriteRenderer>();
            slashVis.enabled = false;
            var hitbox = hitboxGo.AddComponent<Hitbox2D>();
            hitbox.SetAttackFlashVisual(slashVis);
            hitboxGo.AddComponent<DebugBoxOverlay>().Configure(sprite, new Color(DongHoPalette.DoSon.r, DongHoPalette.DoSon.g, DongHoPalette.DoSon.b, 0.55f), 50, true);

            MudProjectile2D mudProj = null;
            if (enemyDef.archetype == EnemyArchetype.NemBun)
            {
                var projGo = new GameObject($"{name}_MudBall");
                projGo.layer = HitboxLayer;
                if (parent != null) projGo.transform.SetParent(parent, false);
                mudProj = projGo.AddComponent<MudProjectile2D>();
                mudProj.InitializeVisual(sprite);
            }

            var motor = go.AddComponent<FighterMotor>();
            motor.SetConfig(moveConfig);
            motor.SetReferences(visualRoot.transform, hurtboxCol);
            motor.SetWorldBounds(-9.5f, 109.5f);

            var brain = go.AddComponent<EnemyBrain>();
            brain.Configure(enemyDef, hitbox, mudProj, visualRoot.transform, telegraph, guardShield, playerTarget);
            return brain;
        }

        private static void BuildM1ArenaSection(
            Sprite sprite,
            MovementConfig moveConfig,
            EnemyDef[] fiveVariants,
            StageCameraController camController,
            Transform playerTarget)
        {
            var arenaGo = new GameObject("ArenaSection_01");
            arenaGo.transform.position = new Vector3(46f, 3f, 0f);

            var trigger = arenaGo.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(20f, 10f);

            var leftWall = CreateInvisibleWall("ArenaWall_Left", arenaGo.transform, new Vector2(-12f, 2f), new Vector2(1f, 16f));
            var rightWall = CreateInvisibleWall("ArenaWall_Right", arenaGo.transform, new Vector2(12f, 2f), new Vector2(1f, 16f));

            CreateSolidBox("ArenaMarker_Left", arenaGo.transform, sprite, new Vector2(-11.5f, -1.5f), new Vector2(0.25f, 3f), DongHoPalette.VangHoaHoe, -1, 0, false);
            CreateSolidBox("ArenaMarker_Right", arenaGo.transform, sprite, new Vector2(11.5f, -1.5f), new Vector2(0.25f, 3f), DongHoPalette.VangHoaHoe, -1, 0, false);

            var spawns = new[]
            {
                new Vector2(39.5f, 0f),
                new Vector2(44.0f, 0f),
                new Vector2(48.5f, 0f),
                new Vector2(53.5f, 0f),
                new Vector2(56.0f, 0f)
            };

            var enemies = new EnemyBrain[fiveVariants.Length];
            for (int i = 0; i < fiveVariants.Length; i++)
            {
                EnemyDef def = fiveVariants[i];
                enemies[i] = BuildLinhBongEnemy($"Arena_{def.enemyId}", arenaGo.transform, sprite, moveConfig, def, playerTarget, spawns[i]);
            }

            var section = arenaGo.AddComponent<CombatArenaSection>();
            section.Configure(
                camController,
                46f,
                leftWall,
                rightWall,
                new Vector2(36.5f, 0f),
                enemies,
                spawns,
                playerTarget.GetComponent<PlayerController>(),
                36f);

            // GDD v2 §9: autosave at the end of the area.
            arenaGo.AddComponent<SaveOnAreaCleared>().Configure(section, "man1_ha_de", "man1_khu1_cuoi");
        }

        private static void BuildBreakables(Sprite sprite)
        {
            var config = AssetDatabase.LoadAssetAtPath<PickupConfig>(PickupsDir + "/PickupConfig.asset");
            var root = new GameObject("M3_Breakables").transform;
            BuildBreakable(root, sprite, config, "chum_sanh", 16f, DongHoPalette.NauBun);
            BuildBreakable(root, sprite, config, "bu_nhin_rom", 36f, DongHoPalette.VangHoaHoe);
            // x 61, not 58: the locked arena's right wall stands at x 57.5..58.5.
            BuildBreakable(root, sprite, config, "sap_cho", 61f, DongHoPalette.NauDat);
        }

        private static void BuildBreakable(Transform parent, Sprite sprite, PickupConfig config, string id, float x, Color color)
        {
            var def = AssetDatabase.LoadAssetAtPath<BreakableDef>($"{PickupsDir}/Breakable_{id}.asset");
            var go = new GameObject("Breakable_" + id);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, 0f, 0f);

            Vector2 size = def.hurtboxSize;
            CreateSolidBox("Outline", go.transform, sprite, def.hurtboxOffset, size + new Vector2(0.125f, 0.125f), DongHoPalette.DenThan, 4, 0, false);
            CreateSolidBox("Body", go.transform, sprite, def.hurtboxOffset, size, color, 5, 0, false);

            go.AddComponent<Breakable2D>().Configure(def, config);
        }

        private static void BuildSaveStation(Sprite sprite, Vector2 pos, string stageId, string checkpointId)
        {
            var go = new GameObject("SaveStation_" + checkpointId);
            go.transform.position = pos;

            var trigger = go.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(1.5f, 3f);
            trigger.offset = new Vector2(0f, 1.5f);

            CreateSolidBox("Post", go.transform, sprite, new Vector2(0f, 1.5f), new Vector2(0.2f, 3f), DongHoPalette.NauDat, -1, 0, false);
            CreateSolidBox("Roof", go.transform, sprite, new Vector2(0f, 3.2f), new Vector2(1.8f, 0.4f), DongHoPalette.XanhLa, -1, 0, false);

            go.AddComponent<SaveStation2D>().Configure(stageId, checkpointId);
        }

        private static GameObject CreateInvisibleWall(string name, Transform parent, Vector2 localPos, Vector2 size)
        {
            var go = new GameObject(name);
            go.layer = GroundLayer;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(localPos.x, localPos.y, 0f);
            var col = go.AddComponent<BoxCollider2D>();
            col.size = size;
            go.SetActive(false);
            return go;
        }

        private static GameObject CreateSolidBox(
            string name,
            Transform parent,
            Sprite sprite,
            Vector2 localPos,
            Vector2 size,
            Color color,
            int sortingOrder,
            int layer,
            bool addCollider)
        {
            var go = new GameObject(name);
            go.layer = layer;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(localPos.x, localPos.y, 0f);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = sortingOrder;

            if (addCollider)
            {
                var col = go.AddComponent<BoxCollider2D>();
                col.size = Vector2.one;
            }

            return go;
        }

        private static Sprite EnsureWhitePixelSprite()
        {
            if (!File.Exists(WhiteSpritePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(WhiteSpritePath) ?? "Assets/_Project/Art/Sprites");
                var tex = new Texture2D(16, 16, TextureFormat.RGBA32, mipChain: false);
                var pixels = new Color[16 * 16];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
                tex.SetPixels(pixels);
                tex.Apply();

                File.WriteAllBytes(WhiteSpritePath, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(WhiteSpritePath, ImportAssetOptions.ForceUpdate);
            }

            var importer = AssetImporter.GetAtPath(WhiteSpritePath) as TextureImporter;
            if (importer != null)
            {
                bool dirty = false;
                if (importer.textureType != TextureImporterType.Sprite) { importer.textureType = TextureImporterType.Sprite; dirty = true; }
                if (!Mathf.Approximately(importer.spritePixelsPerUnit, 16f)) { importer.spritePixelsPerUnit = 16f; dirty = true; }
                if (importer.filterMode != FilterMode.Point) { importer.filterMode = FilterMode.Point; dirty = true; }
                if (importer.textureCompression != TextureImporterCompression.Uncompressed) { importer.textureCompression = TextureImporterCompression.Uncompressed; dirty = true; }
                if (importer.mipmapEnabled) { importer.mipmapEnabled = false; dirty = true; }
                if (dirty) importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSpritePath);
        }

        private static MovementConfig EnsureTruongMovementConfig()
        {
            var existing = AssetDatabase.LoadAssetAtPath<MovementConfig>(MovementConfigPath);
            if (existing != null) return existing;

            var asset = ScriptableObject.CreateInstance<MovementConfig>();
            asset.moveSpeed = 4.0f;
            asset.jumpHeight = 2.5f;
            asset.timeToJumpApex = 0.35f;
            asset.standingWidth = 1.0f;
            asset.standingHeight = 3.0f;
            asset.crouchHeightRatio = 0.6f;
            asset.mudSpeedMultiplier = 0.6f;
            asset.groundMask = 1 << GroundLayer;

            AssetDatabase.CreateAsset(asset, MovementConfigPath);
            return asset;
        }

        private static GuardConfig EnsureTruongGuardConfig()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GuardConfig>(GuardConfigPath);
            if (existing != null) return existing;

            var asset = ScriptableObject.CreateInstance<GuardConfig>();
            AssetDatabase.CreateAsset(asset, GuardConfigPath);
            return asset;
        }

        private static InnerEnergyConfig EnsureInnerEnergyConfig()
        {
            var existing = AssetDatabase.LoadAssetAtPath<InnerEnergyConfig>(InnerEnergyConfigPath);
            if (existing != null) return existing;

            var asset = ScriptableObject.CreateInstance<InnerEnergyConfig>();
            AssetDatabase.CreateAsset(asset, InnerEnergyConfigPath);
            return asset;
        }

        private static GrappleConfig EnsureGrappleConfig()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GrappleConfig>(GrappleConfigPath);
            if (existing != null) return existing;

            var asset = ScriptableObject.CreateInstance<GrappleConfig>();
            AssetDatabase.CreateAsset(asset, GrappleConfigPath);
            return asset;
        }

        private static DrumCueConfig EnsureDrumCueConfig()
        {
            var existing = AssetDatabase.LoadAssetAtPath<DrumCueConfig>(DrumCueConfigPath);
            if (existing != null) return existing;

            var asset = ScriptableObject.CreateInstance<DrumCueConfig>();
            AssetDatabase.CreateAsset(asset, DrumCueConfigPath);
            return asset;
        }

        private static TamConfig EnsureTamConfig()
        {
            var existing = AssetDatabase.LoadAssetAtPath<TamConfig>(TamConfigPath);
            if (existing != null) return existing;

            var asset = ScriptableObject.CreateInstance<TamConfig>();
            AssetDatabase.CreateAsset(asset, TamConfigPath);
            return asset;
        }

        private static DifficultyConfig EnsureDifficultyConfig()
        {
            var existing = AssetDatabase.LoadAssetAtPath<DifficultyConfig>(DifficultyConfigPath);
            if (existing != null)
            {
                existing.easy.guardDrainMultiplier = 0.7f;
                existing.normal.guardDrainMultiplier = 1.0f;
                existing.hard.guardDrainMultiplier = 1.3f;
                existing.easy.shopPriceMultiplier = 0.7f;
                existing.normal.shopPriceMultiplier = 1.0f;
                existing.hard.shopPriceMultiplier = 1.3f;
                EditorUtility.SetDirty(existing);
                return existing;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(DifficultyConfigPath) ?? "Assets/_Project/Data/Difficulty");
            var asset = ScriptableObject.CreateInstance<DifficultyConfig>();
            AssetDatabase.CreateAsset(asset, DifficultyConfigPath);
            return asset;
        }

        internal static AttackDef EnsureAttack(
            string assetFileName,
            string attackId,
            string displayName,
            AttackHeight height,
            int damage,
            int startup,
            int active,
            int recovery,
            float knockback,
            float hitstun,
            bool isHeavy,
            bool breaksGuard,
            bool knocksDown,
            int hitstopFrames,
            float screenShake,
            Vector2 hitboxSize,
            Vector2 hitboxOffset,
            AttackDeliveryKind deliveryKind = AttackDeliveryKind.DirectMelee,
            string directory = AttacksDir,
            bool overwrite = true)
        {
            Directory.CreateDirectory(directory);
            string path = $"{directory}/{assetFileName}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<AttackDef>(path);
            bool isNew = asset == null;
            if (isNew) asset = ScriptableObject.CreateInstance<AttackDef>();
            else if (!overwrite) return asset; // keep values tuned in the Inspector (M2 data)

            asset.attackId = attackId;
            asset.displayName = displayName;
            asset.height = height;
            asset.deliveryKind = deliveryKind;
            asset.damage = damage;
            asset.startupFrames = startup;
            asset.activeFrames = active;
            asset.recoveryFrames = recovery;
            asset.knockbackSpeed = knockback;
            asset.hitstunSeconds = hitstun;
            asset.isHeavy = isHeavy;
            asset.breaksGuard = breaksGuard;
            asset.knocksDown = knocksDown;
            asset.hitstopFrames = hitstopFrames;
            asset.screenShakeIntensity = screenShake;
            asset.hitboxSize = hitboxSize;
            asset.hitboxOffset = hitboxOffset;

            if (isNew) AssetDatabase.CreateAsset(asset, path);
            else EditorUtility.SetDirty(asset);

            return asset;
        }

        private static EnemyDef EnsureEnemyDef(
            string assetFileName,
            string enemyId,
            string displayName,
            EnemyArchetype archetype,
            string dropWeaponId,
            int maxHp,
            float moveFactor,
            float preferredRange,
            float attackRange,
            float retreatRange,
            float cooldown,
            AttackDef primary,
            AttackDef secondary,
            float lungeSpeed,
            bool canGuard,
            Color bodyColor,
            Color accentColor)
        {
            Directory.CreateDirectory(EnemiesDir);
            string path = $"{EnemiesDir}/{assetFileName}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<EnemyDef>(path);
            bool isNew = asset == null;
            if (isNew) asset = ScriptableObject.CreateInstance<EnemyDef>();

            asset.enemyId = enemyId;
            asset.displayName = displayName;
            asset.archetype = archetype;
            asset.dropWeaponId = dropWeaponId;
            asset.maxHealth = maxHp;
            asset.moveSpeedFactor = moveFactor;
            asset.preferredRange = preferredRange;
            asset.attackRange = attackRange;
            asset.retreatRange = retreatRange;
            asset.attackCooldownSeconds = cooldown;
            asset.primaryAttack = primary;
            asset.secondaryAttack = secondary;
            asset.lungeSpeed = lungeSpeed;
            asset.canGuard = canGuard;
            asset.bodyColor = bodyColor;
            asset.accentColor = accentColor;

            if (isNew) AssetDatabase.CreateAsset(asset, path);
            else EditorUtility.SetDirty(asset);

            return asset;
        }

        private static void DestroyRootIfExists(string name)
        {
            // Exact root names only (never touches Art_Man1*). Includes roots the art dresser deactivated,
            // which GameObject.Find would miss and leave duplicated.
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.name == name) Object.DestroyImmediate(root);
            }
        }
    }
}
