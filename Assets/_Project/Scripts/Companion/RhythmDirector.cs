namespace HacHo
{
    /// <summary>
    /// Chú Kép picks the rhythm himself (Đề xuất §13): a wrestler in the fight -> dồn, any other fight -> hội,
    /// right after a fight -> lắng once. Silent otherwise, so standing around cannot farm Nội khí.
    /// </summary>
    public sealed class RhythmDirector
    {
        private readonly CompanionSettings _settings;
        private bool _foughtSinceRest;
        private float _elapsed;

        public RhythmDirector(CompanionSettings settings) => _settings = settings ?? new CompanionSettings();

        public DrumRhythm Current { get; private set; }
        public float SilencedSeconds { get; private set; }

        public float AttackSpeedMultiplier => Current == DrumRhythm.Hoi ? _settings.hoiAttackSpeed : 1f;
        public float GrappleAdvantageMultiplier => Current == DrumRhythm.Don ? _settings.donGrappleAdvantage : 1f;
        public float SapNgaBonusSeconds => Current == DrumRhythm.Don ? _settings.donSapNgaBonusSeconds : 0f;

        public DrumRhythm Tick(float dt, int enemyCount, bool wrestlerPresent)
        {
            if (enemyCount > 0) _foughtSinceRest = true;

            if (SilencedSeconds > 0f)
            {
                SilencedSeconds -= dt;
                Current = DrumRhythm.None;
                return Current;
            }

            _elapsed += dt;

            if (enemyCount > 0)
            {
                DrumRhythm wanted = wrestlerPresent ? DrumRhythm.Don : DrumRhythm.Hoi;
                bool fighting = Current == DrumRhythm.Hoi || Current == DrumRhythm.Don;
                if (!fighting || (Current != wanted && _elapsed >= _settings.minSwitchSeconds)) Play(wanted);
                else if (_elapsed >= Duration(Current)) Play(wanted);
            }
            else if (_foughtSinceRest)
            {
                _foughtSinceRest = false;
                Play(DrumRhythm.Lang);
            }
            else if (Current != DrumRhythm.None && (Current != DrumRhythm.Lang || _elapsed >= Duration(Current)))
            {
                Current = DrumRhythm.None;
            }

            return Current;
        }

        /// <summary>An enemy hit Chú Kép: the drum stops for a while.</summary>
        public void Interrupt()
        {
            SilencedSeconds = _settings.interruptSeconds;
            Current = DrumRhythm.None;
        }

        public void Reset()
        {
            Current = DrumRhythm.None;
            SilencedSeconds = 0f;
            _elapsed = 0f;
            _foughtSinceRest = false;
        }

        private void Play(DrumRhythm rhythm)
        {
            Current = rhythm;
            _elapsed = 0f;
        }

        private float Duration(DrumRhythm rhythm)
        {
            switch (rhythm)
            {
                case DrumRhythm.Hoi: return _settings.hoiSeconds;
                case DrumRhythm.Don: return _settings.donSeconds;
                default: return _settings.langSeconds;
            }
        }
    }
}
