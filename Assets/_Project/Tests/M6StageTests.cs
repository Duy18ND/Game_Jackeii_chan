using NUnit.Framework;

namespace HacHo.Tests
{
    /// <summary>M6-02, M6-03, M6-05: tide cycle, what the water does, Lão Cà Kheo's Vững, the salt workers.</summary>
    public class M6StageTests
    {
        private const float Dt = 0.02f;
        private const float JumpHeight = 2.5f;
        private const float JumpDistance = 2.8f; // 4 units/s for 0.7 s, landing at the same height

        private static void Run(TideClock clock, float seconds, bool paused = false)
        {
            for (int i = 0; i < (int)System.Math.Round(seconds / Dt); i++) clock.Tick(Dt, paused);
        }

        private static LaoCaKheoFight NewFight() => new LaoCaKheoFight(100f, 50f, 30f, 150);

        // --- Tide ---

        [Test]
        public void Tide_ChangesEvery40Seconds_WarnsFor5()
        {
            var clock = new TideClock(new TideSettings());
            Run(clock, 34.9f);
            Assert.IsFalse(clock.IsWarning);
            Run(clock, 0.2f);
            Assert.IsTrue(clock.IsWarning);
            Assert.AreEqual(TidePhase.Low, clock.Phase);
            Assert.AreEqual(0f, clock.Level);
            Run(clock, 5f);
            Assert.AreEqual(TidePhase.High, clock.Phase);
            Assert.IsFalse(clock.IsWarning);
            Run(clock, 4.1f);
            Assert.AreEqual(1f, clock.Level);
            Run(clock, 36f);
            Assert.AreEqual(TidePhase.Low, clock.Phase);
            Run(clock, 4.1f);
            Assert.AreEqual(0f, clock.Level);
        }

        [Test]
        public void Tide_StandsStillWhilePaused_EvenHalfwayUp()
        {
            var clock = new TideClock(new TideSettings());
            Run(clock, 42f);
            float level = clock.Level;
            float left = clock.SecondsToChange;
            Assert.Greater(level, 0f);
            Assert.Less(level, 1f);
            Run(clock, 100f, paused: true);
            Assert.AreEqual(level, clock.Level);
            Assert.AreEqual(left, clock.SecondsToChange);
        }

        [Test]
        public void Tide_MudIsSlowAtLowWater_AndImpassableAtHigh()
        {
            var s = new TideSettings();
            float high = TideLayout.MangroveHighWater;
            Assert.IsTrue(TideRules.IsSlowed(0f, 0f, 0f, muddy: true));
            Assert.IsFalse(TideRules.IsSlowed(0f, 0f, 0f, muddy: false));
            Assert.IsFalse(TideRules.IsSweptAway(0f, 0f, s.wadeDepth));
            Assert.IsFalse(TideRules.IsSweptAway(0f, 0.5f, s.wadeDepth));
            Assert.IsTrue(TideRules.IsSweptAway(0f, high, s.wadeDepth));
            Assert.IsFalse(TideRules.IsSweptAway(TideLayout.RootTop, high, s.wadeDepth));
            Assert.IsFalse(TideRules.IsSlowed(TideLayout.RootTop, high, 0f, muddy: true));
            Assert.IsTrue(TideRules.IsAlwaysDry(TideLayout.RootTop, high));
            Assert.IsFalse(TideRules.IsAlwaysDry(0f, high));
        }

        [Test]
        public void Mangrove_CanBeCrossedDryAtHighWater()
        {
            Assert.LessOrEqual(TideLayout.RootTop, 1.85f);
            Assert.Less(TideLayout.BridgeTop - TideLayout.RootTop, JumpHeight);
            Assert.Greater(TideLayout.BridgeTop - TideLayout.Thickness, 3f, "Truong walks under the bridges at low water");

            var pieces = new System.Collections.Generic.List<float[]>(TideLayout.Roots);
            pieces.AddRange(TideLayout.Bridges);
            pieces.Sort((a, b) => a[0].CompareTo(b[0]));
            for (int i = 1; i < pieces.Count; i++) Assert.Less(pieces[i][0] - pieces[i - 1][1], JumpDistance);
        }

