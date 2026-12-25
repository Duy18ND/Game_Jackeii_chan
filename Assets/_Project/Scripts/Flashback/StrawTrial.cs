namespace HacHo
{
    /// <summary>Rules of the straw-dummy time trial: cut every dummy before the time runs out.</summary>
    public sealed class StrawTrial
    {
        private readonly StrawTrialSettings _settings;

        public StrawTrial(StrawTrialSettings settings) => _settings = settings;

        public StrawTrialState State { get; private set; } = StrawTrialState.Idle;
        public int Total { get; private set; }
        public int CutCount { get; private set; }
        public float RemainingSeconds { get; private set; }
        /// <summary>Fastest win so far, 0 when there is none.</summary>
        public float BestSeconds { get; private set; }

        public void Start(int dummyCount)
        {
            Total = dummyCount;
            CutCount = 0;
            RemainingSeconds = _settings.timeLimitSeconds;
            State = dummyCount > 0 ? StrawTrialState.Running : StrawTrialState.Won;
        }

        public void Tick(float dt)
        {
            if (State != StrawTrialState.Running) return;
            RemainingSeconds -= dt;
            if (RemainingSeconds > 0f) return;
            RemainingSeconds = 0f;
            State = StrawTrialState.TimedOut;
        }

        /// <summary>One more dummy is down.</summary>
        public void Cut()
        {
            if (State != StrawTrialState.Running) return;
            CutCount++;
            if (CutCount < Total) return;

            State = StrawTrialState.Won;
            float used = _settings.timeLimitSeconds - RemainingSeconds;
            if (BestSeconds <= 0f || used < BestSeconds) BestSeconds = used;
        }

        public void Cancel()
        {
            if (State == StrawTrialState.Running) State = StrawTrialState.Idle;
        }
    }
}
