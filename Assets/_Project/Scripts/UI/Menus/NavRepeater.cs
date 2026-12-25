namespace HacHo
{
    /// <summary>Turns a held stick or key into single menu steps, repeating after a delay.</summary>
    public sealed class NavRepeater
    {
        private const float Threshold = 0.5f;
        // TODO(thiết kế): repeat timings are not in the design.
        private const float FirstDelay = 0.4f;
        private const float RepeatDelay = 0.12f;

        private int _held;
        private float _wait;

        public int Step(float axis, float deltaSeconds)
        {
            int direction = axis > Threshold ? 1 : axis < -Threshold ? -1 : 0;
            if (direction != _held)
            {
                _held = direction;
                _wait = FirstDelay;
                return direction;
            }

            if (direction == 0) return 0;

            _wait -= deltaSeconds;
            if (_wait > 0f) return 0;
            _wait = RepeatDelay;
            return direction;
        }
    }
}
