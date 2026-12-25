using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace HacHo.Editor
{
    /// <summary>
    /// Builds Scenes/M2_ThuNghiem.unity: one grey-box strip with the M2 mini games, the sub-boss and the boss.
    /// M3-01 moves them to their real places in Man1_HaDe.
    /// </summary>
    public static partial class M0SceneBuilder
    {
        private const string M2TestScenePath = "Assets/_Project/Scenes/M2_ThuNghiem.unity";
        private const float M2TestMinX = -10f;
        private const float M2TestMaxX = 165f;
        private const float MudBallX = 28f;
        private const float PotStrikeX = 60f;
        private const float CaptainX = 95f;
        private const float BossX = 140f;

        [MenuItem("HacHo/M2/Dựng scene thử M2 (2 mini game, Đội trưởng, Gã Đầu Lĩnh)", priority = 1)]
        public static void BuildM2TestScene()
        {
            BuildFullM0Scene(); // creates and refreshes every shared data asset

            Sprite sprite = EnsureWhitePixelSprite();
            var moveConfig = AssetDatabase.LoadAssetAtPath<MovementConfig>(MovementConfigPath);
            M2DataBuilder.Content m2 = M2DataBuilder.EnsureAll();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Camera cam = EnsureCameraAndLight();

            var services = new GameObject("M1_Services");
            services.AddComponent<DrumCueService>().Configure(AssetDatabase.LoadAssetAtPath<DrumCueConfig>(DrumCueConfigPath));
            services.AddComponent<EnemyDirector>();
            services.AddComponent<TamService>().Configure(AssetDatabase.LoadAssetAtPath<TamConfig>(TamConfigPath));

            // No SaveService in the scene: this test strip must not overwrite a play-through save.
            var env = new GameObject("Environment").transform;
            float width = M2TestMaxX - M2TestMinX;
            float middle = (M2TestMaxX + M2TestMinX) * 0.5f;
            CreateSolidBox("Ground", env, sprite, new Vector2(middle, -1.5f), new Vector2(width, 3f), DongHoPalette.NauBun, 0, GroundLayer, true);
            CreateSolidBox("Ground_TopEdge", env, sprite, new Vector2(middle, -0.0625f), new Vector2(width, 0.125f), DongHoPalette.DenThan, 1, 0, false);

            GameObject truong = BuildTruong(
                sprite,
                moveConfig,
                AssetDatabase.LoadAssetAtPath<GuardConfig>(GuardConfigPath),
                AssetDatabase.LoadAssetAtPath<InnerEnergyConfig>(InnerEnergyConfigPath),
                AssetDatabase.LoadAssetAtPath<GrappleConfig>(GrappleConfigPath),
                AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath),
                LoadAttack("nhe_1"), LoadAttack("nhe_2"), LoadAttack("nhe_3"),
                LoadAttack("tu_luc"), LoadAttack("quet_chan"), LoadAttack("da_bay"));
            truong.GetComponent<FighterMotor>().SetWorldBounds(M2TestMinX + 0.5f, M2TestMaxX - 0.5f);
            M2DataBuilder.AddToTruong(truong, sprite, m2);
            truong.AddComponent<CoinWallet>();
            var player = truong.GetComponent<PlayerController>();

            var camController = cam.gameObject.AddComponent<StageCameraController>();
            camController.Configure(truong.transform, 4.25f, M2TestMinX + 12f, M2TestMaxX - 12f);
            cam.transform.position = new Vector3(2f, 4.25f, -10f);

            var minionDef = AssetDatabase.LoadAssetAtPath<EnemyDef>(EnemiesDir + "/Enemy_linh_bong_tay_khong.asset");
            Transform content = new GameObject("M2_Content").transform;
            M2MiniGameBuilder.BuildInto(content, MudBallX, 0f, PotStrikeX - MudBallX);
            M2CaptainBuilder.BuildInto(content, CaptainX, sprite, moveConfig, camController, player, m2.gayTre);
            M2BossBuilder.BuildInto(content, BossX, sprite, moveConfig, minionDef, camController, player, m2.con);

            var hud = new GameObject("M0_HudAndDebug").AddComponent<M0HudAndDebugUI>();
            hud.Configure(
                truong.GetComponent<HealthComponent>(),
                truong.GetComponent<GuardSystem>(),
                AssetDatabase.LoadAssetAtPath<DifficultyConfig>(DifficultyConfigPath),
                truong.GetComponent<InnerEnergy>(),
                truong.GetComponent<GrappleSystem>());

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, M2TestScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[HacHo] Đã dựng scene thử M2: " + M2TestScenePath);
        }

        private static AttackDef LoadAttack(string id)
        {
            return AssetDatabase.LoadAssetAtPath<AttackDef>($"{AttacksDir}/Attack_{id}.asset");
        }
    }
}
