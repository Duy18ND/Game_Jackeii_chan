using UnityEngine;
using UnityEngine.SceneManagement;

namespace HacHo
{
    /// <summary>
    /// Loads a stage for the current session. ApplySession runs in sceneLoaded, which is after Awake and
    /// before the first physics step, so no autosave can write unapplied values over the save.
    /// </summary>
    public static class SessionLoader
    {
        private static bool _pending;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            SceneManager.sceneLoaded -= OnLoaded;
            _pending = false;
        }

        /// <summary>False when the session's stage has no scene in this build.</summary>
        public static bool TryLoadStage(SaveService service)
        {
            if (_pending || service == null || service.Session == null) return false;

            // A save made in the rest village goes back there, not into the finished stage.
            string scene = service.Session.checkpointId == RestVillageFlow.VillageCheckpointId
                ? RestVillageFlow.VillageSceneName
                : MenuCatalog.SceneOfStage(service.Session.stageId);
            if (scene == null || !Application.CanStreamedLevelBeLoaded(scene)) return false;

            _pending = true;
            Time.timeScale = 1f;
            SceneManager.sceneLoaded += OnLoaded;
            SceneManager.LoadScene(scene);
            return true;
        }

        private static void OnLoaded(Scene scene, LoadSceneMode mode)
        {
            SceneManager.sceneLoaded -= OnLoaded;
            _pending = false;

            SaveService service = SaveService.Active;
            if (service == null || service.Session == null) return;

            service.ApplySession();

            GameObject player = GameObject.FindWithTag("Player");
            if (player == null) return;

            SpecialMoveRunner special = player.GetComponent<SpecialMoveRunner>();
            if (special != null)
            {
                foreach (string page in service.Session.unlockedPageIds) special.UnlockPage(page);
            }

            CheckpointRegistry registry = CheckpointRegistry.Active;
            if (registry == null || !registry.TryGet(service.Session.checkpointId, out Vector2 position)) return;

            FighterMotor motor = player.GetComponent<FighterMotor>();
            if (motor != null) motor.TeleportTo(position);
            PlayerController controller = player.GetComponent<PlayerController>();
            if (controller != null) controller.SetRespawnCheckpoint(position);

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (CombatArenaSection arena in root.GetComponentsInChildren<CombatArenaSection>(true))
                    arena.SkipIfBehind(position.x);
            }
        }
    }
}
