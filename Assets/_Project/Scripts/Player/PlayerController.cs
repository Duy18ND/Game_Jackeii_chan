using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HacHo
{
    /// <summary>
    /// M0-02: Reads GDD v2 5-button HacHoControls.inputactions (Gameplay map):
    /// Move (A/D), Crouch (S), Jump (W/Space), Attack (J tap/hold), Grab (K - M1), Guard (L), Special (I - M1), WeaponSwitch (Q - M2).
    /// </summary>
    [RequireComponent(typeof(FighterMotor))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private string actionMapName = "Gameplay";

        [Header("Respawn")]
        [SerializeField] private Vector2 respawnPosition = Vector2.zero;
        [SerializeField] private float respawnDelaySeconds = 0.8f;

        private FighterMotor _motor;
        private ComboRunner _combo;
        private GuardSystem _guard;
        private HealthComponent _health;
        private GrappleSystem _grapple;
        private PlayerItems _items;
        private InputAction _healPotionAction;
        private InputAction _qiPotionAction;
        private WeaponHolder _weapon;
        private SpecialMoveRunner _special;

        private InputActionMap _gameplayMap;
        private InputAction _moveAction;
        private InputAction _jumpAction;
        private InputAction _crouchAction;
        private InputAction _attackAction;
        private InputAction _guardAction;
        private InputAction _grabAction;
        private InputAction _weaponSwitchAction;
        private InputAction _specialAction;

        private float _respawnTimer;
        private bool _waitingRespawn;

        public event Action OnPlayerRespawned;

        private void Awake()
        {
            _motor = GetComponent<FighterMotor>();
            _combo = GetComponent<ComboRunner>();
            _guard = GetComponent<GuardSystem>();
            _health = GetComponent<HealthComponent>();
            _grapple = GetComponent<GrappleSystem>();
            _items = GetComponent<PlayerItems>();
            _weapon = GetComponent<WeaponHolder>();
            _special = GetComponent<SpecialMoveRunner>();
            respawnPosition = transform.position;
            BindActions();
        }

        private void OnEnable()
        {
            if (_gameplayMap == null) BindActions();

            if (_jumpAction != null) _jumpAction.performed += OnJumpPerformed;
            if (_attackAction != null)
            {
                _attackAction.started += OnAttackStarted;
                _attackAction.canceled += OnAttackCanceled;
            }
            if (_guardAction != null) _guardAction.performed += OnGuardPressed;
            if (_grabAction != null) _grabAction.performed += OnGrabPressed;
            if (_weaponSwitchAction != null) _weaponSwitchAction.performed += OnWeaponSwitchPressed;
            if (_specialAction != null) _specialAction.performed += OnSpecialPressed;
            if (_health != null) _health.OnDied += OnPlayerDied;

            _gameplayMap?.Enable();
        }

        private void OnDisable()
        {
            if (_jumpAction != null) _jumpAction.performed -= OnJumpPerformed;
            if (_attackAction != null)
            {
                _attackAction.started -= OnAttackStarted;
                _attackAction.canceled -= OnAttackCanceled;
            }
            if (_guardAction != null) _guardAction.performed -= OnGuardPressed;
            if (_grabAction != null) _grabAction.performed -= OnGrabPressed;
            if (_weaponSwitchAction != null) _weaponSwitchAction.performed -= OnWeaponSwitchPressed;
            if (_specialAction != null) _specialAction.performed -= OnSpecialPressed;
            if (_health != null) _health.OnDied -= OnPlayerDied;

            _gameplayMap?.Disable();
        }

        public void SetInputActions(InputActionAsset asset)
        {
            inputActions = asset;
            if (Application.isPlaying && isActiveAndEnabled)
            {
                OnDisable();
                BindActions();
                OnEnable();
            }
            else if (Application.isPlaying)
            {
                BindActions();
            }
        }

        public void SetRespawnCheckpoint(Vector2 position)
        {
            respawnPosition = position;
        }

        /// <summary>
        /// Same as the respawn after a death, but at once and also while alive (M6-04: thrown by Lam restarts the duel).
        /// </summary>
        public void RestartAtCheckpoint() => PerformRespawn();

        private void BindActions()
        {
            if (inputActions == null) return;

            _gameplayMap = inputActions.FindActionMap(actionMapName, throwIfNotFound: false);
            if (_gameplayMap == null) return;

            _moveAction = _gameplayMap.FindAction("Move", throwIfNotFound: false);
            _jumpAction = _gameplayMap.FindAction("Jump", throwIfNotFound: false);
            _crouchAction = _gameplayMap.FindAction("Crouch", throwIfNotFound: false);
            _attackAction = _gameplayMap.FindAction("Attack", throwIfNotFound: false);
            _guardAction = _gameplayMap.FindAction("Guard", throwIfNotFound: false);
            _grabAction = _gameplayMap.FindAction("Grab", throwIfNotFound: false);
            _weaponSwitchAction = _gameplayMap.FindAction("WeaponSwitch", throwIfNotFound: false);
            _specialAction = _gameplayMap.FindAction("Special", throwIfNotFound: false);
            // TODO(thiết kế): the potion buttons (1, 2, LB, LT) are a proposal, not approved yet.
            _healPotionAction = _gameplayMap.FindAction("UseHealPotion", throwIfNotFound: false);
            _qiPotionAction = _gameplayMap.FindAction("UseQiPotion", throwIfNotFound: false);
        }

        private void Update()
        {
            if (_waitingRespawn)
            {
                _respawnTimer -= Time.deltaTime;
                if (_respawnTimer <= 0f) PerformRespawn();
                return;
            }

            if (_motor == null || _gameplayMap == null) return;

            // M1-01: While grappling, route screen-space directional input to GrappleSystem
            if (_grapple != null && _grapple.IsGrappling)
            {
                if (_guard != null) _guard.SetGuardInput(false, false);
                _motor.SetMovementLocked(true);
                _motor.SetHorizontalInput(0f);

                if (_grapple.Phase == GrapplePhase.SapNgaWindow)
                {
                    Vector2 grappleMove = _moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero;
                    bool crouchDown = _crouchAction != null && _crouchAction.IsPressed();
                    bool jumpDown = _jumpAction != null && _jumpAction.IsPressed();
                    _grapple.FeedDirectionInput(grappleMove, crouchDown, jumpDown);
                }
                return;
            }

            bool stunned = (_health != null && _health.IsInHitstun) || (_guard != null && _guard.IsGuardBroken);
            bool attacking = _combo != null && _combo.IsAttacking;
            bool rawGuardHeld = _guardAction != null && _guardAction.IsPressed();
            bool canGuard = !stunned && !attacking && _motor.IsGrounded;
            bool guardHeld = rawGuardHeld && canGuard;

            if (_guard != null)
            {
                _guard.SetGuardInput(rawGuardHeld, canGuard);
            }

            if (_items != null && !stunned)
            {
                if (_healPotionAction != null && _healPotionAction.WasPressedThisFrame()) _items.TryUseHealPotion();
                if (_qiPotionAction != null && _qiPotionAction.WasPressedThisFrame()) _items.TryUseQiPotion();
            }

            // Allow airborne horizontal drift while doing air kick, otherwise lock movement during grounded attacks/charge/guard/stun
            bool lockMovement = stunned || guardHeld || (attacking && _motor.IsGrounded);
            _motor.SetMovementLocked(lockMovement);

            if (lockMovement)
            {
                _motor.SetHorizontalInput(0f);
                if (!attacking) _motor.SetCrouch(false);
                return;
            }

            Vector2 move = _moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero;
            bool crouchHeld = _crouchAction != null && _crouchAction.IsPressed();

            _motor.SetHorizontalInput(move.x);
            _motor.SetCrouch(crouchHeld);
        }

        private void OnJumpPerformed(InputAction.CallbackContext context)
        {
            if (_waitingRespawn || _motor == null) return;
            if (_grapple != null && _grapple.IsGrappling) return;
            if (_motor.IsMovementLocked) return;
            _motor.RequestJump();
        }

        private void OnAttackStarted(InputAction.CallbackContext context)
        {
            if (_waitingRespawn) return;
            if (_grapple != null && _grapple.IsGrappling)
            {
                _grapple.OnStruggleMashPressed();
                return;
            }
            if (_combo == null) return;
            _combo.OnAttackPressed();
        }

        private void OnAttackCanceled(InputAction.CallbackContext context)
        {
            if (_waitingRespawn || _combo == null) return;
            if (_grapple != null && _grapple.IsGrappling) return;
            _combo.OnAttackReleased();
        }

        private void OnGuardPressed(InputAction.CallbackContext context)
        {
            if (_waitingRespawn) return;
            if (_grapple != null && _grapple.IsGrappling) return;
            // Feint (Đòn nhử): cancel the charge here; input callbacks run before Update, so this same
            // frame's Update sees "not attacking" and starts the guard as a fresh L press.
            if (_combo != null)
            {
                _combo.TryFeintCancel();
            }
        }

        private void OnGrabPressed(InputAction.CallbackContext context)
        {
            if (_waitingRespawn) return;
            // K with a weapon in hand throws (or pulls) it instead of grabbing (GDD v2 §8).
            if (_weapon != null && _weapon.TryHandleGrabInput()) return;
            if (_grapple != null)
            {
                _grapple.TryStartPlayerGrab();
            }
        }

        private void OnWeaponSwitchPressed(InputAction.CallbackContext context)
        {
            if (_waitingRespawn || _weapon == null) return;
            _weapon.TryToggleOrSwap();
        }

        private void OnSpecialPressed(InputAction.CallbackContext context)
        {
            if (_waitingRespawn || _special == null) return;
            if (_grapple != null && _grapple.IsGrappling) return;
            float moveX = _moveAction != null ? _moveAction.ReadValue<Vector2>().x : 0f;
            bool down = _crouchAction != null && _crouchAction.IsPressed();
            _special.TryUseSpecial(moveX, down);
        }

        private void OnPlayerDied()
        {
            _waitingRespawn = true;
            _respawnTimer = respawnDelaySeconds;
            if (_combo != null) _combo.CancelCurrentAttack();
            if (_guard != null) _guard.ResetGuard();
            if (_motor != null) _motor.SetMovementLocked(true);
            M0DebugState.PushFrameLog("[Trường] Hết máu -> Hồi sinh ở đầu đoạn!");
        }

        private void PerformRespawn()
        {
            _waitingRespawn = false;
            if (_health != null) _health.HealFull();
            if (_guard != null) _guard.ResetGuard();
            if (_grapple != null && _grapple.IsGrappling) _grapple.CancelGrapple(false);
            if (_motor != null)
            {
                _motor.ClearSlow();
                _motor.SetMovementLocked(false);
                _motor.TeleportTo(respawnPosition);
            }
            OnPlayerRespawned?.Invoke();
        }
    }
}
