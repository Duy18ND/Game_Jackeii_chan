using UnityEngine;

namespace HacHo
{
    /// <summary>M5: đua thuyền nan (GDD v2 §14.3). Thin driver around BoatRaceRound.</summary>
    public class BoatRaceGame : MiniGameBehaviour
    {
        [SerializeField] private BoatRaceConfig config;
        [SerializeField] private MiniGameRewards rewards;
        [SerializeField] private Transform boat;
        [SerializeField] private Transform standPoint;
        [Tooltip("How far the boat visual travels over the whole course (units).")]
        [SerializeField, Min(0f)] private float visualTravel = 8f;

        private readonly BoatRaceSettings _fallback = new BoatRaceSettings();
        private BoatRaceRound _round;
        private MiniGameReward _reward;
        private AudioSource _audio;
        private AudioClip _drum;
        private Vector3 _boatHome;
        private int _heldSide;
        private int _lastDrumBeat;
        private int _branchesSeen;
        private float _hitFlash;
        private bool _finished;

        private BoatRaceSettings Settings => config != null ? config.settings : _fallback;

        protected override string EntryPrompt => MiniGameText.BoatEnter;

        public void Configure(BoatRaceConfig raceConfig, MiniGameRewards rewardStore, Transform boatVisual, Transform stand)
        {
            config = raceConfig;
            rewards = rewardStore;
            boat = boatVisual;
            standPoint = stand;
        }

        protected override void Begin()
        {
            _round = new BoatRaceRound(Settings, Settings.WindowFor(M0DebugState.CurrentDifficulty));
            _reward = default;
            _finished = false;
            _lastDrumBeat = 0;
            _branchesSeen = 0;
            _hitFlash = 0f;
            _heldSide = Side();
            if (boat != null) _boatHome = boat.localPosition;
            if (standPoint != null) PlacePlayer(standPoint.position, 1);
        }

        protected override void End()
        {
            if (boat != null && _round != null) boat.localPosition = _boatHome;
            if (_audio != null) _audio.Stop();
            _round = null;
        }

        private void OnDestroy()
        {
            if (_drum != null) Destroy(_drum);
        }

        private int Side()
        {
            float x = Move != null ? Move.ReadValue<Vector2>().x : 0f;
            return x > 0.5f ? 1 : x < -0.5f ? -1 : 0;
        }

        protected override void Tick()
        {
            if (_finished)
            {
                if (Pressed(Grab))
                {
                    End();
                    Begin();
                }
                else if (Pressed(Guard)) Leave();
                return;
            }

            bool ducking = Crouch != null && Crouch.IsPressed();
            _round.Tick(Time.deltaTime, ducking);

            int side = Side();
            if (side != 0 && side != _heldSide) _round.Stroke(side, ducking);
            _heldSide = side;

            if (_hitFlash > 0f) _hitFlash -= Time.deltaTime;
            if (_round.BranchesHit > _branchesSeen)
            {
                _branchesSeen = _round.BranchesHit;
                _hitFlash = 1f;
            }

            PlayDrum();
            if (boat != null)
            {
                float progress = Mathf.Clamp01(_round.Distance / Mathf.Max(1f, Settings.courseLength));
                boat.localPosition = _boatHome + new Vector3(progress * visualTravel, 0f, 0f);
            }

            if (!_round.IsOver) return;
            _finished = true;
            if (rewards != null) _reward = rewards.ClaimBoatRace(_round.Won, Settings);
        }

        private void PlayDrum()
        {
            int beat = Mathf.FloorToInt(_round.Elapsed / Mathf.Max(0.1f, Settings.beatSeconds));
            if (beat <= _lastDrumBeat) return;
            _lastDrumBeat = beat;

            if (_audio == null)
            {
                _audio = gameObject.AddComponent<AudioSource>();
                _audio.playOnAwake = false;
                _audio.spatialBlend = 0f;
            }
            if (_drum == null) _drum = CreateDrum();
            _audio.PlayOneShot(_drum, config != null ? config.drumVolume : 0.6f);
        }

        // Temporary synthesised thump until the rowing drum is recorded.
        private static AudioClip CreateDrum()
        {
            const int rate = 22050;
            var samples = new float[rate / 6];
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i / rate;
                samples[i] = Mathf.Sin(2f * Mathf.PI * 95f * t) * Mathf.Exp(-t * 28f);
            }
            AudioClip clip = AudioClip.Create("boat_drum", samples.Length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        protected override void DrawGame()
        {
            if (_round == null) return;
            float y = Screen.height * 0.3f;

            if (_finished)
            {
                MiniGameGui.Label(y, _round.Won ? MiniGameText.BoatWin : MiniGameText.BoatLoss, 36, DongHoPalette.VangHoaHoe);
                if (_round.Won)
                {
                    string reward = _reward.coins > 0 || _reward.qiPotions > 0
                        ? string.Format(MiniGameText.Coins, _reward.coins) + "   " +
                          string.Format(MiniGameText.QiPotions, _reward.qiPotions)
                        : MiniGameText.AlreadyRewarded;
                    MiniGameGui.Label(y + 60f, reward, 22, DongHoPalette.VangHoaHoe);
                }
                MiniGameGui.Label(y + 110f, MiniGameText.ReplayOrLeave, 20, DongHoPalette.TrangDiep);
                return;
            }

            MiniGameGui.Label(40f, string.Format(MiniGameText.BoatStatus, Mathf.CeilToInt(_round.DistanceRemaining),
                Mathf.CeilToInt(_round.TimeRemaining)), 24, DongHoPalette.TrangDiep);
            MiniGameGui.Label(Screen.height - 30f, MiniGameText.BoatHint, 18, DongHoPalette.TrangDiep);

            if (_round.BranchWarning) MiniGameGui.Label(y, MiniGameText.BoatBranch, 32, DongHoPalette.DoSon);
            else if (_hitFlash > 0f) MiniGameGui.Label(y, MiniGameText.BoatHit, 32, DongHoPalette.DoSon);

            // The beat is also shown, so the race works with sound off.
            float beatSeconds = Mathf.Max(0.1f, Settings.beatSeconds);
            if (_round.Elapsed % beatSeconds < 0.12f && _round.Elapsed >= beatSeconds)
            {
                MiniGameGui.Label(Screen.height * 0.6f, MiniGameText.BoatBeat, 30, DongHoPalette.VangHoaHoe);
            }
        }
    }
}
