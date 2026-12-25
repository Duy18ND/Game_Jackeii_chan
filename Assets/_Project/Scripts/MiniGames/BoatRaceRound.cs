using System;

namespace HacHo
{
    public enum BoatStroke
    {
        /// <summary>Same oar twice, a second stroke on one beat, stunned or over.</summary>
        None = 0,
        OffBeat = 1,
        OnBeat = 2
    }

    /// <summary>One sampan race: alternate A and D on the drum, duck the branches.</summary>
    public sealed class BoatRaceRound
    {
        private readonly BoatRaceSettings _settings;
        private readonly float _window;
        private int _lastSide;
        private int _lastBeat = -1;
        private float _nextBranch;
        private float _stun;

        public BoatRaceRound(BoatRaceSettings settings, float beatWindowSeconds)
        {
            _settings = settings ?? new BoatRaceSettings();
            _window = beatWindowSeconds;
            _nextBranch = _settings.firstBranchSeconds;
        }

        public float Elapsed { get; private set; }
        public float Distance { get; private set; }
        public int BranchesHit { get; private set; }
        public bool Won => Distance >= _settings.courseLength - 0.0001f;
        public bool IsOver => Won || Elapsed >= _settings.durationSeconds;
        public float TimeRemaining => Math.Max(0f, _settings.durationSeconds - Elapsed);
        public float DistanceRemaining => Math.Max(0f, _settings.courseLength - Distance);
        public bool IsStunned => _stun > 0f;
        public bool BranchWarning => !IsOver && _nextBranch - Elapsed <= _settings.branchWarnSeconds;

        public void Tick(float dt, bool ducking)
        {
            if (IsOver || dt <= 0f) return;

            Elapsed += dt;
            if (_stun > 0f) _stun -= dt;
            if (Elapsed < _nextBranch) return;

            _nextBranch += Math.Max(1f, _settings.branchIntervalSeconds);
            if (ducking) return;
            BranchesHit++;
            Distance = Math.Max(0f, Distance - _settings.branchLostDistance);
            _stun = _settings.branchStunSeconds;
        }

        /// <summary>side: -1 for A, +1 for D. Rowing while ducking is not possible.</summary>
        public BoatStroke Stroke(int side, bool ducking)
        {
            if (IsOver || IsStunned || ducking || side == 0 || side == _lastSide) return BoatStroke.None;
            _lastSide = side;

            float beatSeconds = Math.Max(0.1f, _settings.beatSeconds);
            int beat = (int)Math.Round(Elapsed / beatSeconds);
            // One stroke per beat, so hammering both keys does not row faster.
            if (beat == _lastBeat) return BoatStroke.None;
            _lastBeat = beat;

            bool onBeat = Math.Abs(Elapsed - beat * beatSeconds) <= _window;
            Distance += onBeat ? _settings.onBeatDistance : _settings.offBeatDistance;
            return onBeat ? BoatStroke.OnBeat : BoatStroke.OffBeat;
        }
    }
}
