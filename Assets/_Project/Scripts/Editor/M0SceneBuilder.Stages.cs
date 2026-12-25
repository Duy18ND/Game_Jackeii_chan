using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace HacHo.Editor
{
    /// <summary>Shared parts of the real stage scenes.</summary>
    public static partial class M0SceneBuilder
    {
        private const string BreakableConfigPath = PickupsDir + "/PickupConfig.asset";

        [MenuItem("HacHo/Dựng lại TẤT CẢ scene", priority = 0)]
        public static void BuildAllScenes()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            M3StoryDataBuilder.EnsureAll();
            BuildM2TestScene(); // also the practice strip and every shared data asset
            BuildMan1Scene();
            BuildMan2Scene();
            BuildFlashbackStage();
            BuildMan3Scene();
            M3UiBuilder.BuildMainMenuScene();
            M3UiBuilder.AddScenesToBuildSettings();
            M3RestBuilder.BuildRestScene(); // last: it adds the stage scenes that exist to the build settings
            EditorSceneManager.OpenScene(Man1ScenePath, OpenSceneMode.Single);
        }

        /// <summary>New scene with camera, light, services, Truong and HUD. Ground and content are up to the caller.</summary>
        private static StageCore BuildStageCore(float minX, float maxX, float startX)
        {
            var core = new StageCore
            {
                sprite = EnsureWhitePixelSprite(),
                moveConfig = AssetDatabase.LoadAssetAtPath<MovementConfig>(MovementConfigPath),
                grapple = AssetDatabase.LoadAssetAtPath<GrappleConfig>(GrappleConfigPath),
                actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath),
                m2 = M2DataBuilder.EnsureAll(),
                scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single)
            };
            Camera cam = EnsureCameraAndLight();

            var services = new GameObject("M1_Services");
            services.AddComponent<DrumCueService>().Configure(AssetDatabase.LoadAssetAtPath<DrumCueConfig>(DrumCueConfigPath));
            services.AddComponent<EnemyDirector>();
            services.AddComponent<TamService>().Configure(AssetDatabase.LoadAssetAtPath<TamConfig>(TamConfigPath));

            core.truong = BuildTruong(
                core.sprite,
                core.moveConfig,
                AssetDatabase.LoadAssetAtPath<GuardConfig>(GuardConfigPath),
                AssetDatabase.LoadAssetAtPath<InnerEnergyConfig>(InnerEnergyConfigPath),
                core.grapple,
                core.actions,
                LoadAttack("nhe_1"), LoadAttack("nhe_2"), LoadAttack("nhe_3"),
                LoadAttack("tu_luc"), LoadAttack("quet_chan"), LoadAttack("da_bay"));
            core.truong.transform.position = new Vector3(startX, 0f, 0f);
            core.truong.GetComponent<FighterMotor>().SetWorldBounds(minX + 0.5f, maxX - 0.5f);
            M2DataBuilder.AddToTruong(core.truong, core.sprite, core.m2);
            M3RestBuilder.AddToTruong(core.truong);
            core.truong.AddComponent<CoinWallet>();
            core.truong.AddComponent<PotionHud>();
            core.player = core.truong.GetComponent<PlayerController>();
            core.player.SetRespawnCheckpoint(new Vector2(startX, 0f));

            float camMin = minX + 12f;
            core.cam = cam.gameObject.AddComponent<StageCameraController>();
            core.cam.Configure(core.truong.transform, 4.25f, camMin, maxX - 12f);
            cam.transform.position = new Vector3(Mathf.Max(startX, camMin), 4.25f, -10f);

            new GameObject("M0_HudAndDebug").AddComponent<M0HudAndDebugUI>().Configure(
                core.truong.GetComponent<HealthComponent>(),
                core.truong.GetComponent<GuardSystem>(),
                AssetDatabase.LoadAssetAtPath<DifficultyConfig>(DifficultyConfigPath),
                core.truong.GetComponent<InnerEnergy>(),
                core.truong.GetComponent<GrappleSystem>());
            return core;
        }

        private static void BuildFlatGround(Transform parent, Sprite sprite, float minX, float maxX)
        {
            float width = maxX - minX;
            float middle = (maxX + minX) * 0.5f;
            CreateSolidBox("Ground", parent, sprite, new Vector2(middle, -1.5f), new Vector2(width, 3f), DongHoPalette.NauBun, 0, GroundLayer, true);
            CreateSolidBox("Ground_TopEdge", parent, sprite, new Vector2(middle, -0.0625f), new Vector2(width, 0.125f), DongHoPalette.DenThan, 1, 0, false);
        }

        /// <summary>Saving, menus and story of a stage. Real stages start without any special move page.</summary>
        private static StageFlow BuildStageSystems(StageCore core, string stageId, string openingId, string closingId,
            MonoBehaviour lastFight, string[] charactersMet)
        {
            core.truong.GetComponent<SpecialMoveRunner>().Configure(M2DataBuilder.Moves(core.m2), new string[0]);
            core.truong.AddComponent<CoinSaveBinding>();
            new GameObject("SaveService").AddComponent<SaveService>();
            StageMenus menus = M3UiBuilder.BuildInto(null, 0f, stageId);

            var go = new GameObject("StageFlow");
            var story = go.AddComponent<StoryPanelPlayer>();
            story.Configure(core.actions, M3UiBuilder.MergeStrings());
            var flow = go.AddComponent<StageFlow>();
            flow.Configure(stageId, core.player, story, menus, LoadSequence(openingId), LoadSequence(closingId), lastFight, charactersMet);
            return flow;
        }

        /// <summary>Last step before saving: sound and effects on everything that can be hit, music for the fights.</summary>
        private static void AddPresentation(StageCore core, params MonoBehaviour[] bossArenas)
        {
            M4AudioBuilder.BuildInto(null);
            M4VfxBuilder.BuildInto(null);
            foreach (GameObject root in core.scene.GetRootGameObjects())
            {
                foreach (HealthComponent health in root.GetComponentsInChildren<HealthComponent>(true))
                {
                    M4AudioBuilder.AttachTo(health.gameObject);
                    if (health.GetComponent<FighterMotor>() != null) M4VfxBuilder.AttachTo(health.gameObject);
                }
            }

            foreach (MonoBehaviour arena in bossArenas)
            {
                foreach (HealthComponent health in arena.GetComponentsInChildren<HealthComponent>(true))
                {
                    if (health.GetComponent<EnemyBrain>() == null) M4AudioBuilder.AttachBossMusic(health.gameObject); // not the minions
                }
            }
        }

        private static StorySequenceDef LoadSequence(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            var sequence = AssetDatabase.LoadAssetAtPath<StorySequenceDef>($"{M3StoryDataBuilder.StoryDir}/{id}.asset");
            if (sequence == null) Debug.LogWarning($"[HacHo] Chưa có tranh kể '{id}'.");
            return sequence;
        }

        /// <summary>One locked screen centred on x. Clearing it saves at its right end.</summary>
        private static CombatArenaSection BuildArena(StageCore core, Transform parent, float x, string label, string stageId,
            string checkpointId, params EnemyDef[] defs)
        {
            var go = new GameObject("ArenaSection_" + checkpointId);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, 3f, 0f);
            var trigger = go.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(20f, 10f);

            GameObject left = CreateInvisibleWall("ArenaWall_Left", go.transform, new Vector2(-12f, 2f), new Vector2(1f, 16f));
            GameObject right = CreateInvisibleWall("ArenaWall_Right", go.transform, new Vector2(12f, 2f), new Vector2(1f, 16f));

            var enemies = new EnemyBrain[defs.Length];
            var spawns = new Vector2[defs.Length];
            for (int i = 0; i < defs.Length; i++)
            {
                spawns[i] = new Vector2(x + Mathf.Lerp(0f, 10f, defs.Length > 1 ? i / (defs.Length - 1f) : 0.5f), 0f);
                enemies[i] = BuildLinhBongEnemy($"Enemy_{i + 1}_{defs[i].enemyId}", go.transform, core.sprite, core.moveConfig, defs[i], core.truong.transform, spawns[i]);
                enemies[i].GetComponent<FighterMotor>().SetWorldBounds(x - 12f, x + 12f);
            }

            var section = go.AddComponent<CombatArenaSection>();
            section.SetLabel(label);
            section.Configure(core.cam, x, left, right, new Vector2(x - 9.5f, 0f), enemies, spawns, core.player, x - 10f);
            SaveWhenCleared(section, stageId, checkpointId, x + 10f);
            return section;
        }

        /// <summary>Autosave after a fight; "Chơi tiếp" puts Truong at exitX. Call after BuildStageSystems.</summary>
        private static void SaveWhenCleared(MonoBehaviour section, string stageId, string checkpointId, float exitX)
        {
            section.gameObject.AddComponent<SaveOnAreaCleared>().Configure(section, stageId, checkpointId);
            RegisterCheckpoint(checkpointId, exitX);
        }

        private static void BuildCheckpoint(StageCore core, float x, string stageId, string checkpointId)
        {
            BuildSaveStation(core.sprite, new Vector2(x, 0f), stageId, checkpointId);
            RegisterCheckpoint(checkpointId, x);
        }

        private static void RegisterCheckpoint(string id, float x)
        {
            Object.FindAnyObjectByType<CheckpointRegistry>().Register(id, new Vector2(x, 0f));
        }

        private static EnemyDef LoadEnemy(string id) => AssetDatabase.LoadAssetAtPath<EnemyDef>($"{EnemiesDir}/Enemy_{id}.asset");

        private static void BuildBreakableRow(StageCore core, Transform parent, string[] ids, float[] xs)
        {
            var config = AssetDatabase.LoadAssetAtPath<PickupConfig>(BreakableConfigPath);
            for (int i = 0; i < xs.Length; i++)
            {
                string id = ids[i % ids.Length];
                Color color = id == "bu_nhin_rom" ? DongHoPalette.VangHoaHoe : id == "sap_cho" ? DongHoPalette.NauDat : DongHoPalette.NauBun;
                BuildBreakable(parent, core.sprite, config, id, xs[i], color);
            }
        }
    }
}