        [Test]
        public void Page5_IsReachedOnlyFromTheFloatingRaft()
        {
            float raftHigh = TideRules.RaftTopY(TideLayout.StoreHighWater, TideLayout.RaftRestTop, TideLayout.RaftFreeboard);
            float raftLow = TideRules.RaftTopY(0f, TideLayout.RaftRestTop, TideLayout.RaftFreeboard);
            Assert.AreEqual(TideLayout.RaftRestTop, raftLow);
            Assert.Greater(raftHigh + JumpHeight, TideLayout.BeamTop + 0.3f);
            Assert.Less(raftLow + JumpHeight, TideLayout.BeamTop);
            Assert.Less(1.85f + JumpHeight, TideLayout.BeamTop, "not from a normal step either");
            // The rider may overhang the raft by his whole 1 unit width.
            Assert.Greater(TideLayout.BeamLeft, TideLayout.RaftRight + 1f, "headroom above the raft");
            Assert.Greater(TideLayout.BeamRight, TideLayout.StoreWaterRight + 1f, "a dry way down");

            // The rider is lifted once per fixed step and must stay inside the motor's 0.02 skin.
            float perStep = TideLayout.StoreHighWater / new TideSettings().moveSeconds * Dt;
            Assert.Less(perStep, 0.02f);
        }

        // --- Lão Cà Kheo ---

        [TestCase(AttackHeight.Thap, true)]
        [TestCase(AttackHeight.Giua, false)]
        [TestCase(AttackHeight.Cao, false)]
        [TestCase(AttackHeight.ChopDo, false)]
        public void Stilts_OnlyLowHitsCount(AttackHeight height, bool expected)
        {
            Assert.AreEqual(expected, LaoCaKheoRules.ShakesStilts(LaoCaKheoStage.OnStilts, height));
            Assert.IsFalse(LaoCaKheoRules.ShakesStilts(LaoCaKheoStage.OffBalance, height));
        }

        [Test]
        public void Vung_AtZero_StartsThirtySecondsOffBalance()
        {
            LaoCaKheoFight fight = NewFight();
            Assert.AreEqual(1f, fight.BalanceNormalized);
            Assert.IsFalse(fight.HitStilts(99f, 150));
            Assert.AreEqual(LaoCaKheoStage.OnStilts, fight.Stage);
            Assert.IsTrue(fight.HitStilts(10f, 150));
            Assert.AreEqual(LaoCaKheoStage.OffBalance, fight.Stage);
            Assert.AreEqual(0f, fight.Balance);
            Assert.IsFalse(fight.HitStilts(10f, 150));

            fight.Tick(29.9f);
            Assert.IsFalse(fight.HasRegainedFooting);
            fight.Tick(0.2f);
            Assert.IsTrue(fight.HasRegainedFooting);
        }

        [Test]
        public void NotThrownInTime_BackToPhase1_WithVung50_AndTheHpHeHadLeft()
        {
            LaoCaKheoFight fight = NewFight();
            fight.HitStilts(100f, 150);
            fight.Tick(30f);
            fight.RegainFooting(90);
            Assert.AreEqual(LaoCaKheoStage.OnStilts, fight.Stage);
            Assert.AreEqual(50f, fight.Balance);
            Assert.AreEqual(90, fight.PhaseStartHealth);
            Assert.IsFalse(fight.HasRegainedFooting);

            Assert.IsTrue(fight.HitStilts(50f, 90));
            Assert.AreEqual(30f, fight.OffBalanceSecondsLeft);
        }

        [Test]
        public void TruongDies_TheCurrentPhaseStartsOver()
        {
            LaoCaKheoFight fight = NewFight();
            fight.HitStilts(60f, 150);
            fight.RestartPhase();
            Assert.AreEqual(100f, fight.Balance);

            fight.HitStilts(100f, 150);
            fight.Tick(20f);
            fight.RestartPhase();
            Assert.AreEqual(LaoCaKheoStage.OffBalance, fight.Stage);
            Assert.AreEqual(30f, fight.OffBalanceSecondsLeft);
            Assert.AreEqual(150, fight.PhaseStartHealth);

            fight.RegainFooting(70);
            fight.HitStilts(30f, 70);
            fight.RestartPhase();
            Assert.AreEqual(50f, fight.Balance);
        }

