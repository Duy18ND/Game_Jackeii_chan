using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HacHo.Editor
{
    /// <summary>
    /// M5: stage 2 (Bến Vạn) in Man2_BenVan.unity, grey-box. Areas follow Design/docs/04 section 3 and GDD v2 §14.2:
    /// market, medicine stall, bamboo bridge, boat row, mid-river boss. Generated: change this file, not the scene.
    /// </summary>
    public static partial class M0SceneBuilder
    {
        private const string Man2ScenePath = "Assets/_Project/Scenes/Man2_BenVan.unity";
        private const string Man2 = "man2_ben_van";

        [MenuItem("HacHo/M5/Dựng màn 2 (Man2_BenVan)", priority = 1)]
        public static void BuildMan2Scene()
        {
            const float start = 4f, bankEnd = 212f, afterBoss = 24f;
            const int boatCount = 4;
            const float boatWidth = 5f, gap = 1.5f;
            float rowEnd = bankEnd + BoatRules.RowLength(boatCount, boatWidth, gap);
            float bossX = rowEnd + 9f;
            float farBank = bossX + 11f;
            float length = farBank + afterBoss;

            StageCore core = BuildStageCore(0f, length, start);
            Transform env = new GameObject("Environment").transform;
            BuildFlatGround(env, core.sprite, 0f, bankEnd);
            BuildFlatGround(env, core.sprite, farBank, length);
            Transform content = new GameObject("Man2_Content").transform;

            BoatRow2D row = M5BossBuilder.BuildBoatRowInto(content, bankEnd, boatCount, core.sprite, boatWidth, gap);
            ThuyXaArenaSection boss = M5BossBuilder.BuildThuyXaArenaInto(content, bossX, core.sprite, core.moveConfig,
                core.cam, core.player, core.m2.xich);
            // He drops the chain and page 1 on the boat, so the stage ends on the far bank and not with the last blow.
            BuildStageSystems(core, Man2, "man2_mo_dau", "man2_ket", boss, new[] { "ba_lang", "thuy_xa" })
                .EndPastFight(farBank + 8f, "trang_1");
            VillageProgress progress = M3VillageBuilder.EnsureProgress(content, core.player); // applies the saved max health

            EnemyDef hands = LoadEnemy("linh_bong_tay_khong"), knife = LoadEnemy("linh_bong_dao"), staff = LoadEnemy("linh_bong_gay"),
                thrower = LoadEnemy("linh_bong_nem_bun"), wrestler = LoadEnemy("linh_bong_vat");
            // TODO(thiết kế): enemy mixes and distances are not in the design.

            // 2a. Market.
            BuildCheckpoint(core, start, Man2, "man2_khu1_dau");
            BuildArena(core, content, 26f, "Chợ phiên (1)", Man2, "man2_khu1_doan1", hands, knife, staff);
            BuildArena(core, content, 54f, "Chợ phiên (2)", Man2, "man2_khu1_doan2", knife, staff, hands, wrestler);

            // 2b. Medicine stall; page 2 lies under a stall roof.
            BuildCheckpoint(core, 74f, Man2, "man2_khu2_dau");
            M5QuestBuilder.BuildHerbQuestInto(content, 80f, 0f, new[] { -68f, -40f, 28f, 62f, 98f });
            M3RestBuilder.BuildShopInto(content, 87f, 0f, true);
            // Scenery only: a solid roof this low leaves no room for Truong (3 tall, cannot walk crouched) to reach the page.
            CreateSolidBox("SapHang", env, core.sprite, new Vector2(97f, 3.5f), new Vector2(5f, 0.5f), DongHoPalette.NauBun, -1, 0, false);
            M3CompanionBuilder.BuildPagePickupInto(content, 97f, 2);
            CombatArenaSection twinKnives = M5QuestBuilder.BuildDaoDoiInto(content, 122f, core.cam, core.player);
            SaveWhenCleared(twinKnives, Man2, "man2_khu2_cuoi", 132f);

            // 2c. Landing: wrestling ring, bridge fight, boat race.
            BuildCheckpoint(core, 138f, Man2, "man2_khu3_dau");
            M3VillageBuilder.BuildStageRingInto(content, 146f, core.sprite, core.actions, core.grapple, core.player, progress,
                "SoiVatOBen", "man2_soi_vat_ben", "Sới vật ở bến");
            BuildArena(core, content, 168f, "Cầu tre ra bến", Man2, "man2_khu3_doan1", thrower, hands, knife, thrower);
            M5QuestBuilder.BuildBoatRaceInto(content, 190f);

            // 2d. Boat row, one soldier on every second boat.
            BuildCheckpoint(core, bankEnd - 3f, Man2, "man2_khu4_dau");
            for (int i = 1; i < row.Boats.Length; i += 2)
            {
                EnemyBrain sailor = BuildLinhBongEnemy("Enemy_Boat_" + (i + 1), content, core.sprite, core.moveConfig, hands,
                    core.truong.transform, new Vector2(row.Boats[i].CenterX, 0f));
                row.Boats[i].Confine(sailor.GetComponent<FighterMotor>());
            }

            BuildBreakableRow(core, content, new[] { "sap_cho", "chum_sanh", "sap_cho" }, new[]
            {
                10f, 13f, 39f, 41f, 68f, 71f, 92f, 102f, 105f, 135f, 154f, 181f, 203f, 206f, farBank + 5f
            });

            AddPresentation(core, boss);
            EditorSceneManager.MarkSceneDirty(core.scene);
            EditorSceneManager.SaveScene(core.scene, Man2ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[HacHo] Đã dựng màn 2: " + Man2ScenePath);
        }
    }
}
