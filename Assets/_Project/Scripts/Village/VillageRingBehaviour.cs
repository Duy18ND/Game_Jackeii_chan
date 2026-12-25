using UnityEngine;
using UnityEngine.InputSystem;

namespace HacHo
{
    /// <summary>
    /// A wrestling ring entered with L. Truong keeps normal control. While it runs, grapples use the
    /// friendly config (no damage); config and HP are put back on finish, walk-away, disable and respawn.
    /// </summary>
    public abstract class VillageRingBehaviour : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] protected VillageConfig config;
        [SerializeField] protected PlayerController player;
        [SerializeField] protected VillageProgress progress;
        [SerializeField] private GrappleConfig ringGrapple;
        [SerializeField] private GrappleConfig normalGrapple;

        private InputAction _guard;
        private HealthComponent _health;
        private int _healthBefore;
        private bool _configSwapped;

        public bool IsRunning { get; private set; }

        protected GrappleSystem Grapple { get; private set; }
        protected FighterMotor PlayerMotor { get; private set; }
        protected VillageSettings Settings => config != null ? config.settings : _defaults;
        protected bool GuardHeld => _guard != null && _guard.IsPressed();
        protected Vector3 PlayerPosition => player.transform.position;

        private readonly VillageSettings _defaults = new VillageSettings();

        protected abstract string EntryPrompt { get; }
        protected abstract void Begin();
        protected abstract void Tick(float dt);
        protected abstract void DrawRing();
        protected abstract void End();

        public void ConfigureRing(InputActionAsset actions, VillageConfig villageConfig, PlayerController playerRef,
            VillageProgress villageProgress, GrappleConfig friendly, GrappleConfig normal)
        {
            inputActions = actions;
            config = villageConfig;
            player = playerRef;
            progress = villageProgress;
            ringGrapple = friendly;
            normalGrapple = normal;
        }

        private void OnDisable()
        {
            Stop(restoreHealth: true);
        }

        private void Update()
        {
            if (!Bind()) return;
            // The pause menu disables Truong: that must not count as leaving the ring.
            if (Time.timeScale <= 0f) return;

            if (!IsRunning)
            {
                if (InZone() && CanStart() && _guard.WasPressedThisFrame()) StartRing();
                return;
            }

            if (Mathf.Abs(PlayerPosition.x - transform.position.x) > Settings.abortDistance || !player.isActiveAndEnabled)
            {
                Stop(restoreHealth: true);
                return;
            }

            Tick(Time.deltaTime);
        }

        protected void Stop(bool restoreHealth)
        {
            if (!IsRunning) return;
            IsRunning = false;

            End();
            if (_configSwapped && Grapple != null) Grapple.Configure(normalGrapple);
            _configSwapped = false;
            if (player != null) player.OnPlayerRespawned -= HandleRespawn;
            if (restoreHealth && _health != null && !_health.IsDead) _health.SetCurrentHealth(_healthBefore);
        }

        /// <summary>Ends the grapple with this opponent without a winner.</summary>
        protected void DropGrapple(FriendlyWrestler wrestler)
        {
            if (Grapple != null && Grapple.IsGrappling && ReferenceEquals(Grapple.ActiveTarget, wrestler))
            {
                Grapple.CancelGrapple(false);
            }
        }

        private void StartRing()
        {
            _healthBefore = _health.CurrentHealth;
            _health.HealFull();
            if (ringGrapple != null && normalGrapple != null)
            {
                Grapple.Configure(ringGrapple);
                _configSwapped = true;
            }

            player.OnPlayerRespawned += HandleRespawn;
            IsRunning = true;
            Begin();
        }

        // The respawn already refilled HP.
        private void HandleRespawn() => Stop(restoreHealth: false);

        private bool CanStart()
        {
            return player.isActiveAndEnabled && !_health.IsDead && !_health.IsInHitstun
                   && PlayerMotor.IsGrounded && !Grapple.IsGrappling;
        }

        private bool InZone()
        {
            Vector3 offset = PlayerPosition - transform.position;
            return Mathf.Abs(offset.x) <= Settings.entryHalfWidth && Mathf.Abs(offset.y) <= 1f;
        }

        private bool Bind()
        {
            if (player == null) return false;
            if (_health == null)
            {
                _health = player.GetComponent<HealthComponent>();
                Grapple = player.GetComponent<GrappleSystem>();
                PlayerMotor = player.GetComponent<FighterMotor>();
            }

            if (_guard == null && inputActions != null)
            {
                _guard = inputActions.FindActionMap("Gameplay", false)?.FindAction("Guard", false);
            }

            return _guard != null && _health != null && Grapple != null && PlayerMotor != null;
        }

        private void OnGUI()
        {
            if (player == null) return;
            if (IsRunning) DrawRing();
            else if (_health != null && InZone())
            {
                MiniGameGui.Label(Screen.height * 0.7f, EntryPrompt, 22, DongHoPalette.VangHoaHoe);
            }
        }
    }
}
