using System;

namespace HacHo
{
    /// <summary>One entry of a fixed attack pattern.</summary>
    [Serializable]
    public struct AttackPatternStep
    {
        public AttackDef attack;
        /// <summary>The next step starts right after this one's recovery (no cooldown, cannot be skipped).</summary>
        public bool chainNext;
    }

    /// <summary>Pure cursor over a looping pattern; the fighter breathes each time the pattern wraps.</summary>
    public sealed class AttackPatternCursor
    {
        public int Index { get; private set; }

        public void Reset() => Index = 0;

        /// <summary>Moves on after a finished attack. Returns true when the pattern wrapped (time to breathe).</summary>
        public bool Advance(int length)
        {
            if (length <= 0) return false;
            Index++;
            if (Index < length) return false;
            Index = 0;
            return true;
        }

        /// <summary>After an interruption: skips the rest of the current chain. Returns true when the pattern wrapped.</summary>
        public bool SkipChain(AttackPatternStep[] steps)
        {
            if (steps == null || steps.Length == 0) return false;
            while (Index < steps.Length && steps[Index].chainNext)
            {
                if (Advance(steps.Length)) return true;
            }
            return Advance(steps.Length);
        }
    }
}
