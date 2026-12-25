using UnityEngine;
using UnityEngine.SceneManagement;

namespace HacHo
{
    /// <summary>Scene travel between stages and the rest village, keeping the save session applied.</summary>
    public static class RestVillageFlow
    {
        public const string VillageSceneName = "LangNghi";
        public const string VillageCheckpointId = "lang_nghi";

        private static bool _applyOnLoad;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            _applyOnLoad = false;
        }

        /// <summary>Call when a stage is finished: records it, saves and opens the rest village.</summary>
        public static bool CompleteStage(string stageId)
        {
            SaveService service = SaveService.Active;
            if (service == null)
            {
                Debug.LogWarning("RestVillageFlow: no SaveService, progress cannot be kept.");
                return false;
            }

            // Autosave creates the session when a scene was played directly.
            if (service.Session == null) service.Autosave(stageId, VillageCheckpointId);
            RestVillageRules.MarkCompleted(service.Session, stageId);
            service.Autosave(stageId, VillageCheckpointId);
            return Load(VillageSceneName);
        }

        /// <summary>Leaves the village for a stage (next one or a replay).</summary>
        public static bool GoToStage(RestStageEntry stage)
        {
            if (stage == null || !CanLoad(stage.sceneName)) return false;
            if (SaveService.Active != null) SaveService.Active.Autosave(stage.stageId, "");
            return Load(stage.sceneName);
        }

        public static bool CanLoad(string sceneName) =>
            !string.IsNullOrEmpty(sceneName) && Application.CanStreamedLevelBeLoaded(sceneName);

        private static bool Load(string sceneName)
        {
            if (!CanLoad(sceneName))
            {
                Debug.LogWarning($"RestVillageFlow: scene '{sceneName}' is not in the build settings.");
                return false;
            }

            if (!_applyOnLoad)
            {
                _applyOnLoad = true;
                SceneManager.sceneLoaded += HandleSceneLoaded;
            }

            SceneManager.LoadScene(sceneName);
            return true;
        }

        // Runs after OnEnable and before Start of the new scene: the bindings are already subscribed.
        private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            _applyOnLoad = false;
            if (SaveService.Active != null) SaveService.Active.ApplySession();
        }
    }
}
