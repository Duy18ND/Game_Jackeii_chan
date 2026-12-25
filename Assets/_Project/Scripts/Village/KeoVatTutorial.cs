using System;

namespace HacHo
{
    /// <summary>
    /// Step rules of the opening keo vật thờ. A report only counts while its own step is current,
    /// so the player cannot run ahead of the prompts.
    /// </summary>
    public sealed class KeoVatTutorial
    {
        private readonly VillageSettings _settings;
        private float _moved;
        private float _crouched;
        private float _skipHeld;
        private bool _skipArmed;

        public KeoVatTutorial(VillageSettings settings)
        {
            _settings = settings ?? new VillageSettings();
        }

        public KeoVatStep Step { get; private set; } = KeoVatStep.Move;
        public bool IsDone => Step == KeoVatStep.Done;
        public bool WasSkipped { get; private set; }

        public void ReportMoved(float distance)
        {
            if (Step != KeoVatStep.Move) return;
            _moved += Math.Abs(distance);
            if (_moved >= _settings.tutorialMoveDistance) Step = KeoVatStep.Jump;
        }

        public void ReportJumped()
        {
            if (Step == KeoVatStep.Jump) Step = KeoVatStep.Crouch;
        }

        public void ReportCrouch(bool crouching, float dt)
        {
            if (Step != KeoVatStep.Crouch) return;
            _crouched = crouching ? _crouched + dt : 0f;
            if (_crouched >= _settings.tutorialCrouchSeconds) Step = KeoVatStep.Grab;
        }

        public void ReportGrabbed()
        {
            if (Step == KeoVatStep.Grab) Step = KeoVatStep.Drum;
        }

        public void ReportDrum()
        {
            if (Step == KeoVatStep.Drum) Step = KeoVatStep.Arrow;
        }

        public void ReportThrow()
        {
            if (Step == KeoVatStep.Arrow) Step = KeoVatStep.Done;
        }

        /// <summary>The grapple ended without a throw: go back to the K step.</summary>
        public void ReportGrappleLost()
        {
            if (Step == KeoVatStep.Drum || Step == KeoVatStep.Arrow) Step = KeoVatStep.Grab;
        }

        /// <summary>Skips when the button is held long enough. The press that opened the ring does not count.</summary>
        public void ReportSkipButton(bool held, float dt)
        {
            if (IsDone) return;
            if (!held)
            {
                _skipArmed = true;
                _skipHeld = 0f;
                return;
            }

            if (!_skipArmed) return;
            _skipHeld += dt;
            if (_skipHeld < _settings.tutorialSkipHoldSeconds) return;
            WasSkipped = true;
            Step = KeoVatStep.Done;
        }
    }
}
