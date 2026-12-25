using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Lam secretly copies trang_3 (GDD v2 §14.2). Held through her SpecialMoveRunner, which has no moves, so the page
    /// goes into the save for Truong, who finds the copy at the end of the flashback (docs/02 §7).
    /// </summary>
    public class PageCopySpot : FlashbackActivity
    {
        private const string PageId = "trang_3";

        [SerializeField] private Transform progressBar;

        private float _heldSeconds;
        private bool _copied;
        private float _barWidth;

        public override FlashbackStep Step => FlashbackStep.CopyPage;
        public override bool IsRunning => false;

        protected override string Prompt => _copied ? string.Empty : FlashbackText.CopyPrompt;
        protected override string Status => string.Empty;

        public void Configure(Transform bar) => progressBar = bar;

        protected override void Awake()
        {
            base.Awake();
            if (progressBar == null) return;
            _barWidth = progressBar.localScale.x;
            ShowProgress();
        }

        protected override void Tick()
        {
            if (_copied || !InZone || !GuardHeld) return;

            _heldSeconds += Time.deltaTime;
            ShowProgress();
            if (_heldSeconds < Config.copySeconds) return;

            _copied = true;
            // False when an earlier play-through already has the page: the step still counts.
            if (Player.TryGetComponent(out SpecialMoveRunner pages)) pages.CollectPage(PageId);
            Finish(FlashbackText.CopyDone);
        }

        protected override void Cancel() { } // a half-copied page stays half copied

        private void ShowProgress()
        {
            if (progressBar == null) return;
            Vector3 scale = progressBar.localScale;
            scale.x = _barWidth * Mathf.Clamp01(_heldSeconds / Config.copySeconds);
            progressBar.localScale = scale;
        }
    }
}
