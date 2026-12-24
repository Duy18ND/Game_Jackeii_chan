using System;

namespace HacHo
{
    /// <summary>Pure hit counter of a breakable prop.</summary>
    public struct BreakableState
    {
        private int _remaining;

        public BreakableState(int hitPoints)
        {
            _remaining = Math.Max(1, hitPoints);
        }

        public int Remaining => _remaining;
        public bool IsBroken => _remaining <= 0;

        /// <summary>Returns true only for the hit that breaks the prop.</summary>
        public bool RegisterHit(int weight)
        {
            if (IsBroken) return false;
            _remaining = Math.Max(0, _remaining - Math.Max(1, weight));
            return IsBroken;
        }
    }
}
