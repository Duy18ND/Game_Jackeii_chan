namespace HacHo
{
    /// <summary>
    /// Timing of a cut to black between two areas (plain C#, EditMode-testable): fade out, hold black, swap the
    /// area, fade in. A new request during a cut only changes the area it ends on.
    /// </summary>
    public class AreaCutSequence
    {
        public enum Phase { Idle, FadingOut, Holding, FadingIn }

        private readonly float _out, _hold, _in;
        private float _t;
        private bool _swapAgain;

        public Phase Current { get; private set; } = Phase.Idle;
        public int PendingArea { get; private set; } = -1;

        /// <summary>0 = clear, 1 = black.</summary>
        public float Darkness { get; private set; }

        public AreaCutSequence(float fadeOutSeconds, float holdSeconds, float fadeInSeconds)
        {
            _out = fadeOutSeconds > 0f ? fadeOutSeconds : 0f;
            _hold = holdSeconds > 0f ? holdSeconds : 0f;
            _in = fadeInSeconds > 0f ? fadeInSeconds : 0f;
        }

        public bool IsRunning => Current != Phase.Idle;

        public void Request(int area)
        {
            PendingArea = area;
            // The swap already happened when the hold started: show the new area on the next tick.
            if (Current == Phase.Holding) _swapAgain = true;
            if (Current == Phase.Idle || Current == Phase.FadingIn)
            {
                // From a fade-in, go dark again from where it is (no jump in brightness).
                _t = _out * Darkness;
                Current = Phase.FadingOut;
            }
        }

        /// <summary>Advances by dt. Returns the area to show now (once, while fully black), or -1.</summary>
        public int Tick(float dt)
        {
            int swap = -1;
            switch (Current)
            {
                case Phase.FadingOut:
                    _t += dt;
                    Darkness = _out > 0f ? Clamp01(_t / _out) : 1f;
                    if (Darkness >= 1f)
                    {
                        Current = Phase.Holding;
                        _t = 0f;
                        _swapAgain = false;
                        swap = PendingArea;
                    }
                    break;
                case Phase.Holding:
                    _t += dt;
                    Darkness = 1f;
                    if (_swapAgain)
                    {
                        _swapAgain = false;
                        swap = PendingArea;
                    }
                    if (_t >= _hold)
                    {
                        Current = Phase.FadingIn;
                        _t = 0f;
                    }
                    break;
                case Phase.FadingIn:
                    _t += dt;
                    Darkness = _in > 0f ? 1f - Clamp01(_t / _in) : 0f;
                    if (Darkness <= 0f)
                    {
                        Current = Phase.Idle;
                        PendingArea = -1;
                    }
                    break;
            }

            return swap;
        }

        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    }
}
