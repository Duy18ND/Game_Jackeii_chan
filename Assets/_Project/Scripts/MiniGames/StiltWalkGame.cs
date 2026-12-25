using UnityEngine;

namespace HacHo
{
    /// <summary>M5: đi cà kheo (GDD v2 §14.3). Thin driver around StiltWalkRound.</summary>
    public class StiltWalkGame : MiniGameBehaviour
    {
        [SerializeField] private StiltWalkConfig config;
        [SerializeField] private MiniGameRewards rewards;
        [Tooltip("Stilt walker stand-in; rotated by the tilt and moved along the beach.")]
        [SerializeField] private Transform walker;
        [SerializeField] private Transform standPoint;
        [SerializeField, Min(0f)] private float visualTravel = 8f;
        [SerializeField, Min(0f)] private float maxTiltDegrees = 35f;

        private readonly StiltWalkSettings _fallback = new StiltWalkSettings();
        private StiltWalkRound _round;
        private MiniGameReward _reward;
        private Vector3 _walkerHome;
        private bool _finished;

        private StiltWalkSettings Settings => config != null ? config.settings : _fallback;

        protected override string EntryPrompt => MiniGameText.StiltEnter;

        public void Configure(StiltWalkConfig walkConfig, MiniGameRewards rewardStore, Transform walkerVisual, Transform stand)
        {
            config = walkConfig;
            rewards = rewardStore;
            walker = walkerVisual;
            standPoint = stand;
        }

        protected override void Begin()
        {
            _round = new StiltWalkRound(Settings, Settings.ForceScaleFor(M0DebugState.CurrentDifficulty));
            _reward = default;
            _finished = false;
            if (walker != null) _walkerHome = walker.localPosition;
            if (standPoint != null) PlacePlayer(standPoint.position, 1);
        }

        protected override void End()
        {
            if (walker != null && _round != null)
            {
                walker.localPosition = _walkerHome;
                walker.localRotation = Quaternion.identity;
            }
            _round = null;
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

            _round.Tick(Time.deltaTime, Move != null ? Move.ReadValue<Vector2>().x : 0f);

            if (walker != null)
            {
                walker.localPosition = _walkerHome + new Vector3(_round.Progress * visualTravel, 0f, 0f);
                float angle = _round.IsDown ? 90f : _round.Tilt * maxTiltDegrees;
                walker.localRotation = Quaternion.Euler(0f, 0f, -angle);
            }

            if (!_round.IsOver) return;
            _finished = true;
            if (rewards != null) _reward = rewards.ClaimStiltWalk(_round.Won, Settings);
        }

        protected override void DrawGame()
        {
            if (_round == null) return;
            float y = Screen.height * 0.3f;

            if (_finished)
            {
                MiniGameGui.Label(y, _round.Won ? MiniGameText.StiltWin : MiniGameText.StiltLoss, 36, DongHoPalette.VangHoaHoe);
                if (_round.Won)
                {
                    MiniGameGui.Label(y + 60f, _reward.coins > 0
                        ? string.Format(MiniGameText.Coins, _reward.coins)
                        : MiniGameText.AlreadyRewarded, 22, DongHoPalette.VangHoaHoe);
                    MiniGameGui.Label(y + 100f, MiniGameText.FisherStory, 18, DongHoPalette.TrangDiep);
                }
                MiniGameGui.Label(y + 150f, MiniGameText.ReplayOrLeave, 20, DongHoPalette.TrangDiep);
                return;
            }

            MiniGameGui.Label(40f, string.Format(MiniGameText.StiltStatus, Mathf.FloorToInt(_round.Progress * 100f),
                Mathf.CeilToInt(_round.TimeRemaining)), 24, DongHoPalette.TrangDiep);
            MiniGameGui.Label(Screen.height - 30f, MiniGameText.StiltHint, 18, DongHoPalette.TrangDiep);
            if (_round.IsDown) MiniGameGui.Label(y, MiniGameText.StiltFall, 30, DongHoPalette.DoSon);

            const float width = 320f;
            var bar = new Rect((Screen.width - width) * 0.5f, Screen.height * 0.6f, width, 14f);
            MiniGameGui.Fill(bar, DongHoPalette.TrangDiep);
            float x = bar.x + (_round.Tilt + 1f) * 0.5f * width;
            MiniGameGui.Fill(new Rect(x - 5f, bar.y - 6f, 10f, 26f), DongHoPalette.DoSon);
        }
    }
}
