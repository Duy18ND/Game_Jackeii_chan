using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HacHo.Editor
{
    /// <summary>
    /// M6: stage 3 (Cồn Muối) in Man3_ConMuoi.unity, grey-box. Areas follow Design/docs/04 section 5 and GDD v2 §14.2:
    /// salt fields, mangrove, fishing huts, open flat, salt store. Generated: change this file, not the scene.
    /// </summary>
    public static partial class M0SceneBuilder
    {
        private const string Man3ScenePath = "Assets/_Project/Scenes/Man3_ConMuoi.unity";
        private const string Man3 = "man3_con_muoi";

        [MenuItem("HacHo/M6/Dựng màn 3 (Man3_ConMuoi)", priority = 1)]
        public static void BuildMan3Scene()
        {
            const float start = 4f, length = 276f, duelX = 256f;
            StageCore core = BuildStageCore(0f, length, start);
            BuildFlatGround(new GameObject("Environment").transform, core.sprite, 0f, length);
            Transform content = new GameObject("Man3_Content").transform;

            LamDuelArena duel = M6LamBuilder.BuildDuelInto(content, duelX, core.sprite, core.cam, core.player);
            BuildStageSystems(core, Man3, "man3_mo_dau", "man3_ket", duel, new[] { "dan_chai_ca_kheo", "lao_ca_kheo", "lam" });
            VillageProgress progress = M3VillageBuilder.EnsureProgress(content, core.player); // applies the saved max health

            EnemyDef hands = LoadEnemy("linh_bong_tay_khong"), knife = LoadEnemy("linh_bong_dao"), staff = LoadEnemy("linh_bong_gay"),
                thrower = LoadEnemy("linh_bong_nem_bun"), wrestler = LoadEnemy("linh_bong_vat");
            // TODO(thiết kế): enemy mixes and distances are not in the design.

            // 3a. Salt fields: the first wave holds the salt workers.
            BuildCheckpoint(core, start, Man3, "man3_khu1_dau");
            CombatArenaSection workersArena = BuildArena(core, content, 24f, "Cứu diêm dân", Man3, "man3_khu1_doan1", hands, staff, knife);
            SaltWorkerRescue rescue = M6StageBuilder.BuildSaltWorkersInto(content, 30f, core.sprite, workersArena, core.player);

            // 3c. Fishing huts.
            CombatArenaSection huts = BuildArena(core, content, 102f, "Lều chài", Man3, "man3_khu3_doan1", staff, knife, thrower, wrestler);
            M6StageBuilder.BuildPageKeeperInto(content, 118f, core.sprite, rescue, core.player);
            M5QuestBuilder.BuildStiltWalkInto(content, 134f);
            M3VillageBuilder.BuildStageRingInto(content, 150f, core.sprite, core.actions, core.grapple, core.player, progress,
                "SoiVatLeuChai", "man3_soi_vat_leu_chai", "Sới vật ở lều chài");

            // 3d. Open flat: sub-boss, then Lão Cà Kheo.
            BuildCheckpoint(core, 159f, Man3, "man3_khu4_dau");
            CombatArenaSection strongman = M5QuestBuilder.BuildVatLucSiInto(content, 174f, core.cam, core.player);
            SaveWhenCleared(strongman, Man3, "man3_khu4_doan1", 184f);
            LaoCaKheoArenaSection boss = M6StageBuilder.BuildBossArenaInto(content, 201f, core.sprite, core.moveConfig, core.cam, core.player, core.m2.gayTre);
            SaveWhenCleared(boss, Man3, "man3_khu4_cuoi", 214f);

            // The tide stands still during every locked fight.
            TideDirector tide = M6StageBuilder.BuildTideDirectorInto(content, new MonoBehaviour[] { workersArena, huts, strongman, boss, duel });

            // 3b. Mangrove.
            BuildCheckpoint(core, 38f, Man3, "man3_khu2_dau");
            M6StageBuilder.BuildMangroveInto(content, 41f, core.sprite, tide, core.player);
            BuildCheckpoint(core, 85f, Man3, "man3_khu3_dau");

            // 3e. Salt store: page 5 above the water, then Lam waits outside.
            BuildCheckpoint(core, 218f, Man3, "man3_khu5_dau");
            M6StageBuilder.BuildSaltStoreInto(content, 221f, core.sprite, tide, core.player);
            BuildCheckpoint(core, 241f, Man3, "man3_khu5_cuoi");

            BuildBreakableRow(core, content, new[] { "chum_sanh", "bu_nhin_rom", "sap_cho" }, new[]
            {
                9f, 12f, 39.5f, 87f, 89f, 116f, 123f, 144f, 157f, 161f, 187f, 216f, 239f, 243f
            });

            AddPresentation(core, boss, duel);
            EditorSceneManager.MarkSceneDirty(core.scene);
            EditorSceneManager.SaveScene(core.scene, Man3ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[HacHo] Đã dựng màn 3: " + Man3ScenePath);
        }
    }
}
