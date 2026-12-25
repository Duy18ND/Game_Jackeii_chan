namespace HacHo
{
    /// <summary>One pot: beat times on the audio clock and the judgement of the first press.</summary>
    public sealed class PotStrikeRound
    {
        // Absorbs floating point error so a press exactly on the window edge counts.
        private const double Epsilon = 1e-6;

        public double FirstBeatTime { get; }
        public double IntervalSeconds { get; }
        public double WindowSeconds { get; }
        public double LateGraceSeconds { get; }
        public int HeardBeats { get; }
        public PotStrikeJudgement Judgement { get; private set; } = PotStrikeJudgement.Pending;

        /// <summary>The silent beat.</summary>
        public double TargetTime => BeatTime(HeardBeats);

        public bool IsJudged => Judgement != PotStrikeJudgement.Pending;

        public PotStrikeRound(double firstBeatTime, double intervalSeconds, double windowSeconds,
            double lateGraceSeconds, int heardBeats = 4)
        {
            FirstBeatTime = firstBeatTime;
            IntervalSeconds = intervalSeconds;
            WindowSeconds = windowSeconds;
            LateGraceSeconds = lateGraceSeconds;
            HeardBeats = heardBeats < 1 ? 1 : heardBeats;
        }

        public double BeatTime(int index) => FirstBeatTime + index * IntervalSeconds;

        /// <summary>
        /// Only the first press after the last heard beat counts; earlier presses are ignored.
        /// </summary>
        /// <returns>True when this press decided the round.</returns>
        public bool Press(double time)
        {
            if (IsJudged || time < BeatTime(HeardBeats - 1)) return false;

            double offset = time - TargetTime;
            if (offset < -WindowSeconds - Epsilon) Judgement = PotStrikeJudgement.Early;
            else if (offset > WindowSeconds + Epsilon) Judgement = PotStrikeJudgement.Late;
            else Judgement = PotStrikeJudgement.Hit;
            return true;
        }

        /// <returns>True when the round just ran out without a press.</returns>
        public bool Expire(double now)
        {
            if (IsJudged || now <= TargetTime + WindowSeconds + LateGraceSeconds) return false;
            Judgement = PotStrikeJudgement.NoPress;
            return true;
        }
    }
}
