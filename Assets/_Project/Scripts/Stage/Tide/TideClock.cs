using System;

namespace HacHo
{
    /// <summary>Pure tide cycle: low and high water take turns, and nothing moves while paused.</summary>
    public sealed class TideClock
    {
        private readonly TideSettings _settings;
        private float _elapsed;

        public TideClock(TideSettings settings) => _settings = settings;

        public TidePhase Phase { get; private set; } = TidePhase.Low;
        /// <summary>0 = lowest water, 1 = highest.</summary>
        public float Level { get; private set; }
        public float SecondsToChange => Math.Max(0f, _settings.switchSeconds - _elapsed);
        public bool IsWarning => SecondsToChange <= _settings.warnSeconds;

        public void Tick(float dt, bool paused)
        {
            if (paused || dt <= 0f) return;

            _elapsed += dt;
            if (_elapsed >= _settings.switchSeconds)
            {
                _elapsed = Math.Max(0f, _elapsed - _settings.switchSeconds);
                Phase = Phase == TidePhase.Low ? TidePhase.High : TidePhase.Low;
            }

            float step = dt / Math.Max(0.01f, _settings.moveSeconds);
            Level = Phase == TidePhase.High ? Math.Min(1f, Level + step) : Math.Max(0f, Level - step);
        }
    }
}
