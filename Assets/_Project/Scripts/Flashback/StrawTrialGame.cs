using UnityEngine;

namespace HacHo
{
    /// <summary>The time trial at the pond edge. Before it starts the same dummies are for practice.</summary>
    public class StrawTrialGame : FlashbackActivity
    {
        [SerializeField] private StrawDummy2D[] dummies;

        private StrawTrial _trial;

        public override FlashbackStep Step => FlashbackStep.StrawTrial;
        public override bool IsRunning => _trial != null && _trial.State == StrawTrialState.Running;

        protected override string Prompt => string.Format(FlashbackText.TrialPrompt, Config.strawTrial.timeLimitSeconds);
        protected override string PromptDetail => FlashbackText.TrialTeach;
        protected override string Status => string.Format(FlashbackText.TrialStatus, _trial.CutCount, _trial.Total,
            Mathf.Ceil(_trial.RemainingSeconds));

        public void Configure(StrawDummy2D[] strawDummies) => dummies = strawDummies;

        protected override void Awake()
        {
            base.Awake();
            if (enabled) _trial = new StrawTrial(Config.strawTrial);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            foreach (StrawDummy2D dummy in dummies) dummy.OnCut += HandleCut;
        }

        protected override void OnDisable()
        {
            foreach (StrawDummy2D dummy in dummies)
            {
                if (dummy != null) dummy.OnCut -= HandleCut;
            }
            base.OnDisable();
        }

        private void Start()
        {
            foreach (StrawDummy2D dummy in dummies)
            {
                dummy.SetHealth(Config.strawTrial.dummyHealth);
                dummy.StandUpSeconds = Config.strawTrial.practiceStandUpSeconds;
            }
        }

        protected override void Tick()
        {
            if (!IsRunning)
            {
                if (InZone && GuardPressed) Begin();
                return;
            }

            _trial.Tick(Time.deltaTime);
            if (_trial.State == StrawTrialState.TimedOut) EndTrial(FlashbackText.TrialTimedOut);
        }

        private void Begin()
        {
            foreach (StrawDummy2D dummy in dummies)
            {
                dummy.StandUpSeconds = 0f;
                dummy.StandUp();
            }
            _trial.Start(dummies.Length);
        }

        private void HandleCut()
        {
            if (!IsRunning) return;
            float used = Config.strawTrial.timeLimitSeconds - _trial.RemainingSeconds;
            _trial.Cut();
            if (_trial.State == StrawTrialState.Won) EndTrial(string.Format(FlashbackText.TrialWon, used));
        }

        // TODO(thiết kế): running out of time also counts as played, so nobody is stuck in the flashback.
        private void EndTrial(string message)
        {
            BackToPractice();
            Finish(message);
        }

        protected override void Cancel()
        {
            if (!IsRunning) return;
            _trial.Cancel();
            BackToPractice();
        }

        private void BackToPractice()
        {
            foreach (StrawDummy2D dummy in dummies)
            {
                if (dummy != null) dummy.StandUpSeconds = Config.strawTrial.practiceStandUpSeconds;
            }
        }
    }
}
