using System;

namespace HacHo
{
    /// <summary>
    /// Pure state of the fight (Design/docs/04 §5): the Vững gauge, the phase, and the time left to throw him.
    /// HP itself stays in HealthComponent; it only ever drops in phase 2 and is kept when he goes back to phase 1.
    /// </summary>
    public sealed class LaoCaKheoFight
    {
        private readonly float _maxBalance;
        private readonly float _recoveredBalance;
        private readonly float _offBalanceSeconds;
        private float _phaseStartBalance;

        public LaoCaKheoFight(float maxBalance, float recoveredBalance, float offBalanceSeconds, int maxHealth)
        {
            _maxBalance = maxBalance;
            _recoveredBalance = recoveredBalance;
            _offBalanceSeconds = offBalanceSeconds;
            EnterStilts(maxBalance, maxHealth);
        }

        public LaoCaKheoStage Stage { get; private set; }
        public float Balance { get; private set; }
        public float BalanceNormalized => _maxBalance > 0f ? Balance / _maxBalance : 0f;
        /// <summary>HP when the current phase began. In phase 1 this is also his current HP.</summary>
        public int PhaseStartHealth { get; private set; }
        public float OffBalanceSecondsLeft { get; private set; }
        public bool HasRegainedFooting => Stage == LaoCaKheoStage.OffBalance && OffBalanceSecondsLeft <= 0f;

        /// <summary>A Low hit on the stilts. True when it empties the gauge and phase 2 begins.</summary>
        public bool HitStilts(float amount, int health)
        {
            if (Stage != LaoCaKheoStage.OnStilts) return false;
            Balance = Math.Max(0f, Balance - Math.Max(0f, amount));
            if (Balance > 0f) return false;

            Stage = LaoCaKheoStage.OffBalance;
            PhaseStartHealth = health;
            OffBalanceSecondsLeft = _offBalanceSeconds;
            return true;
        }

        public void Tick(float dt)
        {
            if (Stage == LaoCaKheoStage.OffBalance) OffBalanceSecondsLeft = Math.Max(0f, OffBalanceSecondsLeft - dt);
        }

        /// <summary>Not thrown in time: phase 1 again with Vững 50.</summary>
        public void RegainFooting(int health) => EnterStilts(_recoveredBalance, health);

        /// <summary>Truong died: the current phase starts over. Set HP to PhaseStartHealth afterwards.</summary>
        public void RestartPhase()
        {
            if (Stage == LaoCaKheoStage.OffBalance) OffBalanceSecondsLeft = _offBalanceSeconds;
            else Balance = _phaseStartBalance;
        }

        private void EnterStilts(float balance, int health)
        {
            Stage = LaoCaKheoStage.OnStilts;
            Balance = _phaseStartBalance = balance;
            PhaseStartHealth = health;
            OffBalanceSecondsLeft = 0f;
        }
    }
}
