using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Kinematic 2D fighter motor for single-plane side-scrolling movement, jumping, crouching (60% height),
    /// and horizontal facing flip. Uses preallocated Physics2D buffers for zero per-frame GC allocations.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class FighterMotor : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private MovementConfig config;

        [Header("References")]
        [Tooltip("Root transform holding visuals (flipped on X when facing changes, scaled on Y when crouching).")]
        [SerializeField] private Transform visualRoot;

        [Tooltip("Optional Hurtbox trigger collider resized to 60% height while crouching.")]
        [SerializeField] private BoxCollider2D hurtboxCollider;

        [Header("World Clamp (optional; overridden by ArenaSection in later steps)")]
        [SerializeField] private bool clampHorizontal = true;
        [SerializeField] private float minWorldX = -9.5f;
        [SerializeField] private float maxWorldX = 109.5f;

        private Rigidbody2D _rb;
        private BoxCollider2D _bodyCollider;
        private ContactFilter2D _groundFilter;
        private readonly RaycastHit2D[] _hitBuffer = new RaycastHit2D[8];

        private Vector2 _velocity;
        private float _moveInputX;
        private bool _crouchRequested;
        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private int _airJumpsUsed;
        private float _knockbackVelocityX;
        private bool _movementLocked;
        private float _slowMultiplier = 1f;
        private float _slowTimer;
        private Vector3 _initialVisualScale = Vector3.one;

        public bool IsGrounded { get; private set; }
        public bool IsCrouching { get; private set; }
        public bool IsMovementLocked => _movementLocked;
        public bool IsSlowed => _slowTimer > 0f;
        public int FacingDirection { get; private set; } = 1;
        public Vector2 Velocity => _velocity;
        public MovementConfig Config => config;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _bodyCollider = GetComponent<BoxCollider2D>();

            _rb.bodyType = RigidbodyType2D.Kinematic;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _rb.useFullKinematicContacts = false;
            _rb.gravityScale = 0f;

            if (visualRoot != null)
            {
                _initialVisualScale = visualRoot.localScale;
            }

            ConfigureFilter();
            ApplyStandingCollider();
        }

        private void OnValidate()
        {
            if (_groundFilter.useLayerMask && config != null)
            {
                _groundFilter.SetLayerMask(config.groundMask);
            }
        }

        private void ConfigureFilter()
        {
            _groundFilter = new ContactFilter2D
            {
                useLayerMask = true,
                useTriggers = false
            };
            LayerMask mask = config != null ? config.groundMask : (LayerMask)(1 << 6);
            _groundFilter.SetLayerMask(mask);
        }

        public void SetConfig(MovementConfig newConfig)
        {
            config = newConfig;
            ConfigureFilter();
            ApplyStandingCollider();
        }

        public void SetReferences(Transform visual, BoxCollider2D hurtbox)
        {
            visualRoot = visual;
            hurtboxCollider = hurtbox;
            if (visualRoot != null)
            {
                _initialVisualScale = visualRoot.localScale;
            }
        }

        public void SetHorizontalInput(float horizontal)
        {
            _moveInputX = Mathf.Clamp(horizontal, -1f, 1f);
            if (_moveInputX > 0.05f)
            {
                SetFacing(1);
            }
            else if (_moveInputX < -0.05f)
            {
                SetFacing(-1);
            }
        }

        public void RequestJump()
        {
            if (config == null) return;
            _jumpBufferTimer = config.jumpBufferTime;
        }

        public void SetCrouch(bool crouch)
        {
            _crouchRequested = crouch;
        }

        public void SetWorldBounds(float minX, float maxX)
        {
            clampHorizontal = true;
            minWorldX = minX;
            maxWorldX = maxX;
        }

        public void SetMovementLocked(bool locked)
        {
            _movementLocked = locked;
            if (locked)
            {
                _moveInputX = 0f;
            }
        }

        public void ApplyKnockback(float velocityX)
        {
            _knockbackVelocityX = velocityX;
        }

        /// <summary>Applies a temporary movement slow (e.g. mud projectile: 0.6x for 1.0s).</summary>
        public void ApplySlow(float speedMultiplier, float durationSeconds)
        {
            if (durationSeconds <= 0f) return;
            _slowMultiplier = Mathf.Clamp(speedMultiplier, 0.1f, 1f);
            _slowTimer = Mathf.Max(_slowTimer, durationSeconds);
        }

        public void ClearSlow()
        {
            _slowTimer = 0f;
            _slowMultiplier = 1f;
        }

        public void SetFacingDirection(int dir)
        {
            SetFacing(dir >= 0 ? 1 : -1);
        }

        public void TeleportTo(Vector2 worldPosition)
        {
            _velocity = Vector2.zero;
            _knockbackVelocityX = 0f;
            _jumpBufferTimer = 0f;
            if (_rb != null)
            {
                _rb.position = worldPosition;
            }
            transform.position = new Vector3(worldPosition.x, worldPosition.y, transform.position.z);
        }

        private void FixedUpdate()
        {
            if (config == null) return;

            float dt = Time.fixedDeltaTime;

            // Update crouch state first so horizontal speed & collider size match this step
            UpdateCrouchState();

            // Coyote & jump buffer timers
            if (IsGrounded)
            {
                _coyoteTimer = config.coyoteTime;
                _airJumpsUsed = 0;
            }
            else
            {
                _coyoteTimer = Mathf.Max(0f, _coyoteTimer - dt);
            }

            if (_jumpBufferTimer > 0f)
            {
                _jumpBufferTimer = Mathf.Max(0f, _jumpBufferTimer - dt);
            }

            // Decay knockback & slow timers smoothly
            if (_slowTimer > 0f)
            {
                _slowTimer = Mathf.Max(0f, _slowTimer - dt);
                if (_slowTimer <= 0f) _slowMultiplier = 1f;
            }

            if (Mathf.Abs(_knockbackVelocityX) > 0.01f)
            {
                _knockbackVelocityX = Mathf.MoveTowards(_knockbackVelocityX, 0f, config.knockbackDeceleration * dt);
            }
            else
            {
                _knockbackVelocityX = 0f;
            }

            // Horizontal speed (zero when locked or crouching, scaled by mud slow)
            float speedScale = (_movementLocked || IsCrouching) ? (_movementLocked ? 0f : config.crouchMoveMultiplier) : 1f;
            _velocity.x = (_moveInputX * config.moveSpeed * speedScale * _slowMultiplier) + _knockbackVelocityX;

            // Trigger buffered jump when grounded (or within coyote window) and not locked/blocked overhead
            if (!_movementLocked && _jumpBufferTimer > 0f && _coyoteTimer > 0f && CanStandUp())
            {
                if (IsCrouching)
                {
                    ApplyCrouchState(false);
                }

                _velocity.y = config.JumpVelocity;
                IsGrounded = false;
                _coyoteTimer = 0f;
                _jumpBufferTimer = 0f;
            }
            else if (!_movementLocked && _jumpBufferTimer > 0f && !IsGrounded && _coyoteTimer <= 0f
                && MovementConfig.CanAirJump(config.maxJumps, _airJumpsUsed))
            {
                _velocity.y = config.JumpVelocity;
                _airJumpsUsed++;
                _jumpBufferTimer = 0f;
            }

            // Apply gravity
            _velocity.y = Mathf.Max(-config.maxFallSpeed, _velocity.y + config.Gravity * dt);

            // Swept move: horizontal then vertical for crisp corner handling
            Vector2 pos = _rb.position;
            pos = MoveHorizontal(pos, _velocity.x * dt);
            pos = MoveVertical(pos, _velocity.y * dt);

            if (clampHorizontal)
            {
                float halfW = _bodyCollider.size.x * 0.5f;
                float clampedX = Mathf.Clamp(pos.x, minWorldX + halfW, maxWorldX - halfW);
                if (!Mathf.Approximately(clampedX, pos.x))
                {
                    pos.x = clampedX;
                    _velocity.x = 0f;
                }
            }

            _rb.MovePosition(pos);
        }

        private Vector2 MoveHorizontal(Vector2 origin, float deltaX)
        {
            if (Mathf.Abs(deltaX) < 0.0001f) return origin;

            float sign = Mathf.Sign(deltaX);
            float dist = Mathf.Abs(deltaX);
            float skin = config.skinWidth;

            Vector2 boxCenter = origin + _bodyCollider.offset;
            Vector2 castSize = new Vector2(
                Mathf.Max(0.05f, _bodyCollider.size.x - skin * 2f),
                Mathf.Max(0.05f, _bodyCollider.size.y - skin * 2f));

            int hitCount = Physics2D.BoxCast(
                boxCenter,
                castSize,
                0f,
                new Vector2(sign, 0f),
                _groundFilter,
                _hitBuffer,
                dist + skin);

            float allowed = dist;
            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit2D hit = _hitBuffer[i];
                if (hit.collider == _bodyCollider) continue;
                float moveDist = Mathf.Max(0f, hit.distance - skin);
                if (moveDist < allowed)
                {
                    allowed = moveDist;
                    _velocity.x = 0f;
                }
            }

            origin.x += sign * allowed;
            return origin;
        }

        private Vector2 MoveVertical(Vector2 origin, float deltaY)
        {
            float skin = config.skinWidth;
            float sign = deltaY >= 0f ? 1f : -1f;
            float dist = Mathf.Abs(deltaY);
            float castDist = Mathf.Max(dist, 0.02f) + skin;

            Vector2 boxCenter = origin + _bodyCollider.offset;
            Vector2 castSize = new Vector2(
                Mathf.Max(0.05f, _bodyCollider.size.x - skin * 2f),
                Mathf.Max(0.05f, _bodyCollider.size.y - skin * 2f));

            int hitCount = Physics2D.BoxCast(
                boxCenter,
                castSize,
                0f,
                new Vector2(0f, sign),
                _groundFilter,
                _hitBuffer,
                castDist);

            float allowed = dist;
            bool landed = false;
            bool hitCeiling = false;

            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit2D hit = _hitBuffer[i];
                if (hit.collider == _bodyCollider) continue;

                float moveDist = Mathf.Max(0f, hit.distance - skin);
                if (moveDist <= allowed + 0.001f)
                {
                    if (moveDist < allowed)
                    {
                        allowed = moveDist;
                    }

                    if (sign < 0f)
                    {
                        landed = true;
                    }
                    else
                    {
                        hitCeiling = true;
                    }
                }
            }

            origin.y += sign * allowed;

            if (landed)
            {
                IsGrounded = true;
                _velocity.y = 0f;
            }
            else
            {
                IsGrounded = false;
                if (hitCeiling && _velocity.y > 0f)
                {
                    _velocity.y = 0f;
                }
            }

            return origin;
        }

        private void UpdateCrouchState()
        {
            bool wantsCrouch = _crouchRequested && IsGrounded;
            if (wantsCrouch == IsCrouching) return;

            if (!wantsCrouch && !CanStandUp())
            {
                return;
            }

            ApplyCrouchState(wantsCrouch);
        }

        private bool CanStandUp()
        {
            if (!IsCrouching || config == null) return true;

            float currentHeight = _bodyCollider.size.y;
            float extraHeight = config.standingHeight - currentHeight;
            if (extraHeight <= 0.01f) return true;

            float skin = config.skinWidth;
            Vector2 checkCenter = _rb.position + new Vector2(0f, currentHeight + extraHeight * 0.5f);
            Vector2 checkSize = new Vector2(
                Mathf.Max(0.05f, _bodyCollider.size.x - skin * 2f),
                Mathf.Max(0.05f, extraHeight - skin));

            int hitCount = Physics2D.BoxCast(
                checkCenter,
                checkSize,
                0f,
                Vector2.up,
                _groundFilter,
                _hitBuffer,
                0.01f);

            for (int i = 0; i < hitCount; i++)
            {
                if (_hitBuffer[i].collider != _bodyCollider)
                {
                    return false;
                }
            }

            return true;
        }

        private void ApplyStandingCollider()
        {
            if (_bodyCollider == null || config == null) return;
            IsCrouching = false;
            SetColliderHeight(config.standingWidth, config.standingHeight);
            UpdateVisualTransform();
        }

        private void ApplyCrouchState(bool crouch)
        {
            IsCrouching = crouch;
            float targetHeight = crouch ? config.CrouchHeight : config.standingHeight;
            SetColliderHeight(config.standingWidth, targetHeight);
            UpdateVisualTransform();
        }

        private void SetColliderHeight(float width, float height)
        {
            Vector2 size = new Vector2(width, height);
            Vector2 offset = new Vector2(0f, height * 0.5f);

            _bodyCollider.size = size;
            _bodyCollider.offset = offset;

            if (hurtboxCollider != null)
            {
                hurtboxCollider.size = size;
                hurtboxCollider.offset = offset;
            }
        }

        private void SetFacing(int dir)
        {
            if (dir == FacingDirection) return;
            FacingDirection = dir;
            UpdateVisualTransform();
        }

        private void UpdateVisualTransform()
        {
            if (visualRoot == null || config == null) return;

            float heightScale = IsCrouching ? config.crouchHeightRatio : 1f;
            visualRoot.localScale = new Vector3(
                Mathf.Abs(_initialVisualScale.x) * FacingDirection,
                _initialVisualScale.y * heightScale,
                _initialVisualScale.z);
        }
    }
}
