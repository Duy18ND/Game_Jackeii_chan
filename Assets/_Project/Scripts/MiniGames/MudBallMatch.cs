using System;

namespace HacHo
{
    /// <summary>
    /// All rules of one mud ball match, in field-local units (0 = middle). No Unity objects:
    /// nobody attacks, nobody loses health, and no Tam or inner energy is touched.
    /// </summary>
    public sealed class MudBallMatch
    {
        private static readonly GrappleDirection[] Arrows =
            { GrappleDirection.Left, GrappleDirection.Right, GrappleDirection.Down };

        private readonly MudBallSettings _settings;
        private readonly DifficultySettings _difficulty;
        private readonly Random _random;
        private readonly MudBallActor[] _villagers = { new MudBallActor(), new MudBallActor() };
        private float _ballRespawnTimer;

        public MudBallActor Player { get; } = new MudBallActor();
        public MudBallActor Villager(int index) => _villagers[index];
        public MudBallHolder Holder { get; private set; } = MudBallHolder.None;
        public float BallX { get; private set; }
        public int PlayerScore { get; private set; }
        public int VillagerScore { get; private set; }
        public float TimeRemaining { get; private set; }
        public float PushCooldown { get; private set; }
        public float AttemptCooldown { get; private set; }
        public MudBallTussle Tussle { get; private set; }
        public bool IsOver => TimeRemaining <= 0f;

        public MudBallResult Result => IsOver ? Resolve(PlayerScore, VillagerScore) : MudBallResult.Playing;

        public MudBallMatch(MudBallSettings settings, in DifficultySettings difficulty, int seed = 0)
        {
            _settings = settings ?? new MudBallSettings();
            _difficulty = difficulty;
            _random = new Random(seed);
            TimeRemaining = _settings.matchSeconds;
            Player.X = _settings.playerStartX;
            Player.Facing = -1;
            _villagers[0].X = _settings.villagerOneStartX;
            _villagers[1].X = _settings.villagerTwoStartX;
        }

        public static MudBallResult Resolve(int playerScore, int villagerScore)
        {
            if (playerScore > villagerScore) return MudBallResult.Win;
            return playerScore < villagerScore ? MudBallResult.Loss : MudBallResult.Draw;
        }

        public static float PlayerSpeed(MudBallSettings settings, bool carrying)
        {
            float speed = settings.walkSpeed * settings.mudMultiplier;
            return carrying ? speed * settings.carryMultiplier : speed;
        }

        // TODO(thiết kế): the spec gives no villager carry speed; the same 0.8 carry factor is applied.
        public static float VillagerSpeed(MudBallSettings settings, bool carrying)
        {
            return carrying ? settings.villagerSpeed * settings.carryMultiplier : settings.villagerSpeed;
        }

        public void Step(float dt, in MudBallInput input)
        {
            if (IsOver || dt <= 0f) return;

            TimeRemaining -= dt;
            if (TimeRemaining <= 0f)
            {
                TimeRemaining = 0f;
                Tussle = null;
                return;
            }

            TickTimers(dt);
            StepPlayer(dt, input);
            StepVillagers(dt);
            if (Tussle != null) StepTussle(dt, input);
            else TryVillagerAttempt();
            StepBall(dt);
        }

        private void TickTimers(float dt)
        {
            PushCooldown = Math.Max(0f, PushCooldown - dt);
            if (Tussle == null) AttemptCooldown = Math.Max(0f, AttemptCooldown - dt);
            Player.StaggerSeconds = Math.Max(0f, Player.StaggerSeconds - dt);
            _villagers[0].StaggerSeconds = Math.Max(0f, _villagers[0].StaggerSeconds - dt);
            _villagers[1].StaggerSeconds = Math.Max(0f, _villagers[1].StaggerSeconds - dt);
        }

        private void StepPlayer(float dt, in MudBallInput input)
        {
            bool carrying = Holder == MudBallHolder.Player;
            bool free = Tussle == null && !Player.IsStaggered;

            if (free)
            {
                float move = Math.Max(-1f, Math.Min(1f, input.moveX));
                if (Math.Abs(move) > 0.05f) Player.Facing = move > 0f ? 1 : -1;
                Player.X = ClampX(Player.X + move * PlayerSpeed(_settings, carrying) * dt);
                if (input.jumpPressed && !carrying && Player.IsGrounded)
                {
                    Player.VelocityY = MovementConfig.ComputeJumpVelocity(_settings.jumpHeight, _settings.jumpApexSeconds);
                    Player.Height = 0.0001f;
                }
            }

            if (Player.Height > 0f)
            {
                float gravity = MovementConfig.ComputeGravity(_settings.jumpHeight, _settings.jumpApexSeconds);
                Player.Height += Player.VelocityY * dt + 0.5f * gravity * dt * dt;
                Player.VelocityY += gravity * dt;
                if (Player.Height <= 0f)
                {
                    Player.Height = 0f;
                    Player.VelocityY = 0f;
                }
            }

            if (!free) return;
            if (input.pushPressed) TryPush();
            if (input.grabPressed) TryGrab();
        }