        [Test]
        public void Grab_OnlyInPhase2_AndNeverWhileSteadyingOrBeaten()
        {
            foreach (LaoCaKheoState state in System.Enum.GetValues(typeof(LaoCaKheoState)))
            {
                Assert.IsFalse(LaoCaKheoRules.CanBeGrappled(LaoCaKheoStage.OnStilts, state));
            }
            Assert.IsTrue(LaoCaKheoRules.CanBeGrappled(LaoCaKheoStage.OffBalance, LaoCaKheoState.Approach));
            Assert.IsTrue(LaoCaKheoRules.CanBeGrappled(LaoCaKheoStage.OffBalance, LaoCaKheoState.LostStance));
            Assert.IsFalse(LaoCaKheoRules.CanBeGrappled(LaoCaKheoStage.OffBalance, LaoCaKheoState.Steadying));
            Assert.IsFalse(LaoCaKheoRules.CanBeGrappled(LaoCaKheoStage.OffBalance, LaoCaKheoState.Kneeling));
            Assert.IsFalse(LaoCaKheoRules.CanBeGrappled(LaoCaKheoStage.OffBalance, LaoCaKheoState.Dead));
        }

        [Test]
        public void Stride_PassesTruong_OrIsSkippedAtTheWall()
        {
            Assert.IsTrue(LaoCaKheoRules.TryGetStrideLanding(5f, 2f, 3f, 1.5f, -11f, 11f, out float landing));
            Assert.AreEqual(-1f, landing);
            Assert.IsTrue(LaoCaKheoRules.TryGetStrideLanding(-3f, 0f, 3f, 1.5f, -11f, 11f, out landing));
            Assert.AreEqual(3f, landing);
            Assert.IsFalse(LaoCaKheoRules.TryGetStrideLanding(-7f, -10.5f, 3f, 1.5f, -11f, 11f, out _));

            Assert.AreEqual(LaoCaKheoMove.BoCon, LaoCaKheoRules.NextMove(LaoCaKheoStage.OnStilts, 1, 2, true));
            Assert.AreEqual(LaoCaKheoMove.BuocDai, LaoCaKheoRules.NextMove(LaoCaKheoStage.OnStilts, 2, 2, true));
            Assert.AreEqual(LaoCaKheoMove.BoCon, LaoCaKheoRules.NextMove(LaoCaKheoStage.OnStilts, 2, 2, false));
            Assert.AreEqual(LaoCaKheoMove.BoCon, LaoCaKheoRules.NextMove(LaoCaKheoStage.OffBalance, 5, 2, true));
        }

        [Test]
        public void Blow_IsChopDo_WideAndTooTallToJump()
        {
            StaffAttackSpec blow = LaoCaKheoAttackSpecs.BoCon;
            Assert.AreEqual(AttackHeight.ChopDo, blow.Height);
            Assert.IsFalse(CombatCalculator.CanNormalGuardHeight(blow.Height));
            Assert.IsTrue(CombatCalculator.CanParryHeight(blow.Height));
            Assert.GreaterOrEqual(blow.HitboxTop, JumpHeight);
            Assert.Less(blow.HitboxBottom, 1.8f);
            Assert.Greater(blow.Reach, 3.5f);
        }

        // --- Salt workers ---

        [Test]
        public void SaltWorkers_PayTenMaxHpOncePerSave()
        {
            var settings = new SaltWorkerSettings();
            var ledger = new SaltWorkerLedger();
            var data = new SaveData { completedQuestIds = new[] { "man1_cuu_dan_lang" }, maxHealth = 110 };
            ledger.Reset(data);
            Assert.IsFalse(ledger.IsRescued);
            Assert.IsTrue(ledger.TryComplete());
            Assert.IsFalse(ledger.TryComplete());

            ledger.CaptureInto(data, SaltWorkerLedger.RaiseMaxHealth(110, settings));
            ledger.CaptureInto(data, 120);
            Assert.AreEqual(120, data.maxHealth);
            Assert.AreEqual(new[] { "man1_cuu_dan_lang", SaltWorkerLedger.QuestId }, data.completedQuestIds);

            var reloaded = new SaltWorkerLedger();
            reloaded.Reset(data);
            Assert.IsTrue(reloaded.IsRescued);
            Assert.IsFalse(reloaded.TryComplete());
        }

        [TestCase(100, 110)]
        [TestCase(145, 150)]
        [TestCase(150, 150)]
        public void SaltWorkers_MaxHpStopsAt150(int before, int after)
        {
            Assert.AreEqual(after, SaltWorkerLedger.RaiseMaxHealth(before, new SaltWorkerSettings()));
        }
    }
}
