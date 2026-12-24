using System.Collections.Generic;

namespace HacHo
{
    /// <summary>
    /// Scene-free state machine of a story sequence: fade in, wait, fade out, next panel.
    /// A short press advances when it is released; a long hold skips the whole sequence.
    /// Allocates nothing while ticking.
    /// </summary>
    public sealed class StorySequenceRunner
    {
        private IReadOnlyList<StoryPanelDef> _panels;
        private bool _allowSkip;
        private float _fadeSeconds;
        private float _skipHoldSeconds;
        private float _phaseTime;
        private float _heldTime;
        private bool _pressing;
        private bool _armed;

        public StoryPanelPhase Phase { get; private set; } = StoryPanelPhase.Idle;
        public int PanelIndex { get; private set; }
        public float Alpha { get; private set; }
        public bool WasSkipped { get; private set; }

        public bool IsRunning => Phase != StoryPanelPhase.Idle && Phase != StoryPanelPhase.Finished;

        /// <summary>0 to 1 while the skip button is being held.</summary>
        public float SkipProgress
        {
            get
            {
                if (!_allowSkip || !_pressing || _skipHoldSeconds <= 0f) return 0f;
                float ratio = _heldTime / _skipHoldSeconds;
                return ratio < 1f ? ratio : 1f;
            }
        }

        public void Start(IReadOnlyList<StoryPanelDef> panels, bool allowSkip, float fadeSeconds, float skipHoldSeconds)
        {
            _panels = panels;
            _allowSkip = allowSkip;
            _fadeSeconds = fadeSeconds;
            _skipHoldSeconds = skipHoldSeconds;
            _phaseTime = 0f;
            _heldTime = 0f;
            _pressing = false;
            _armed = false; // a button already held when the sequence starts must be released first
            PanelIndex = 0;
            Alpha = 0f;
            WasSkipped = false;
            Phase = panels != null && panels.Count > 0 ? StoryPanelPhase.FadeIn : StoryPanelPhase.Finished;
        }

        public void Tick(float deltaTime, bool advanceHeld)
        {
            if (!IsRunning) return;

            HandleInput(deltaTime, advanceHeld);
            _phaseTime += deltaTime;

            switch (Phase)
            {
                case StoryPanelPhase.FadeIn:
                    Alpha = _fadeSeconds > 0f ? _phaseTime / _fadeSeconds : 1f;
                    if (Alpha >= 1f)
                    {
                        Alpha = 1f;
                        Enter(StoryPanelPhase.Showing);
                    }
                    break;

                case StoryPanelPhase.FadeOut:
                    Alpha = _fadeSeconds > 0f ? 1f - _phaseTime / _fadeSeconds : 0f;
                    if (Alpha <= 0f)
                    {
                        Alpha = 0f;
                        if (WasSkipped || PanelIndex >= _panels.Count - 1)
                        {
                            Enter(StoryPanelPhase.Finished);
                        }
                        else
                        {
                            PanelIndex++;
                            Enter(StoryPanelPhase.FadeIn);
                        }
                    }
                    break;
            }
        }

        private void HandleInput(float deltaTime, bool advanceHeld)
        {
            if (!advanceHeld)
            {
                if (_pressing && Phase == StoryPanelPhase.Showing && _phaseTime >= _panels[PanelIndex].minHoldSeconds)
                {
                    Enter(StoryPanelPhase.FadeOut);
                }

                _pressing = false;
                _heldTime = 0f;
                _armed = true;
                return;
            }

            if (!_armed) return;

            if (_pressing) _heldTime += deltaTime;
            else _pressing = true;

            if (!_allowSkip || WasSkipped || _heldTime < _skipHoldSeconds) return;

            WasSkipped = true;
            float alpha = Alpha;
            Enter(StoryPanelPhase.FadeOut);
            _phaseTime = (1f - alpha) * _fadeSeconds; // continue from the current opacity
        }

        private void Enter(StoryPanelPhase phase)
        {
            Phase = phase;
            _phaseTime = 0f;
        }
    }
}