        /// <summary>L. A miss also starts the cooldown.</summary>
        private void TryPush()
        {
            // TODO(thiết kế): a pushed carrier keeps the ball; every villager in reach is pushed.
            if (PushCooldown > 0f) return;
            PushCooldown = _settings.pushCooldownSeconds;

            for (int i = 0; i < _villagers.Length; i++)
            {
                MudBallActor villager = _villagers[i];
                if (!InReach(villager)) continue;
                float away = villager.X > Player.X ? 1f : villager.X < Player.X ? -1f : Player.Facing;
                villager.X = ClampX(villager.X + away * _settings.pushDistance);
                villager.StaggerSeconds = _settings.pushStaggerSeconds;
                villager.PickupSeconds = 0f;
            }
        }

        /// <summary>K: pick the ball up, or start a tussle with the carrier.</summary>
        private void TryGrab()
        {
            if (!Player.IsGrounded) return;

            if (Holder == MudBallHolder.None)
            {
                if (Math.Abs(Player.X - BallX) <= _settings.pickupRange) Holder = MudBallHolder.Player;
                return;
            }

            int carrier = CarrierIndex();
            if (carrier >= 0 && InReach(_villagers[carrier])) StartTussle(true, carrier);
        }

        private void TryVillagerAttempt()
        {
            if (Holder != MudBallHolder.Player || AttemptCooldown > 0f || !Player.IsGrounded) return;

            for (int i = 0; i < _villagers.Length; i++)
            {
                if (_villagers[i].IsStaggered || !InReach(_villagers[i])) continue;
                StartTussle(false, i);
                return;
            }
        }

        private void StartTussle(bool playerInitiated, int villagerIndex)
        {
            Tussle = new MudBallTussle(playerInitiated, villagerIndex, Arrows[_random.Next(Arrows.Length)],
                _settings.tussleGripSeconds, GrappleCalculator.GetSapNgaWindowSeconds(_difficulty));
        }

        private void StepTussle(float dt, in MudBallInput input)
        {
            Tussle.Step(dt, input.direction, input.mashPressed);
            if (!Tussle.IsResolved) return;

            MudBallActor villager = _villagers[Tussle.VillagerIndex];
            if (Tussle.PlayerWon)
            {
                // Attacking: Truong takes the ball. Defending: he keeps it.
                Holder = MudBallHolder.Player;
                villager.StaggerSeconds = _settings.tussleLoseStaggerSeconds;
            }
            else
            {
                if (!Tussle.PlayerInitiated) Holder = HolderFor(Tussle.VillagerIndex);
                Player.StaggerSeconds = _settings.tussleLoseStaggerSeconds;
            }

            AttemptCooldown = _settings.villagerAttemptCooldownSeconds;
            Tussle = null;
        }

        private void StepVillagers(float dt)
        {
            for (int i = 0; i < _villagers.Length; i++)
            {
                MudBallActor villager = _villagers[i];
                if (villager.IsStaggered || (Tussle != null && Tussle.VillagerIndex == i)) continue;

                float target = MudBallVillagerAI.TargetX(i, Holder, BallX, Player.X, villager.X,
                    _settings.holeDistance);
                float delta = ClampX(target) - villager.X;
                if (Math.Abs(delta) > 0.01f) villager.Facing = delta > 0f ? 1 : -1;
                float step = VillagerSpeed(_settings, Holder == HolderFor(i)) * dt;
                villager.X += Math.Max(-step, Math.Min(step, delta));

                if (Holder == MudBallHolder.None && Math.Abs(villager.X - BallX) <= _settings.pickupRange)
                {
                    villager.PickupSeconds += dt;
                    if (villager.PickupSeconds >= _settings.villagerPickupDelaySeconds)
                    {
                        Holder = HolderFor(i);
                        villager.PickupSeconds = 0f;
                    }
                }
                else
                {
                    villager.PickupSeconds = 0f;
                }
            }
        }

        private void StepBall(float dt)
        {
            // TODO(thiết kế): after a point only the ball goes back to the middle; players stay put.
            if (Holder == MudBallHolder.Respawning)
            {
                _ballRespawnTimer -= dt;
                if (_ballRespawnTimer <= 0f)
                {
                    Holder = MudBallHolder.None;
                    BallX = 0f;
                }
                return;
            }

            if (Holder == MudBallHolder.None) return;

            if (Holder == MudBallHolder.Player)
            {
                BallX = Player.X;
                if (BallX >= _settings.holeDistance - _settings.holeRadius)
                {
                    PlayerScore++;
                    BeginRespawn();
                }
            }
            else
            {
                BallX = _villagers[CarrierIndex()].X;
                if (BallX <= -_settings.holeDistance + _settings.holeRadius)
                {
                    VillagerScore++;
                    BeginRespawn();
                }
            }
        }

        private void BeginRespawn()
        {
            Holder = MudBallHolder.Respawning;
            _ballRespawnTimer = _settings.ballRespawnSeconds;
            Tussle = null;
        }

        private int CarrierIndex()
        {
            if (Holder == MudBallHolder.VillagerOne) return 0;
            return Holder == MudBallHolder.VillagerTwo ? 1 : -1;
        }

        private static MudBallHolder HolderFor(int villagerIndex)
        {
            return villagerIndex == 0 ? MudBallHolder.VillagerOne : MudBallHolder.VillagerTwo;
        }

        private bool InReach(MudBallActor villager)
        {
            return GrappleCalculator.IsWithinGrabRange(villager.X - Player.X, _settings.bodyHalfWidth * 2f,
                _settings.grabRange);
        }

        private float ClampX(float x)
        {
            float limit = _settings.fieldHalfWidth - _settings.bodyHalfWidth;
            return Math.Max(-limit, Math.Min(limit, x));
        }
    }
}
