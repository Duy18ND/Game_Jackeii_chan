using System;

namespace HacHo
{
    /// <summary>
    /// Picks staff attacks in rounds (SPEC_M2 §2.2): the first three are quét, bổ, đâm lao; after that any attack
    /// except the one just used.
    /// </summary>
    public sealed class StaffAttackPicker
    {
        public const int KindCount = 3;

        private readonly Func<int, int> _randomBelow;
        private int _openingIndex;
        private int _last = -1;
        private int _usedThisRound;

        /// <param name="randomBelow">Returns a random integer from 0 to n - 1.</param>
        public StaffAttackPicker(Func<int, int> randomBelow)
        {
            _randomBelow = randomBelow ?? throw new ArgumentNullException(nameof(randomBelow));
        }

        public bool IsRoundComplete(int attacksPerRound) => _usedThisRound >= Math.Max(1, attacksPerRound);

        public StaffAttackKind Next()
        {
            int pick;
            if (_openingIndex < KindCount)
            {
                pick = _openingIndex++;
            }
            else
            {
                pick = _randomBelow(KindCount - 1);
                if (pick >= _last) pick++;
            }

            _last = pick;
            _usedThisRound++;
            return (StaffAttackKind)pick;
        }

        /// <summary>After the breath, or when a phase change cuts the round short.</summary>
        public void StartRound() => _usedThisRound = 0;

        /// <summary>New try at the fight: show the fixed opening round again.</summary>
        public void Reset()
        {
            _openingIndex = 0;
            _last = -1;
            _usedThisRound = 0;
        }
    }
}
