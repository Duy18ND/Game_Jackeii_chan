using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HacHo
{
    /// <summary>
    /// One thing to do in the flashback: a zone around a sign, entered with L. Lam keeps her normal controls.
    /// Ends cleanly when disabled or when Lam respawns.
    /// </summary>
    public abstract class FlashbackActivity : MonoBehaviour
    {
        [SerializeField] private FlashbackConfig config;
        [SerializeField] private PlayerController player;
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField, Min(0.1f)] private float entryHalfWidth = 1.5f;

        private InputAction _guard;
        private string _message;
        private float _messageTimer;

        /// <summary>Raised each time the activity was played to an end, won or lost.</summary>
        public event Action<FlashbackStep> OnPlayed;

        public abstract FlashbackStep Step { get; }
        public abstract bool IsRunning { get; }

        protected FlashbackConfig Config => config;
        protected PlayerController Player => player;
        protected bool InZone { get; private set; }
        protected bool GuardHeld => _guard != null && _guard.IsPressed();
        protected bool GuardPressed => _guard != null && _guard.WasPressedThisFrame();

        /// <summary>Shown in the zone while idle; empty for none.</summary>
        protected abstract string Prompt { get; }
        /// <summary>Smaller line under the prompt.</summary>
        protected virtual string PromptDetail => null;
        /// <summary>Shown at the top while running.</summary>
        protected abstract string Status { get; }
        protected abstract void Tick();
        /// <summary>Back to idle, undoing everything a running activity changed.</summary>
        protected abstract void Cancel();

        public void ConfigureActivity(FlashbackConfig flashbackConfig, PlayerController lam, InputActionAsset actions, float halfWidth)
        {
            config = flashbackConfig;
            player = lam;
            inputActions = actions;
            entryHalfWidth = halfWidth;
        }

        protected virtual void Awake()
        {
            useGUILayout = false;
            if (inputActions != null) _guard = inputActions.FindAction("Gameplay/Guard", throwIfNotFound: false);
            if (config != null && player != null && _guard != null) return;
            Debug.LogError($"[{GetType().Name}] Missing config, player or Guard action; run M6LamBuilder again", this);
            enabled = false;
        }

        protected virtual void OnEnable()
        {
            if (player != null) player.OnPlayerRespawned += Cancel;
        }

        protected virtual void OnDisable()
        {
            if (player != null) player.OnPlayerRespawned -= Cancel;
            Cancel();
            InZone = false;
        }

        private void Update()
        {
            if (_messageTimer > 0f) _messageTimer -= Time.deltaTime;

            Vector3 offset = player.transform.position - transform.position;
            // Controls are taken away while a story sequence plays.
            InZone = player.isActiveAndEnabled && Mathf.Abs(offset.x) <= entryHalfWidth && Mathf.Abs(offset.y) <= 1f;
            Tick();
        }

        protected void Finish(string message)
        {
            _message = message;
            _messageTimer = config.resultSeconds;
            OnPlayed?.Invoke(Step);
        }

        private void OnGUI()
        {
            if (!player.isActiveAndEnabled) return;
            if (IsRunning) MiniGameGui.Label(Screen.height * 0.2f, Status, 22, DongHoPalette.DoSon);
            else if (_messageTimer > 0f) MiniGameGui.Label(Screen.height * 0.2f, _message, 24, DongHoPalette.DoSon);

            if (IsRunning || !InZone) return;
            MiniGameGui.Label(Screen.height * 0.7f, Prompt, 22, DongHoPalette.VangHoaHoe);
            if (PromptDetail != null) MiniGameGui.Label(Screen.height * 0.76f, PromptDetail, 18, DongHoPalette.TrangDiep);
        }
    }
}
