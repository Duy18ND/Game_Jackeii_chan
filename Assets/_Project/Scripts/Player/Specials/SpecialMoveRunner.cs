using System.Collections.Generic;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M2-08: resolves I (+ direction) into a Hắc Hổ quyền move, checks the trang quyền phổ and Nội khí,
    /// then runs the move's AttackDef through ComboRunner / Hitbox2D like any other attack.
    /// </summary>
    public class SpecialMoveRunner : MonoBehaviour
    {
        [SerializeField] private SpecialMoveDef[] moves;
        [Tooltip("Pages owned at start (test scene only until page pickups exist).")]
        [SerializeField] private string[] startingPageIds;
        [Tooltip("How long after turning around a held direction still counts as Lùi (seconds).")]
        [SerializeField] private float turnGraceSeconds = 0.2f;

        private readonly HashSet<string> _pages = new HashSet<string>();

        private readonly PageLedger _ledger = new PageLedger();
        private SaveService _service;

        private ComboRunner _combo;
        private FighterMotor _motor;
        private InnerEnergy _energy;
        private GuardSystem _guard;
        private HealthComponent _health;
        private float _counterTime = float.NegativeInfinity;

        private int _lastFacing = 1;
        private float _turnTime = float.NegativeInfinity;

        public void Configure(SpecialMoveDef[] moveDefs, string[] pageIds)
        {
            moves = moveDefs;
            startingPageIds = pageIds;
        }

        private void Awake()
        {
            _combo = GetComponent<ComboRunner>();
            _motor = GetComponent<FighterMotor>();
            _energy = GetComponent<InnerEnergy>();
            _guard = GetComponent<GuardSystem>();
            _health = GetComponent<HealthComponent>();
            if (startingPageIds != null)
            {
                for (int i = 0; i < startingPageIds.Length; i++) UnlockPage(startingPageIds[i]);
            }
            if (_motor != null) _lastFacing = _motor.FacingDirection;
        }

        private void OnEnable()
        {
            Bind(SaveService.Active);
            if (_health == null) _health = GetComponent<HealthComponent>();
            if (_health == null) return;
            _health.OnParried += HandleCounterChance;
            _health.OnCrouchDodged += HandleCounterChance;
            _health.OnDied += CloseCounter;
        }

        private void Start()
        {
            Bind(SaveService.Active);
            // A scene loaded without ApplySession still gets the pages of the running session.
            if (_service != null && _service.Session != null) _ledger.Reset(_service.Session);
        }

        private void OnDisable()
        {
            Bind(null);
            CloseCounter();
            if (_health == null) return;
            _health.OnParried -= HandleCounterChance;
            _health.OnCrouchDodged -= HandleCounterChance;
            _health.OnDied -= CloseCounter;
        }

        private void HandleCounterChance(HitInfo hit)
        {
            if (hit.Attack != null && SpecialMoveRules.OpensCounter(hit.Attack.height)) _counterTime = Time.time;
        }

        private void CloseCounter() => _counterTime = float.NegativeInfinity;

        private void Update()
        {
            if (!ReferenceEquals(_service, SaveService.Active)) Bind(SaveService.Active);
            if (_motor == null || _motor.FacingDirection == _lastFacing) return;
            _lastFacing = _motor.FacingDirection;
            _turnTime = Time.time;
        }

        public void UnlockPage(string pageId)
        {
            if (!string.IsNullOrEmpty(pageId)) _pages.Add(pageId);
        }

        public bool HasPage(string pageId) => _pages.Contains(pageId) || _ledger.Has(pageId);

        /// <summary>True once the page was picked up (start grants do not count).</summary>
        public bool HasCollected(string pageId) => _ledger.Has(pageId);

        /// <summary>A page pickup: unlocks the move and records it in the save. False if already held.</summary>
        public bool CollectPage(string pageId)
        {
            if (!_ledger.Collect(pageId)) return false;
            if (_service != null && _service.Session != null) _ledger.CaptureInto(_service.Session);
            return true;
        }

        private void Bind(SaveService service)
        {
            if (ReferenceEquals(_service, service)) return;

            if (!ReferenceEquals(_service, null))
            {
                _service.OnCapture -= _ledger.CaptureInto;
                _service.OnApply -= _ledger.Reset;
            }

            _service = service;
            if (ReferenceEquals(_service, null)) return;

            _service.OnCapture += _ledger.CaptureInto;
            _service.OnApply += _ledger.Reset;
        }

        public bool TryUseSpecial(float moveX, bool down)
        {
            if (_combo == null || _motor == null || _energy == null) return false;
            if (!_motor.IsGrounded) return false; // Hổ Dược Giản (air) is not in this build.

            // Hổ Phục comes first: S is usually still held after a crouch dodge. Locked or closed = normal input.
            SpecialMoveDef counter = FindMove(SpecialMoveInput.Counter);
            if (counter != null && counter.attack != null && HasPage(counter.unlockPageId)
                && SpecialMoveRules.IsCounterOpen(Time.time - _counterTime, counter.counterWindowFrames)
                && _energy.CanSpendSegments(counter.costSegments))
            {
                // L is often still held right after a parry; the counter drops the guard.
                if (_guard != null && _guard.IsGuarding) _guard.SetGuardInput(true, false);
                if (!_combo.TryPerformAttack(counter.attack)) return false;
                CloseCounter();
                Spend(counter);
                return true;
            }

            int facing = _motor.FacingDirection;
            // A turn that PlayerController made this frame may not be recorded by Update yet.
            float sinceTurn = facing != _lastFacing ? 0f : Time.time - _turnTime;
            SpecialMoveInput input = SpecialMoveRules.ResolveInput(moveX, down, facing, sinceTurn, turnGraceSeconds);

            SpecialMoveDef move = FindMove(input);
            // Directions with no move at all (e.g. walking forward) fall back to plain I.
            if (move == null && SpecialMoveRules.FallsBackToNeutral(input)) move = FindMove(SpecialMoveInput.Neutral);
            if (move == null || move.attack == null) return false;

            SpecialMoveCheck check = SpecialMoveRules.Check(
                move.requiresUnlock, HasPage(move.unlockPageId), _energy.CanSpendSegments(move.costSegments));
            if (check == SpecialMoveCheck.Locked) return false; // GDD v2 §7.2: nothing happens
            if (check == SpecialMoveCheck.NotEnoughEnergy)
            {
                M0DebugState.PushFrameLog($"[Chiêu] Không đủ nội khí cho {move.displayName}");
                return false;
            }

            if (!_combo.TryPerformAttack(move.attack)) return false;

            // Lùi + I: face the enemy again instead of the retreat direction.
            if (move.input == SpecialMoveInput.Back && input == SpecialMoveInput.Back && moveX * facing > 0f)
            {
                _motor.SetFacingDirection(-facing);
            }

            if (move.lungeSpeed > 0f) _motor.ApplyKnockback(_motor.FacingDirection * move.lungeSpeed);

            Spend(move);
            return true;
        }

        private void Spend(SpecialMoveDef move)
        {
            _energy.TrySpendSegments(move.costSegments);
            M0DebugState.LastAttackSummary = $"CHIÊU: {move.displayName}";
            M0DebugState.PushFrameLog($"[Chiêu] {move.displayName} (-{move.costSegments} vạch)");
        }

        private SpecialMoveDef FindMove(SpecialMoveInput input)
        {
            if (moves == null) return null;
            for (int i = 0; i < moves.Length; i++)
            {
                if (moves[i] != null && moves[i].input == input) return moves[i];
            }
            return null;
        }
    }
}
