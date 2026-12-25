using System;

namespace HacHo
{
    /// <summary>Phase 2 order: each move once, then any move except the one just used.</summary>
    public sealed class LamMovePicker
    {
        public const int KindCount = 4;

        private readonly Func<int, int> _randomBelow;
        private int _openingIndex;
        private int _last = -1;

        /// <param name="randomBelow">Returns a random integer from 0 to n - 1.</param>
        public LamMovePicker(Func<int, int> randomBelow)
        {
            _randomBelow = randomBelow ?? throw new ArgumentNullException(nameof(randomBelow));
        }

        public LamMoveKind Next()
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
            return (LamMoveKind)pick;
        }

        public void Reset()
        {
            _openingIndex = 0;
            _last = -1;
        }
    }
}
