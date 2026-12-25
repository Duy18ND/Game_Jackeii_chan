using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>M2-06: scene side of the mud ball match. Rules live in MudBallMatch.</summary>
    public class MudBallGame : MiniGameBehaviour
    {
        [SerializeField] private MudBallConfig config;
        [SerializeField] private MiniGameRewards rewards;
        [SerializeField] private Transform ball;
        [SerializeField] private Transform villagerOne;
        [SerializeField] private Transform villagerTwo;

        private readonly MudBallSettings _fallback = new MudBallSettings();
        private MudBallMatch _match;
        private MiniGameReward _reward;
        private bool _rewardResolved;

        private MudBallSettings Settings => config != null ? config.settings : _fallback;

        protected override string EntryPrompt => MiniGameText.MudBallEnter;

        public void Configure(MudBallConfig matchConfig, MiniGameRewards rewardStore, Transform ballVisual,
            Transform firstVillager, Transform secondVillager)
        {
            config = matchConfig;
            rewards = rewardStore;
            ball = ballVisual;
            villagerOne = firstVillager;
            villagerTwo = secondVillager;
        }

        protected override void Begin()
        {
            _match = new MudBallMatch(Settings, M0DebugState.CurrentDifficultySettings, Environment.TickCount);
            _reward = default;
            _rewardResolved = false;
            ApplyVisuals();
        }

        protected override void Tick()
        {
            if (_match == null) return;

            if (_match.IsOver)
            {
                if (Pressed(Grab)) Begin();
                else if (Pressed(Guard)) Leave();
                return;
            }

            _match.Step(Time.deltaTime, ReadInput());
            ApplyVisuals();

            if (_match.IsOver && !_rewardResolved)
            {
                _rewardResolved = true;
                if (rewards != null) _reward = rewards.ClaimMudBall(_match.Result, Settings);
            }
        }

        protected override void End() => _match = null;

        private MudBallInput ReadInput()
        {
            Vector2 move = Move != null ? Move.ReadValue<Vector2>() : Vector2.zero;
            bool down = move.y <= -0.5f || (Crouch != null && Crouch.IsPressed());
            bool up = move.y >= 0.5f || (Jump != null && Jump.IsPressed());

            GrappleDirection direction = GrappleDirection.None;
            if (move.x <= -0.5f) direction = GrappleDirection.Left;
            else if (move.x >= 0.5f) direction = GrappleDirection.Right;
            else if (down) direction = GrappleDirection.Down;
            else if (up) direction = GrappleDirection.Up;

            return new MudBallInput
            {
                moveX = move.x,
                jumpPressed = Pressed(Jump),
                grabPressed = Pressed(Grab),
                pushPressed = Pressed(Guard),
                mashPressed = Pressed(Attack),
                direction = direction
            };
        }

        private void ApplyVisuals()
        {
            Vector3 origin = transform.position;
            PlacePlayer(new Vector2(origin.x + _match.Player.X, origin.y + _match.Player.Height), _match.Player.Facing);
            MoveTo(villagerOne, _match.Villager(0).X, 0f);
            MoveTo(villagerTwo, _match.Villager(1).X, 0f);

            if (ball == null) return;
            bool visible = _match.Holder != MudBallHolder.Respawning;
            if (ball.gameObject.activeSelf != visible) ball.gameObject.SetActive(visible);
            float height = _match.Holder == MudBallHolder.None ? 0.35f : 1.9f;
            if (_match.Holder == MudBallHolder.Player) height += _match.Player.Height;
            MoveTo(ball, _match.BallX, height);
        }

        private void MoveTo(Transform visual, float localX, float height)
        {
            if (visual == null) return;
            Vector3 position = visual.localPosition;
            position.x = localX;
            // Ball height is set every frame; villagers keep the height the builder gave them.
            if (visual == ball) position.y = height;
            visual.localPosition = position;
        }

        protected override void DrawGame()
        {
            if (_match == null) return;

            MiniGameGui.Label(40f, string.Format(MiniGameText.MudBallScore, _match.PlayerScore, _match.VillagerScore),
                28, DongHoPalette.TrangDiep);
            MiniGameGui.Label(76f, Mathf.CeilToInt(_match.TimeRemaining) + " giây", 20, DongHoPalette.TrangDiep);

            if (_match.IsOver)
            {
                DrawResult();
                return;
            }

            MiniGameGui.Label(Screen.height - 30f, MiniGameText.MudBallHint, 18, DongHoPalette.TrangDiep);

            MudBallTussle tussle = _match.Tussle;
            if (tussle == null) return;

            string line = !tussle.ArrowShown
                ? MiniGameText.MudBallGrip
                : (tussle.PlayerInitiated ? MiniGameText.MudBallSteal : MiniGameText.MudBallKeep)
                  + " " + tussle.Prompt.ToVietnameseLabel();
            MiniGameGui.Label(Screen.height * 0.3f, line, 30, DongHoPalette.VangHoaHoe);
        }

        private void DrawResult()
        {
            MudBallResult result = _match.Result;
            float y = Screen.height * 0.35f;
            string title = result == MudBallResult.Win ? MiniGameText.MudBallWin
                : result == MudBallResult.Loss ? MiniGameText.MudBallLoss : MiniGameText.MudBallDraw;
            MiniGameGui.Label(y, title, 40, DongHoPalette.VangHoaHoe);

            if (result == MudBallResult.Win)
            {
                MiniGameGui.Label(y + 60f, MiniGameText.GrandfatherPraise, 22, DongHoPalette.TrangDiep);
                string reward = _reward.coins > 0 || _reward.potions > 0
                    ? string.Format(MiniGameText.Coins, _reward.coins) + "   " +
                      string.Format(MiniGameText.Potions, _reward.potions)
                    : MiniGameText.AlreadyRewarded;
                MiniGameGui.Label(y + 100f, reward, 22, DongHoPalette.VangHoaHoe);
            }

            MiniGameGui.Label(y + 150f, MiniGameText.ReplayOrLeave, 20, DongHoPalette.TrangDiep);
        }
    }
}
