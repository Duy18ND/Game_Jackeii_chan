using System;

namespace HacHo
{
    /// <summary>Phase 2 summons (SPEC_M2 §2.3): a wave at once, then one per interval, never above the cap.</summary>
    public sealed class MinionWaveTimer
    {
        private float _remaining;

        /// <summary>The next Tick calls a wave.</summary>
        public void Restart() => _remaining = 0f;

        /// <summary>Returns how many minions to spawn now. A wave that finds the cap full is skipped, not delayed.</summary>
        public int Tick(float deltaTime, int present, float intervalSeconds, int perWave, int cap)
        {
            _remaining -= deltaTime;
            if (_remaining > 0f) return 0;

            _remaining = Math.Max(0.1f, intervalSeconds);
            return Math.Max(0, Math.Min(perWave, cap - present));
        }
    }
}
