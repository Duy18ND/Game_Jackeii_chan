using System.Collections.Generic;
using NUnit.Framework;

namespace HacHo.Tests
{
    /// <summary>Design/docs/04 §3: rocking boats and Thủy Xà.</summary>
    public class M5BossTests
    {
        private const int MaxHealth = 180;
        private const float Dt = 0.02f;

        // MovementConfig defaults
        private const float MoveSpeed = 4f;
        private const float ApexTime = 0.35f;
        private const float Coyote = 0.08f;
        private const float BodyWidth = 1f;

        private readonly RockingBoatSettings _settings = new RockingBoatSettings();

        private static BoatRider Truong(float offset, bool canSlip = true) => new BoatRider(offset, 1f, true, canSlip);

        /// <summary>Returns the time of the first fall, or -1.</summary>
        private static float Run(RockingBoatTilt tilt, float seconds, params BoatRider[] riders)
        {
            var list = new List<BoatRider>(riders);
            for (float t = Dt; t <= seconds; t += Dt)
            {
                if (tilt.Step(Dt, list)) return t;
            }
            return -1f;
        }

        // --- Boats ---

        [Test]
        public void Boat_TiltsTowardsTheWeight_AndLevelsOutWhenEmpty()
        {
            var tilt = new RockingBoatTilt(_settings);
            Run(tilt, 1f, Truong(0.5f));
            Assert.AreEqual(5f, tilt.Angle, 0.01f);
            Run(tilt, 1f, Truong(-0.5f));
            Assert.AreEqual(-5f, tilt.Angle, 0.01f);
            Run(tilt, 1f);
            Assert.AreEqual(0f, tilt.Angle, 0.01f);
        }

        [Test]
        public void Boat_NeverPassesFifteenDegrees()
        {
            var tilt = new RockingBoatTilt(_settings);
            Run(tilt, 10f, Truong(1f, false), Truong(1f, false), Truong(1f, false));
            Assert.AreEqual(15f, tilt.Angle, 0.01f);
            Run(tilt, 10f, Truong(-1f, false), Truong(-1f, false));
            Assert.AreEqual(-15f, tilt.Angle, 0.01f);
        }

        [Test]
        public void Boat_StandingLongAtTheEdge_TiltsMore_ThenDropsHim()
        {
            var tilt = new RockingBoatTilt(_settings);
            Assert.AreEqual(-1f, Run(tilt, 0.5f, Truong(0.9f)));
            float early = tilt.Angle;
            float fall = Run(tilt, 5f, Truong(0.9f));
            Assert.Greater(tilt.Angle, early);
            Assert.Greater(tilt.Angle, _settings.slipAngle);
            Assert.Greater(fall, 1f, "a short stop at the edge must be safe");
        }

        [Test]
        public void Boat_AwayFromTheEdge_IsAlwaysSafe()
        {
            var tilt = new RockingBoatTilt(_settings);
            var heavy = new BoatRider(0.9f, 3f, false, false);
            Assert.AreEqual(-1f, Run(tilt, 30f, Truong(0.6f), heavy));
            Assert.AreEqual(15f, tilt.Angle, 0.01f);
            Assert.AreEqual(-1f, Run(tilt, 30f, Truong(-0.95f), heavy), "the high edge does not slide");
        }

        [Test]
        public void Boat_AnEnemyAloneAtTheEdgeStaysOn_ButTruongCanTipHimOver()
        {
            var enemy = new BoatRider(0.9f, 1f, false, true);
            Assert.AreEqual(-1f, Run(new RockingBoatTilt(_settings), 30f, enemy));

            var tilt = new RockingBoatTilt(_settings);
            Assert.Greater(Run(tilt, 5f, enemy, Truong(0.5f)), 0f);
            Assert.IsTrue(tilt.IsSliding(enemy));
            Assert.IsFalse(tilt.IsSliding(Truong(0.5f)));
        }

        [Test]
        public void Boat_SteppingBackInTime_CancelsTheSlide()
        {
            var tilt = new RockingBoatTilt(_settings);
            var push = new BoatRider(0.6f, 2f, false, false);
            while (tilt.Angle <= _settings.slipAngle) Run(tilt, Dt, Truong(0.9f), push);
            Assert.AreEqual(-1f, Run(tilt, _settings.slideSeconds * 0.5f, Truong(0.9f), push));
            Assert.AreEqual(-1f, Run(tilt, 1f, Truong(0f), push));
            Assert.AreEqual(-1f, Run(tilt, _settings.slideSeconds * 0.5f, Truong(0.9f), push));
        }

        [Test]
        public void Boat_NearestOne_TakesHimBack()
        {
            float[] centers = { 0f, 10f, 20f };
            float[] halves = { 4f, 2f, 4f };
            bool[] all = { true, true, true };
            Assert.AreEqual(0, BoatRules.FindNearest(5.5f, centers, halves, all)); // closer deck, not closer centre
            Assert.AreEqual(1, BoatRules.FindNearest(7f, centers, halves, all));
            Assert.AreEqual(2, BoatRules.FindNearest(40f, centers, halves, all));
            Assert.AreEqual(2, BoatRules.FindNearest(13.5f, centers, halves, new[] { true, false, true }));
            Assert.AreEqual(-1, BoatRules.FindNearest(0f, centers, halves, new bool[3]));
        }

