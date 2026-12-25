using UnityEngine;

namespace HacHo
{
    /// <summary>M2-07: three pots, four heard mo beats, strike on the silent fifth one.</summary>
    public class PotStrikeGame : MiniGameBehaviour
    {
        private enum Step { Swing, Darken, Beats, Feedback, Done }

        [SerializeField] private PotStrikeConfig config;
        [SerializeField] private MiniGameRewards rewards;
        [SerializeField] private MoBeatPlayer beatPlayer;
        [Tooltip("Pivot above the pot; rotated to make it sway.")]
        [SerializeField] private Transform potPivot;
        [SerializeField] private Transform standPoint;

        private readonly PotStrikeSettings _fallback = new PotStrikeSettings();
        private PotStrikeRound _round;
        private Step _step;
        private float _timer;
        private int _roundIndex;
        private int _broken;
        private MiniGameReward _reward;
        private double _lastDsp;
        private double _lastDspRealtime;

        private PotStrikeSettings Settings => config != null ? config.settings : _fallback;
        private int Rounds => Settings.beatIntervals.Length;

        protected override string EntryPrompt => MiniGameText.PotEnter;

        public void Configure(PotStrikeConfig strikeConfig, MiniGameRewards rewardStore, MoBeatPlayer player,
            Transform pot, Transform stand)
        {
            config = strikeConfig;
            rewards = rewardStore;
            beatPlayer = player;
            potPivot = pot;
            standPoint = stand;
        }

        protected override void Begin()
        {
            _roundIndex = 0;
            _broken = 0;
            _reward = default;
            _lastDsp = AudioSettings.dspTime;
            _lastDspRealtime = Time.realtimeSinceStartupAsDouble;
            if (standPoint != null) PlacePlayer(standPoint.position, 1);
            BeginRound();
        }

        protected override void End()
        {
            if (beatPlayer != null) beatPlayer.StopAll();
            _round = null;
            ShowPot(true);
        }

        private void BeginRound()
        {
            _round = null;
            _step = Step.Swing;
            _timer = 0f;
            ShowPot(true);
        }

        /// <summary>The audio clock only advances per audio buffer, so it is extrapolated between updates.</summary>
        private double DspNow()
        {
            double dsp = AudioSettings.dspTime;
            double realtime = Time.realtimeSinceStartupAsDouble;
            if (dsp != _lastDsp)
            {
                _lastDsp = dsp;
                _lastDspRealtime = realtime;
            }

            return _lastDsp + (realtime - _lastDspRealtime);
        }

        protected override void Tick()
        {
            double now = DspNow();
            _timer += Time.deltaTime;
            Sway();

            switch (_step)
            {
                case Step.Swing:
                    if (_timer >= Settings.swingSeconds) Advance(Step.Darken);
                    break;

                case Step.Darken:
                    if (_timer < Settings.darkenSeconds) break;
                    _round = new PotStrikeRound(now + Settings.firstBeatDelaySeconds,
                        Settings.beatIntervals[_roundIndex], Settings.WindowFor(M0DebugState.CurrentDifficulty),
                        Settings.lateGraceSeconds, Settings.heardBeats);
                    if (beatPlayer != null) beatPlayer.Schedule(_round, config != null ? config.beatVolume : 0.8f);
                    Advance(Step.Beats);
                    break;

                case Step.Beats:
                    // TODO(thiết kế): output latency of the device is not compensated (check WebGL).
                    bool judged = Pressed(Attack) && _round.Press(now);
                    if (judged || _round.Expire(now)) Judge();
                    break;

                case Step.Feedback:
                    if (_timer < Settings.feedbackSeconds) break;
                    _roundIndex++;
                    if (_roundIndex < Rounds) BeginRound();
                    else Finish();
                    break;

                case Step.Done:
                    if (Pressed(Grab)) Begin();
                    else if (Pressed(Guard)) Leave();
                    break;
            }
        }

        private void Advance(Step step)
        {
            _step = step;
            _timer = 0f;
        }

        private void Judge()
        {
            if (_round.Judgement == PotStrikeJudgement.Hit)
            {
                _broken++;
                ShowPot(false);
            }

            Advance(Step.Feedback);
        }

        private void Finish()
        {
            if (rewards != null) _reward = rewards.ClaimPots(_broken, Settings);
            Advance(Step.Done);
        }

        private void Sway()
        {
            if (potPivot == null) return;
            // The pot keeps swaying until the screen is dark.
            float angle = _step == Step.Swing || _step == Step.Darken ? Mathf.Sin(Time.time * 3f) * 18f : 0f;
            potPivot.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void ShowPot(bool show)
        {
            if (potPivot != null && potPivot.gameObject.activeSelf != show) potPivot.gameObject.SetActive(show);
        }

        private float Darkness()
        {
            if (_step == Step.Darken) return Mathf.Clamp01(_timer / Mathf.Max(0.01f, Settings.darkenSeconds));
            return _step == Step.Beats ? 1f : 0f;
        }

        protected override void DrawGame()
        {
            float darkness = Darkness();
            if (darkness > 0f)
            {
                MiniGameGui.Fill(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0f, 0f, 0f, darkness * 0.97f));
            }

            float y = Screen.height * 0.3f;
            if (_step == Step.Done)
            {
                MiniGameGui.Label(y, string.Format(MiniGameText.PotTotal, _broken, Rounds), 36, DongHoPalette.VangHoaHoe);
                string reward = _reward.coins > 0 ? string.Format(MiniGameText.Coins, _reward.coins)
                    : _broken > 0 ? MiniGameText.AlreadyRewarded : string.Empty;
                MiniGameGui.Label(y + 60f, reward, 22, DongHoPalette.VangHoaHoe);
                MiniGameGui.Label(y + 110f, MiniGameText.ReplayOrLeave, 20, DongHoPalette.TrangDiep);
                return;
            }

            MiniGameGui.Label(40f, string.Format(MiniGameText.PotTitle, _roundIndex + 1, Rounds), 24,
                DongHoPalette.TrangDiep);
            if (_step == Step.Feedback) MiniGameGui.Label(y, Feedback(), 36, DongHoPalette.VangHoaHoe);
            else MiniGameGui.Label(y, _step == Step.Swing ? MiniGameText.PotWatch : MiniGameText.PotBlind, 24,
                DongHoPalette.TrangDiep);

            if (_step == Step.Beats) DrawBeatIcon();
        }

        // One flash per heard beat, so the game is playable with sound off.
        private void DrawBeatIcon()
        {
            double now = DspNow();
            for (int i = 0; i < _round.HeardBeats; i++)
            {
                double since = now - _round.BeatTime(i);
                if (since < 0d || since > Settings.beatIconSeconds) continue;

                const float size = 110f;
                MiniGameGui.Fill(new Rect((Screen.width - size) * 0.5f, Screen.height * 0.5f - size * 0.5f, size, size),
                    DongHoPalette.VangHoaHoe);
                MiniGameGui.Label(Screen.height * 0.5f, MiniGameText.PotBeat, 30, DongHoPalette.DenThan);
                return;
            }
        }

        private string Feedback()
        {
            if (_round == null) return string.Empty;
            switch (_round.Judgement)
            {
                case PotStrikeJudgement.Hit: return MiniGameText.PotHit;
                case PotStrikeJudgement.Early: return MiniGameText.PotEarly;
                case PotStrikeJudgement.Late: return MiniGameText.PotLate;
                default: return MiniGameText.PotNoPress;
            }
        }
    }
}
