using System;

namespace HacHo
{
    /// <summary>
    /// Thế gauge and phases of the duel (docs/04 §5). Thế replaces HP: at 0 Lam staggers and can be thrown; she is
    /// never knocked out.
    /// </summary>
    public sealed class LamDuelProgress
    {
        private readonly int _maxStance;
        private readonly float _phaseOneSeconds;
        private float _phaseTime;

        public LamDuelProgress(int maxStance, float phaseOneSeconds)
        {
            _maxStance = Math.Max(1, maxStance);
            _phaseOneSeconds = phaseOneSeconds;
            ResetFight();
        }

        public int Stance { get; private set; }
        public int Phase { get; private set; }
        public float StanceRatio => (float)Stance / _maxStance;
        /// <summary>60 seconds without a stagger.</summary>
        public bool PhaseOneTimedOut => Phase == 1 && _phaseTime >= _phaseOneSeconds;

        public void ResetFight()
        {
            Phase = 1;
            RestartPhase();
        }

        /// <summary>Truong ran out of HP: the same phase again, Thế full.</summary>
        public void RestartPhase()
        {
            Stance = _maxStance;
            _phaseTime = 0f;
        }

        public void Tick(float dt) => _phaseTime += dt;

        /// <summary>True when this hit takes the last of her Thế.</summary>
        public bool LoseStance(int amount)
        {
            if (Stance <= 0 || amount <= 0) return false;
            Stance = Math.Max(0, Stance - amount);
            return Stance == 0;
        }

        /// <summary>The 60 seconds are over. Thế stays as it is.</summary>
        public void EnterPhaseTwo() => Phase = 2;

        /// <summary>
        /// The stagger ended and Truong did not throw her: phase 2 from now on.
        /// TODO(thiết kế): the design does not say what Thế does next; it refills so that she can stagger again.
        /// </summary>
        public void SurviveStagger()
        {
            Phase = 2;
            Stance = _maxStance;
        }
    }
}
