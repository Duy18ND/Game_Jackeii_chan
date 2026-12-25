using System;

namespace HacHo
{
    /// <summary>
    /// Picks the next chain attack: the attacks of the phase in order once, then random with never more than two
    /// of a kind in a row, so a chain that can be parried always comes back soon.
    /// </summary>
    public sealed class ChainAttackPicker
    {
        private const int MaxInARow = 2;

        private readonly Func<int, int> _random;
        private int _kinds = 2;
        private int _shown;
        private int _last = -1;
        private int _inARow;

        /// <param name="random">Returns 0..n-1.</param>
        public ChainAttackPicker(Func<int, int> random)
        {
            _random = random;
        }

        /// <summary>Starts a phase: phase 2 adds the pull.</summary>
        public void Reset(bool withPull)
        {
            _kinds = withPull ? 3 : 2;
            _shown = 0;
            _last = -1;
            _inARow = 0;
        }

        public ChainAttackKind Next()
        {
            int next;
            if (_shown < _kinds) next = _shown++;
            else if (_inARow < MaxInARow) next = _random(_kinds);
            else next = (_last + 1 + _random(_kinds - 1)) % _kinds;

            _inARow = next == _last ? _inARow + 1 : 1;
            _last = next;
            return (ChainAttackKind)next;
        }
    }
}
