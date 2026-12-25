using UnityEngine;

namespace HacHo
{
    /// <summary>M3-02: the guided, slow keo vật thờ with an old wrestler in the sới vật.</summary>
    public class KeoVatTutorialRing : VillageRingBehaviour
    {
        [SerializeField] private FriendlyWrestler elder;
        [Tooltip("Long Sắp Ngã window used while the tutorial runs.")]
        [SerializeField] private DifficultyConfig slowTiming;

        private KeoVatTutorial _tutorial;
        private DifficultyConfig _previousTiming;
        private bool _timingSwapped;
        private bool _thrown;
        private float _lastPlayerX;
        private float _standUpTimer;

        public void Configure(FriendlyWrestler wrestler, DifficultyConfig timing)
        {
            elder = wrestler;
            slowTiming = timing;
        }

        protected override string EntryPrompt => "L: Keo vật thờ với ông đô (tạm)";

        protected override void Begin()
        {
            _tutorial = new KeoVatTutorial(Settings);
            _thrown = false;
            _standUpTimer = 0f;
            _lastPlayerX = PlayerPosition.x;
            elder.ResetStance();
            elder.OnThrown += HandleThrown;

            if (slowTiming != null)
            {
                _previousTiming = M0DebugState.ActiveDifficultyConfig;
                M0DebugState.ActiveDifficultyConfig = slowTiming;
                _timingSwapped = true;
            }
        }

        protected override void Tick(float dt)
        {
            float x = PlayerPosition.x;
            _tutorial.ReportSkipButton(GuardHeld, dt);
            _tutorial.ReportMoved(x - _lastPlayerX);
            _lastPlayerX = x;
            if (!PlayerMotor.IsGrounded) _tutorial.ReportJumped();
            _tutorial.ReportCrouch(PlayerMotor.IsCrouching, dt);

            bool wrestling = Grapple.IsGrappling && ReferenceEquals(Grapple.ActiveTarget, elder);
            if (wrestling)
            {
                _tutorial.ReportGrabbed();
                if (Grapple.Phase == GrapplePhase.SapNgaWindow) _tutorial.ReportDrum();
            }
            else if (!_thrown)
            {
                _tutorial.ReportGrappleLost();
            }

            if (_standUpTimer > 0f)
            {
                _standUpTimer -= dt;
                if (_standUpTimer <= 0f) Stop(restoreHealth: true);
                return;
            }

            elder.Available = _tutorial.Step >= KeoVatStep.Grab && !_tutorial.IsDone;
            if (!_tutorial.IsDone) return;

            // TODO(thiết kế): a skipped tutorial also counts as done.
            if (progress != null) progress.TryComplete(VillageQuestIds.KeoVatTho);
            if (_tutorial.WasSkipped) Stop(restoreHealth: true);
            else _standUpTimer = Settings.restSeconds;
        }

        protected override void End()
        {
            DropGrapple(elder);
            elder.OnThrown -= HandleThrown;
            elder.ResetStance();
            if (_timingSwapped) M0DebugState.ActiveDifficultyConfig = _previousTiming;
            _timingSwapped = false;
        }

        private void HandleThrown()
        {
            _thrown = true;
            _tutorial.ReportDrum();
            _tutorial.ReportThrow();
        }

        protected override void DrawRing()
        {
            MiniGameGui.Label(Screen.height * 0.18f, Prompt(), 26, DongHoPalette.VangHoaHoe);
            MiniGameGui.Label(Screen.height * 0.24f, "Giữ L để bỏ qua (tạm)", 16, DongHoPalette.TrangDiep);
        }

        private string Prompt()
        {
            switch (_tutorial.Step)
            {
                case KeoVatStep.Move: return "Ông đô: Đi vài bước cho nóng người. Bấm A hoặc D (tạm)";
                case KeoVatStep.Jump: return "Ông đô: Giờ nhảy lên. Bấm W hoặc Space (tạm)";
                case KeoVatStep.Crouch: return "Ông đô: Hạ thấp người xuống. Giữ S (tạm)";
                case KeoVatStep.Grab:
                    return Grapple.IsHoldingWeapon
                        ? "Ông đô: Vật thì phải tay không. Bấm Q cất binh khí (tạm)"
                        : "Ông đô: Lại sát ta rồi bấm K để vào thế (tạm)";
                case KeoVatStep.Drum: return "Ông đô: Bấm J mà ghì, và lắng nghe trống dồn (tạm)";
                case KeoVatStep.Arrow: return $"Trống dồn! Bấm {Grapple.RequiredDirection.ToVietnameseLabel()} (tạm)";
                default: return "Ông đô: Khá lắm. Keo vật thờ đã xong (tạm)";
            }
        }
    }
}
