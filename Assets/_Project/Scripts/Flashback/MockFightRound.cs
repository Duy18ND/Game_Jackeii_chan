namespace HacHo
{
    /// <summary>
    /// Score of the stick game. Only touches count: nobody has HP here, nobody is hurt, and nothing reaches Tâm.
    /// </summary>
    public sealed class MockFightRound
    {
        private readonly MockFightSettings _settings;

        public MockFightRound(MockFightSettings settings) => _settings = settings;

        public MockFightState State { get; private set; } = MockFightState.Idle;
        public int ChildrenLeft { get; private set; }
        public int TouchesOnLam { get; private set; }
        public int TouchesLeftForLam => _settings.lamTouchLimit - TouchesOnLam;

        public void Start(int children)
        {
            ChildrenLeft = children;
            TouchesOnLam = 0;
            State = children > 0 ? MockFightState.Running : MockFightState.LamWon;
        }

        public void ChildSatDown()
        {
            if (State != MockFightState.Running) return;
            ChildrenLeft--;
            if (ChildrenLeft <= 0) State = MockFightState.LamWon;
        }

        public void LamTouched()
        {
            if (State != MockFightState.Running) return;
            TouchesOnLam++;
            if (TouchesOnLam >= _settings.lamTouchLimit) State = MockFightState.ChildrenWon;
        }

        public void Cancel()
        {
            if (State == MockFightState.Running) State = MockFightState.Idle;
        }
    }
}