        [Test]
        public void Water_NumbersOfTheDocument()
        {
            Assert.AreEqual(15f, _settings.maxAngle);
            Assert.AreEqual(12f, _settings.slipAngle);
            Assert.AreEqual(10, _settings.waterDamage);
        }

        // --- Arena layout ---

        [Test]
        public void Arena_GapIsTooWideInTheFight_AndJumpableAfterTheDrift()
        {
            float reach = BoatRules.MaxJumpGap(MoveSpeed, ApexTime, 0f, BodyWidth);
            float reachWithCoyote = BoatRules.MaxJumpGap(MoveSpeed, ApexTime, Coyote, BodyWidth);
            float drift = 1.5f; // ThuyXaConfig.boatDriftDistance
            Assert.Greater(ThuyXaArenaLayout.Gap, reachWithCoyote);
            Assert.Less(ThuyXaArenaLayout.Gap - drift, reach - 0.5f);

            float bossBoatMaxX = ThuyXaArenaLayout.BossBoatX + ThuyXaArenaLayout.BossBoatWidth * 0.5f;
            Assert.Less(ThuyXaArenaLayout.WaterMaxX - (bossBoatMaxX - drift), reach - 0.5f);
            Assert.Less(ThuyXaArenaLayout.TruongBoatMinX - ThuyXaArenaLayout.WaterMinX, reach - 0.5f);
        }

        [Test]
        public void Arena_LeftWallLeavesNoWaterBetweenItAndTruongsBoat()
        {
            const float wallHalf = 0.5f; // M5BossBuilder.WallThickness / 2
            Assert.AreEqual(ThuyXaArenaLayout.TruongBoatMinX, ThuyXaArenaLayout.LeftWallX + wallHalf, 0.001f);
            Assert.GreaterOrEqual(ThuyXaArenaLayout.LeftWallX, -12f, "wall stays on the locked screen");
        }

        [Test]
        public void Chains_ReachAllOfTruongsBoat_FromTheBossBoat()
        {
            float farthest = ThuyXaArenaLayout.BossHomeX - ThuyXaArenaLayout.TruongBoatMinX;
            Assert.GreaterOrEqual(ThuyXaAttackSpecs.XichThang.Reach, farthest);
            Assert.GreaterOrEqual(ThuyXaAttackSpecs.XichVong.Reach, farthest);
        }

        // --- Thủy Xà ---

        [Test]
        public void Chains_MatchTheirCounter()
        {
            // Straight: guard and parry by height, crouch by geometry.
            Assert.AreEqual(AttackHeight.Giua, ThuyXaAttackSpecs.XichThang.Height);
            Assert.IsTrue(CombatCalculator.CanParryHeight(ThuyXaAttackSpecs.XichThang.Height));
            Assert.IsTrue(CombatCalculator.CanNormalGuardHeight(ThuyXaAttackSpecs.XichThang.Height));
            Assert.GreaterOrEqual(ThuyXaAttackSpecs.XichThang.HitboxBottom, ThuyXaAttackSpecs.StraightMinBottom);
            Assert.Less(ThuyXaAttackSpecs.XichThang.HitboxTop, 3f);

            Assert.AreEqual(AttackHeight.Thap, ThuyXaAttackSpecs.XichVong.Height);
            Assert.LessOrEqual(ThuyXaAttackSpecs.XichVong.HitboxTop, ThuyXaAttackSpecs.LowMaxTop);
        }

        [TestCase(100, 0)]
        [TestCase(99, 1)]
        public void Phase2_StartsAt55Percent(int health, int expected)
        {
            var phases = new[] { new BossPhase { startHpRatio = 1f }, new BossPhase { startHpRatio = 0.55f } };
            Assert.AreEqual(expected, BossPhaseCalculator.GetPhaseIndex(health, MaxHealth, phases));
            Assert.AreEqual(99, BossPhaseCalculator.GetPhaseStartHealth(MaxHealth, 0.55f));
        }

        [Test]
        public void Picker_Phase1_NeverPulls_AndAParryableChainKeepsComing()
        {
            var random = new System.Random(3);
            var picker = new ChainAttackPicker(n => random.Next(n));
            picker.Reset(withPull: false);
            Assert.AreEqual(ChainAttackKind.XichThang, picker.Next());
            Assert.AreEqual(ChainAttackKind.XichVong, picker.Next());

            int sinceStraight = 1;
            for (int i = 0; i < 1000; i++)
            {
                ChainAttackKind next = picker.Next();
                Assert.AreNotEqual(ChainAttackKind.KeoXuongNuoc, next);
                sinceStraight = next == ChainAttackKind.XichThang ? 0 : sinceStraight + 1;
                Assert.LessOrEqual(sinceStraight, 2);
            }
        }

