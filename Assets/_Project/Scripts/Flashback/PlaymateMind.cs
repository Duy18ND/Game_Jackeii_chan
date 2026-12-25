namespace HacHo
{
    /// <summary>Behaviour of one child in the stick game: walk up, raise the stick, tap, rest.</summary>
    public sealed class PlaymateMind
    {
        private readonly MockFightSettings _settings;
        private float _timer;

        public PlaymateMind(MockFightSettings settings) => _settings = settings;

        public PlaymateState State { get; private set; } = PlaymateState.Idle;
        public int Touches { get; private set; }
        public bool IsStriking => State == PlaymateState.Raise || State == PlaymateState.Swing;
        public bool CanBeTouched => State != PlaymateState.Idle && State != PlaymateState.Touched && State != PlaymateState.SatDown;

        public void Begin(float delaySeconds)
        {
            Touches = 0;
            Enter(PlaymateState.Rest, delaySeconds);
        }

        public void Stop() => Enter(PlaymateState.Idle, 0f);

        /// <param name="mayStrike">False while another child has its stick up.</param>
        public PlaymateState Tick(float dt, float distance, bool mayStrike)
        {
            if (State == PlaymateState.Idle || State == PlaymateState.SatDown) return State;
            if (State == PlaymateState.Approach)
            {
                if (mayStrike && distance <= _settings.strikeRange) Enter(PlaymateState.Raise, _settings.raiseSeconds);
                return State;
            }

            _timer -= dt;
            if (_timer > 0f) return State;

            switch (State)
            {
                case PlaymateState.Raise: Enter(PlaymateState.Swing, _settings.swingSeconds); break;
                case PlaymateState.Swing: Enter(PlaymateState.Rest, _settings.restSeconds); break;
                default: Enter(PlaymateState.Approach, 0f); break;
            }
            return State;
        }

        /// <summary>Lam's wooden sword touched this child. True when that was the last touch and the child sits down.</summary>
        public bool Touch()
        {
            if (!CanBeTouched) return false;
            Touches++;
            bool isOut = Touches >= _settings.touchesPerChild;
            Enter(isOut ? PlaymateState.SatDown : PlaymateState.Touched, _settings.touchedSeconds);
            return isOut;
        }

        /// <summary>The stick was parried.</summary>
        public void Interrupt()
        {
            if (CanBeTouched) Enter(PlaymateState.Touched, _settings.touchedSeconds);
        }

        private void Enter(PlaymateState state, float seconds)
        {
            State = state;
            _timer = seconds;
        }
    }
}
