using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M0 Step 6: Training dummy with HP, hit flash, knockback sway, falls over at 0 HP, and stands back up after 3s.
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public class TrainingDummy : MonoBehaviour
    {
        [SerializeField] private Transform visualRoot;
        [SerializeField] private float resetDelaySeconds = 3.0f;

        private HealthComponent _health;
        private Collider2D _hurtboxCollider;
        private float _resetTimer;
        private float _swayAngle;
        private bool _fallen;

        public void SetVisualRoot(Transform root, Collider2D hurtbox)
        {
            visualRoot = root;
            _hurtboxCollider = hurtbox;
        }

        private void Awake()
        {
            _health = GetComponent<HealthComponent>();
            if (_hurtboxCollider == null)
            {
                var hurtbox = GetComponentInChildren<Hurtbox2D>();
                if (hurtbox != null) _hurtboxCollider = hurtbox.GetComponent<Collider2D>();
            }
        }

        private void OnEnable()
        {
            if (_health != null)
            {
                _health.OnDamaged += HandleDamaged;
                _health.OnDied += HandleDied;
            }
        }

        private void OnDisable()
        {
            if (_health != null)
            {
                _health.OnDamaged -= HandleDamaged;
                _health.OnDied -= HandleDied;
            }
        }

        private void HandleDamaged(HitInfo hit, int finalDamage, bool guarded, bool parryWindow)
        {
            _swayAngle = -hit.KnockbackDirection * (hit.Attack.isHeavy ? 18f : 10f);
            M0DebugState.PushFrameLog($"[Hình nộm] Trúng {hit.Attack.displayName} (-{finalDamage} máu, còn {_health.CurrentHealth}/{_health.MaxHealth})");
        }

        private void HandleDied()
        {
            _fallen = true;
            _resetTimer = resetDelaySeconds;
            if (_hurtboxCollider != null) _hurtboxCollider.enabled = false;
            if (visualRoot != null) visualRoot.localRotation = Quaternion.Euler(0f, 0f, -90f);
            M0DebugState.PushFrameLog("[Hình nộm] Ngã! (Tự dựng lại sau 3s)");
        }

        private void Update()
        {
            if (_fallen)
            {
                _resetTimer -= Time.deltaTime;
                if (_resetTimer <= 0f)
                {
                    _fallen = false;
                    if (visualRoot != null) visualRoot.localRotation = Quaternion.identity;
                    if (_hurtboxCollider != null) _hurtboxCollider.enabled = true;
                    _health.HealFull();
                }
                return;
            }

            if (Mathf.Abs(_swayAngle) > 0.1f && visualRoot != null)
            {
                _swayAngle = Mathf.MoveTowards(_swayAngle, 0f, 90f * Time.deltaTime);
                visualRoot.localRotation = Quaternion.Euler(0f, 0f, _swayAngle);
            }
        }
    }
}
