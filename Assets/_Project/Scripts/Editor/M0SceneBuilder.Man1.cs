using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HacHo.Editor
{
    /// <summary>
    /// M3-01: the whole of stage 1 in Man1_HaDe.unity, on the HD paintings of ArtMan1Builder (418 units, five areas).
    /// Order follows GDD v2 §14.4. The scene is generated: change this file, not the scene.
    /// </summary>
    public static partial class M0SceneBuilder
    {
        private const string Man1ScenePath = "Assets/_Project/Scenes/Man1_HaDe.unity";
        private const string Man1 = "man1_ha_de";

        [MenuItem("HacHo/M3/Dựng màn 1 (Man1_HaDe)", priority = 1)]
        public static void BuildMan1Scene()
        {
            const float start = 4f;
            float length = ArtMan1Builder.LevelLength;
            StageCore core = BuildStageCore(0f, length, start);
            core.truong.GetComponent<SpecialMoveRunner>().Configure(
                new[] { core.m2.hoXuatSon, core.m2.hoKhieu }, new string[0]); // stage 1 has no page
            BuildMan1Art(core);

            // Built before the content: the arenas register their checkpoints on it.
            float bossX = ArtMan1Builder.AreaStartX(4) + 42f;
            Transform content = new GameObject("Man1_Content").transform;
            BossArenaSection boss = M2BossBuilder.BuildInto(content, bossX, core.sprite, core.moveConfig,
                LoadEnemy("linh_bong_tay_khong"), core.cam, core.player, core.m2.con);
            BuildStageSystems(core, Man1, "man1_mo_dau", "man1_ket", boss,
                new[] { "truong", "lam", "ong_hac_ho", "linh_bong", "ga_dau_linh" });

            VillageProgress progress = M3VillageBuilder.EnsureProgress(content, core.player);

            // 1. Sới vật: learn to move and wrestle.
            BuildCheckpoint(core, start, Man1, "man1_khu1_dau");
            M3VillageBuilder.BuildTutorialInto(content, 16f, core.sprite, core.actions, core.grapple, core.player, progress);
            M3VillageBuilder.BuildContestInto(content, 40f, core.sprite, core.actions, core.grapple, core.player, progress);
            ChuKep kep = M3CompanionBuilder.BuildChuKepInto(content, 60f);

            // 2. Ruộng bùn: the two mini games.
            float mud = ArtMan1Builder.AreaStartX(1);
            BuildCheckpoint(core, mud + 2f, Man1, "man1_khu2_dau");
            M2MiniGameBuilder.BuildInto(content, mud + 20f, 0f, 30f);

            // 3. Đường làng: three locked screens.
            float road = ArtMan1Builder.AreaStartX(2);
            EnemyDef hands = LoadEnemy("linh_bong_tay_khong"), knife = LoadEnemy("linh_bong_dao"), staff = LoadEnemy("linh_bong_gay"),
                thrower = LoadEnemy("linh_bong_nem_bun"), wrestler = LoadEnemy("linh_bong_vat");
            // TODO(thiết kế): the mix of enemies per screen is not in the design; it adds one new kind at a time.
            BuildCheckpoint(core, road - 3f, Man1, "man1_khu3_dau");
            BuildArena(core, content, road + 12f, "Đường làng (1)", Man1, "man1_khu3_doan1", hands, hands, staff);
            BuildArena(core, content, road + 37f, "Đường làng (2)", Man1, "man1_khu3_doan2", hands, knife, thrower);
            BuildArena(core, content, road + 62f, "Đường làng (3)", Man1, "man1_khu3_doan3", hands, staff, knife, wrestler);

            // 4. Đường đê: rescue, side ring, sub-boss.
            float dyke = ArtMan1Builder.AreaStartX(3);
            BuildCheckpoint(core, dyke + 1f, Man1, "man1_khu4_dau");
            VillagerRescueQuest rescue = M3VillageBuilder.BuildRescueInto(content, dyke + 15f, core.sprite, core.moveConfig,
                hands, knife, core.cam, core.player, progress);
            SaveWhenCleared(rescue.GetComponentInChildren<CombatArenaSection>(), Man1, "man1_khu4_cuu_dan", dyke + 25f);
            M3VillageBuilder.BuildSideRingInto(content, dyke + 34f, core.sprite, core.actions, core.grapple, core.player, progress);
            CombatArenaSection captain = M2CaptainBuilder.BuildInto(content, dyke + 54f, core.sprite, core.moveConfig, core.cam, core.player, core.m2.gayTre);
            SaveWhenCleared(captain, Man1, "man1_khu4_cuoi", dyke + 64f);

            // 5. Đầu đê: the boss stands at bossX.
            BuildCheckpoint(core, ArtMan1Builder.AreaStartX(4) + 16f, Man1, "man1_khu5_dau");

            // Chú Kép's three drumsticks, on platforms along the way (GDD v2 §14.2).
            Transform extras = new GameObject("Man1_Extras").transform;
            float[] sticks = { mud + 68f, road + 78f, dyke + 78f };
            for (int i = 0; i < sticks.Length; i++)
            {
                CreatePlatform("Platform_DuiTrong_" + (i + 1), extras, core.sprite, new Vector2(sticks[i], 1.6f), new Vector2(4.5f, 0.5f));
                M3CompanionBuilder.BuildDrumstickInto(extras, sticks[i], i + 1, kep, 1.85f);
            }

            BuildBreakableRow(core, extras, new[] { "chum_sanh", "sap_cho", "bu_nhin_rom" }, new[]
            {
                28f, 54f, 72f, 82f,
                mud + 33f, mud + 36f, mud + 64f, mud + 72f,
                road + 76f, road + 82f,
                dyke + 28f, dyke + 40f, dyke + 70f, dyke + 74f, dyke + 82f,
                dyke + 92f
            });

            AddPresentation(core, boss);
            EditorSceneManager.MarkSceneDirty(core.scene);
            EditorSceneManager.SaveScene(core.scene, Man1ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[HacHo] Đã dựng màn 1: " + Man1ScenePath);
        }

        private static void BuildMan1Art(StageCore core)
        {
            var art = new GameObject("Man1_Art").transform;
            var wind = new GameObject("WindController");
            wind.transform.SetParent(art, false);
            wind.AddComponent<WindController>();

            bool complete = PlaceArt(art, "man1_phong_xa", 0f);
            for (int i = 0; i < ArtMan1Builder.AreaIds.Length; i++)
            {
                complete &= PlaceArt(art, "man1_" + ArtMan1Builder.AreaIds[i], ArtMan1Builder.AreaStartX(i));
                if (i < ArtMan1Builder.AreaIds.Length - 1)
                {
                    complete &= PlaceArt(art, "man1_" + ArtMan1Builder.JointId(i), ArtMan1Builder.JointStartX(i));
                }
            }

            if (complete) return;
            Debug.LogWarning("[HacHo] Thiếu prefab hình màn 1 (menu HacHo/Art/Dựng màn 1), dùng nền xám.");
            BuildFlatGround(art, core.sprite, 0f, ArtMan1Builder.LevelLength);
        }

        private static bool PlaceArt(Transform parent, string name, float x)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ArtMan1Builder.PrefabPath(name));
            if (prefab == null) return false;
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.transform.localPosition = new Vector3(x, 0f, 0f);
            return true;
        }
    }
}