        [Test]
        public void Picker_Phase2_ShowsAllThree_AndNeverThreeOfAKind()
        {
            var random = new System.Random(5);
            var picker = new ChainAttackPicker(n => random.Next(n));
            picker.Reset(withPull: true);
            picker.Next();
            ChainAttackKind a = picker.Next();
            ChainAttackKind b = picker.Next();
            Assert.AreEqual(ChainAttackKind.KeoXuongNuoc, b);
            for (int i = 0; i < 1000; i++)
            {
                ChainAttackKind c = picker.Next();
                Assert.IsFalse(a == b && b == c);
                a = b;
                b = c;
            }
        }

        [Test]
        public void Pull_CatchesOnlyTheWrongSide_AndCanBeDodged()
        {
            Assert.IsTrue(ThuyXaRules.IsOnWrongSide(2f, 2.4f, 0f, 0.4f));
            Assert.IsFalse(ThuyXaRules.IsOnWrongSide(-2f, 2.4f, 0f, 0.4f));
            Assert.IsFalse(ThuyXaRules.IsOnWrongSide(0.3f, 2.4f, 0f, 0.4f));
            Assert.IsTrue(ThuyXaRules.IsOnWrongSide(-1f, -2.4f, 0f, 0.4f));

            Assert.IsTrue(ThuyXaRules.PullCatches(true, true, false, false));
            Assert.IsFalse(ThuyXaRules.PullCatches(false, true, false, false));
            Assert.IsFalse(ThuyXaRules.PullCatches(true, false, false, false));
            Assert.IsFalse(ThuyXaRules.PullCatches(true, true, true, false));
            Assert.IsFalse(ThuyXaRules.PullCatches(true, true, false, true));
        }

        [Test]
        public void Phase2_TruongOppositeBalancesTheBoat_WrongEdgeThrowsHimOff()
        {
            const float perch = 0.6f; // ThuyXaConfig defaults
            const float weight = 1.8f;
            var boss = new BoatRider(perch, weight, false, false);

            var tilt = new RockingBoatTilt(_settings);
            Assert.AreEqual(-1f, Run(tilt, 30f, Truong(-0.6f), boss));
            Assert.Less(System.Math.Abs(tilt.Angle), _settings.warningAngle);

            Assert.AreEqual(-1f, Run(new RockingBoatTilt(_settings), 30f, Truong(0.3f), boss), "close enough to hit him");
            Assert.Greater(Run(new RockingBoatTilt(_settings), 5f, Truong(0.9f), boss), 0f);
            Assert.Less(perch * weight * _settings.degreesAtEdge, _settings.slipAngle);
        }

        [Test]
        public void Perch_IsOnTheSideAwayFromTruong()
        {
            Assert.AreEqual(12.4f, ThuyXaRules.PerchX(10f, 4f, 0.6f, 8f), 0.001f);
            Assert.AreEqual(7.6f, ThuyXaRules.PerchX(10f, 4f, 0.6f, 12f), 0.001f);
        }

        [TestCase(0f, 1.2f)]
        [TestCase(-3f, -1.8f)]
        [TestCase(3f, 1.8f)] // no room on the boss's side: lands behind Truong
        public void Pulled_LandsWithinReachOnTheDeck(float truongX, float expected)
        {
            float x = ThuyXaRules.PulledX(truongX, 9f, 1.2f, -3.5f, 3.5f);
            Assert.AreEqual(expected, x, 0.001f);
            Assert.IsTrue(GrappleCalculator.IsWithinGrabRange(x - truongX, 1f));
        }

        [TestCase(46, GrappleThrowOutcome.NotFinished)]
        [TestCase(45, GrappleThrowOutcome.SpareBoss)]
        public void Throw_WinsOnlyAtOrUnderAQuarter(int health, GrappleThrowOutcome expected)
        {
            Assert.AreEqual(expected, ThuyXaRules.ResolveThrow(health, MaxHealth, 0.25f));
        }

        [Test]
        public void States_OpeningsJumpsAndDefeat()
        {
            foreach (ThuyXaState state in System.Enum.GetValues(typeof(ThuyXaState)))
            {
                bool open = state == ThuyXaState.Pulled || state == ThuyXaState.Missed || state == ThuyXaState.LostStance;
                Assert.AreEqual(open, ThuyXaRules.IsOpen(state), state.ToString());
                Assert.IsFalse(open && ThuyXaRules.IgnoresHits(state), state.ToString());
            }
            Assert.IsTrue(ThuyXaRules.IgnoresHits(ThuyXaState.Flying));
            Assert.IsFalse(ThuyXaRules.CanBeInterrupted(ThuyXaState.Flying));
            Assert.IsFalse(ThuyXaRules.CanBeInterrupted(ThuyXaState.Grappled));
            Assert.IsFalse(ThuyXaRules.CanBeInterrupted(ThuyXaState.KnockedDown));
            Assert.IsFalse(ThuyXaRules.CanBeInterrupted(ThuyXaState.Kneeling));
            Assert.IsTrue(ThuyXaRules.CanBeInterrupted(ThuyXaState.Pulled));
        }
    }
}
