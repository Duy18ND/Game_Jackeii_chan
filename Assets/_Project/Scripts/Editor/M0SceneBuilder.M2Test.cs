using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace HacHo.Editor
{
    /// <summary>
    /// Builds Scenes/M2_ThuNghiem.unity: one grey-box strip with the M2 mini games, the sub-boss and the boss.
    /// The same content has its real place in Man1_HaDe. No SaveService: this strip must not overwrite a save.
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

            StageCore core = BuildStageCore(M2TestMinX, M2TestMaxX, 0f);
            var env = new GameObject("Environment").transform;
            BuildFlatGround(env, core.sprite, M2TestMinX, M2TestMaxX);
            Sprite sprite = core.sprite;
            MovementConfig moveConfig = core.moveConfig;
            StageCameraController camController = core.cam;
            PlayerController player = core.player;
            M2DataBuilder.Content m2 = core.m2;

            var minionDef = AssetDatabase.LoadAssetAtPath<EnemyDef>(EnemiesDir + "/Enemy_linh_bong_tay_khong.asset");
            Transform content = new GameObject("M2_Content").transform;
            M2MiniGameBuilder.BuildInto(content, MudBallX, 0f, PotStrikeX - MudBallX);
            M2CaptainBuilder.BuildInto(content, CaptainX, sprite, moveConfig, camController, player, m2.gayTre);
            BossArenaSection boss = M2BossBuilder.BuildInto(content, BossX, sprite, moveConfig, minionDef, camController, player, m2.con);

            AddPresentation(core, boss);
            EditorSceneManager.MarkSceneDirty(core.scene);
            EditorSceneManager.SaveScene(core.scene, M2TestScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[HacHo] Đã dựng scene thử M2: " + M2TestScenePath);
        }

        private static AttackDef LoadAttack(string id)
        {
            return AssetDatabase.LoadAssetAtPath<AttackDef>($"{AttacksDir}/Attack_{id}.asset");
        }
    }
}
