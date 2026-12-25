using System;

namespace HacHo
{
    /// <summary>
    /// Short grip over the ball: a grip phase, then one arrow. Uses only GrappleCalculator, never
    /// GrappleSystem, so it awards no Tam and no inner energy.
    /// </summary>
    public sealed class MudBallTussle
    {
        private float _timer;
        private bool _armed;

        public bool PlayerInitiated { get; }
        /// <summary>0 or 1.</summary>
        public int VillagerIndex { get; }
        public GrappleDirection Prompt { get; }
        public float WindowSeconds { get; }
        public bool ArrowShown { get; private set; }
        public bool IsResolved { get; private set; }
        public bool PlayerWon { get; private set; }
        // TODO(thiết kế): mashing J during the grip has no effect on the result, only the arrow decides.
        public int MashCount { get; private set; }

        public GrappleDirection Required => GrappleCalculator.GetRequiredInputDirection(Prompt, PlayerInitiated);
        public float RemainingSeconds => Math.Max(0f, _timer);

        public MudBallTussle(bool playerInitiated, int villagerIndex, GrappleDirection prompt,
            float gripSeconds, float windowSeconds)
        {
            PlayerInitiated = playerInitiated;
            VillagerIndex = villagerIndex;
            Prompt = prompt;
            WindowSeconds = windowSeconds;
            _timer = gripSeconds;
        }

        /// <summary>
        /// Only a fresh direction counts: a key already held when the arrow appears is ignored
        /// until it is released.
        /// </summary>
        public void Step(float dt, GrappleDirection held, bool mashPressed)
        {
            if (IsResolved) return;

            if (!ArrowShown)
            {
                if (mashPressed) MashCount++;
                _timer -= dt;
                if (_timer <= 0f)
                {
                    ArrowShown = true;
                    _timer = WindowSeconds;
                    _armed = held == GrappleDirection.None;
                }
                return;
            }

            if (held == GrappleDirection.None) _armed = true;
            else if (_armed)
            {
                Resolve(GrappleCalculator.IsDirectionMatch(Prompt, held, PlayerInitiated));
                return;
            }

            _timer -= dt;
            if (_timer <= 0f) Resolve(false);
        }

        private void Resolve(bool won)
        {
            IsResolved = true;
            PlayerWon = won;
        }
    }
}
