using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Scene-facing owner of the running session: the active slot, its SaveData and autosave.
    /// Survives scene loads. Systems this folder does not know about (wallet, special moves) write
    /// their fields in OnCapture and read them back in OnApply.
    /// </summary>
    public class SaveService : MonoBehaviour
    {
        private const int NoSlot = -1;

        [SerializeField] private SaveConfig config;

        [Tooltip("Slot used when a scene is played directly (no slot menu yet); it is overwritten each run. " +
                 "-1 = take the first empty slot and never overwrite.")]
        [SerializeField] private int directPlaySlot = 0;

        private SaveSystem _system;

        public static SaveService Active { get; private set; }

        public SaveSystem Saves => _system ??= CreateSystem();
        public SaveData Session { get; private set; }
        public int ActiveSlot { get; private set; } = NoSlot;

        /// <summary>Set while a pause or summary screen is up, so it does not count as play time.</summary>
        public bool PlayTimeStopped { get; set; }

        /// <summary>Raised just before writing, so owners can copy their state into the data.</summary>
        public event Action<SaveData> OnCapture;

        /// <summary>Raised by ApplySession, so owners can restore their state from the data.</summary>
        public event Action<SaveData> OnApply;

        /// <summary>Result of every autosave, for a "saved" or "save failed" notice.</summary>
        public event Action<SaveResult> OnSaved;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Active = null;
        }

        /// <summary>Replaces config and storage (tests, or a bootstrap with its own backend).</summary>
        public void Configure(SaveConfig saveConfig, ISaveBackend backend = null)
        {
            config = saveConfig;
            _system = CreateSystem(backend);
        }

        private void Awake()
        {
            if (Active != null && Active != this)
            {
                Destroy(this);
                return;
            }

            Active = this;
            if (transform.parent == null) DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Active == this) Active = null;
        }

        private void Update()
        {
            if (Session != null && !PlayTimeStopped) Session.playTimeSeconds += Time.unscaledDeltaTime;
        }

        /// <summary>Starts a fresh session on a slot. Nothing is written until the first save.</summary>
        public bool NewSession(int slot)
        {
            if (!Saves.IsValidSlot(slot)) return false;
            ActiveSlot = slot;
            Session = new SaveData { difficulty = M0DebugState.CurrentDifficulty };
            return true;
        }

        /// <summary>Leaves the running session (back to the main menu) without writing it.</summary>
        public void EndSession()
        {
            Session = null;
            ActiveSlot = NoSlot;
            PlayTimeStopped = false;
        }

        /// <summary>
        /// Loads a slot into the session; the current session is kept when it fails. Load the stage
        /// scene afterwards, then call ApplySession.
        /// </summary>
        public SaveResult LoadSession(int slot)
        {
            SaveResult result = Saves.Load(slot, out SaveData data);
            if (result != SaveResult.Ok) return result;

            ActiveSlot = slot;
            Session = data;
            return result;
        }

        /// <summary>Pushes the session into the services of the loaded scene.</summary>
        public void ApplySession()
        {
            if (Session == null) return;

            M0DebugState.SetDifficulty(Session.difficulty);
            if (TamService.Active != null) TamService.Active.RestoreSnapshot(Session.GetTam());
            OnApply?.Invoke(Session);
        }

        /// <summary>Autosave entry point for rest stations and area ends (GDD v2 §9).</summary>
        public SaveResult Autosave(string stageId, string checkpointId)
        {
            SaveResult result = EnsureSession() ? Write(stageId, checkpointId) : SaveResult.InvalidSlot;
            if (result != SaveResult.Ok) Debug.LogWarning($"Autosave failed at '{checkpointId}': {result}");
            OnSaved?.Invoke(result);
            return result;
        }

        private bool EnsureSession()
        {
            if (Session != null) return true;

            // TODO(thiết kế): no slot menu yet. A scene played directly reuses directPlaySlot (overwritten each
            // run, so playtests do not fill all 3 slots); -1 takes the first empty slot instead.
            return NewSession(directPlaySlot >= 0 ? directPlaySlot : Saves.FindEmptySlot());
        }

        private SaveResult Write(string stageId, string checkpointId)
        {
            if (!string.IsNullOrEmpty(stageId)) Session.stageId = stageId;
            Session.checkpointId = checkpointId ?? "";
            Session.difficulty = M0DebugState.CurrentDifficulty;
            if (TamService.Active != null) Session.SetTam(TamService.Active.CaptureSnapshot());
            OnCapture?.Invoke(Session);
            return Saves.Save(ActiveSlot, Session);
        }

        private SaveSystem CreateSystem(ISaveBackend backend = null)
        {
            backend ??= SaveBackendFactory.Create();
            return config != null
                ? new SaveSystem(backend, config.slotCount, config.slotKeyPattern)
                : new SaveSystem(backend);
        }
    }
}
