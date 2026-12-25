namespace HacHo
{
    /// <summary>Keeps the boss from attacking right after a minion's attack (SPEC_M2 §2.3).</summary>
    public sealed class MinionAttackGate
    {
        private float _sinceMinionAttack = float.PositiveInfinity;

        public void Reset() => _sinceMinionAttack = float.PositiveInfinity;

        public void Tick(float deltaTime, bool minionAttacking)
        {
            if (minionAttacking) _sinceMinionAttack = 0f;
            else _sinceMinionAttack += deltaTime;
        }

        public bool CanBossAttack(float pauseSeconds) => _sinceMinionAttack >= pauseSeconds;
    }
}
