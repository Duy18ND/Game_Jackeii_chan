using NUnit.Framework;

namespace HacHo.Tests
{
    /// <summary>M2-06 mud ball and M2-07 pot strike rules.</summary>
    public class M2MiniGameTests
    {
        private const float Dt = 0.02f;

        private static DifficultySettings Normal => new DifficultySettings { sapNgaWindowSeconds = 0.5f };

        private static MudBallSettings Parked()
        {
            // Villagers far away and motionless so a test controls what happens.
            return new MudBallSettings { villagerSpeed = 0f, villagerOneStartX = -11f, villagerTwoStartX = -11f };
        }

        private static void Run(MudBallMatch match, float seconds, MudBallInput input = default)
        {
            for (float t = 0f; t < seconds - 0.001f; t += Dt) match.Step(Dt, input);
        }

        private static void PickUp(MudBallMatch match)
        {
            var left = new MudBallInput { moveX = -1f };
            while (match.Player.X > 0.5f) match.Step(Dt, left);
            match.Step(Dt, new MudBallInput { grabPressed = true });
            Assert.AreEqual(MudBallHolder.Player, match.Holder);
        }

        [Test]
        public void MudBall_Speeds_MatchSpec()
        {
            var settings = new MudBallSettings();
            Assert.AreEqual(2.4f, MudBallMatch.PlayerSpeed(settings, false), 0.001f);
            Assert.AreEqual(1.92f, MudBallMatch.PlayerSpeed(settings, true), 0.001f);
            Assert.AreEqual(2.2f, MudBallMatch.VillagerSpeed(settings, false), 0.001f);
        }

        [Test]
        public void MudBall_Jump_ReachesHeightAndIsBlockedWhileCarrying()
        {
            var match = new MudBallMatch(Parked(), Normal);
            match.Step(Dt, new MudBallInput { jumpPressed = true });
            float peak = 0f;
            for (int i = 0; i < 100; i++)
            {
                match.Step(Dt, default);
                if (match.Player.Height > peak) peak = match.Player.Height;
            }
            Assert.AreEqual(1.5f, peak, 0.05f);

            PickUp(match);
            match.Step(Dt, new MudBallInput { jumpPressed = true });
            Assert.IsTrue(match.Player.IsGrounded);
        }

        [Test]
        public void MudBall_CarryingToOwnHole_ScoresAndBallRespawns()
        {
            var match = new MudBallMatch(Parked(), Normal);
            PickUp(match);

            var right = new MudBallInput { moveX = 1f };
            for (int i = 0; i < 1000 && match.PlayerScore == 0; i++) match.Step(Dt, right);

            Assert.AreEqual(1, match.PlayerScore);
            Assert.AreEqual(MudBallHolder.Respawning, match.Holder);
            Run(match, 1.4f);
            Assert.AreEqual(MudBallHolder.Respawning, match.Holder);
            Run(match, 0.2f);
            Assert.AreEqual(MudBallHolder.None, match.Holder);
            Assert.AreEqual(0f, match.BallX);
        }

        [Test]
        public void MudBall_Villagers_ScoreWhenLeftAlone()
        {
            var match = new MudBallMatch(new MudBallSettings { playerStartX = 11f }, Normal);
            Run(match, 130f);
            Assert.IsTrue(match.IsOver);
            Assert.Greater(match.VillagerScore, 0);
            Assert.AreEqual(MudBallResult.Loss, match.Result);
        }

        [Test]
        public void MudBall_Result_DrawIsNotAWin()
        {
            Assert.AreEqual(MudBallResult.Win, MudBallMatch.Resolve(2, 1));
            Assert.AreEqual(MudBallResult.Loss, MudBallMatch.Resolve(0, 1));
            Assert.AreEqual(MudBallResult.Draw, MudBallMatch.Resolve(3, 3));

            var match = new MudBallMatch(Parked(), Normal);
            Run(match, 119f);
            Assert.AreEqual(MudBallResult.Playing, match.Result);
            Run(match, 2f);
            Assert.AreEqual(MudBallResult.Draw, match.Result);
        }

        [Test]
        public void MudBall_Push_KnocksBackStaggersAndCoolsDown()
        {
            var settings = Parked();
            settings.villagerOneStartX = 2f;
            var match = new MudBallMatch(settings, Normal);

            match.Step(Dt, new MudBallInput { pushPressed = true });
            Assert.AreEqual(0.5f, match.Villager(0).X, 0.001f);
            Assert.IsTrue(match.Villager(0).IsStaggered);
            Assert.AreEqual(1.5f, match.PushCooldown, 0.001f);

            match.Step(Dt, new MudBallInput { pushPressed = true });
            Assert.AreEqual(0.5f, match.Villager(0).X, 0.001f);
        }

        [Test]
        public void MudBall_Tussle_FreshCorrectDirectionWins_DefenceUsesOpposite()
        {
            var attack = new MudBallTussle(true, 0, GrappleDirection.Left, 0.8f, 0.5f);
            attack.Step(1f, GrappleDirection.Left, false);
            Assert.IsTrue(attack.ArrowShown);
            attack.Step(Dt, GrappleDirection.Left, false);
            Assert.IsFalse(attack.IsResolved, "a key held from before the arrow is ignored");
            attack.Step(Dt, GrappleDirection.None, false);
            attack.Step(Dt, GrappleDirection.Left, false);
            Assert.IsTrue(attack.PlayerWon);

            var defence = new MudBallTussle(false, 0, GrappleDirection.Left, 0.1f, 0.5f);
            defence.Step(0.2f, GrappleDirection.None, false);
            defence.Step(Dt, GrappleDirection.Right, false);
            Assert.IsTrue(defence.PlayerWon);

            var timeout = new MudBallTussle(true, 0, GrappleDirection.Down, 0.1f, 0.5f);
            timeout.Step(0.2f, GrappleDirection.None, false);
            timeout.Step(0.6f, GrappleDirection.None, false);
            Assert.IsTrue(timeout.IsResolved);
            Assert.IsFalse(timeout.PlayerWon);
        }

        [Test]
        public void MudBall_VillagerSteal_WaitsBetweenAttemptsAndOnlyOneAtATime()
        {
            var settings = Parked();
            var match = new MudBallMatch(settings, Normal);
            PickUp(match);
            Assert.IsNull(match.Tussle);

            match.Villager(0).X = match.Player.X - 1f;
            match.Villager(1).X = match.Player.X + 1f;
            match.Step(Dt, default);
            Assert.IsNotNull(match.Tussle);
            Assert.IsFalse(match.Tussle.PlayerInitiated);

            Run(match, 1.4f); // no input: grip 0.8 + window 0.5 then lost
            Assert.IsNull(match.Tussle);
            Assert.AreEqual(MudBallHolder.VillagerOne, match.Holder);
            Assert.Greater(match.AttemptCooldown, 1.8f);
        }

        [Test]
        public void MudBall_VillagerRoles_FollowSpecTable()
        {
            Assert.AreEqual(1f, MudBallVillagerAI.TargetX(0, MudBallHolder.None, 1f, 5f, 0f, 10f));
            Assert.AreEqual(5.5f, MudBallVillagerAI.TargetX(1, MudBallHolder.None, 1f, 5f, 0f, 10f));
            Assert.AreEqual(2f, MudBallVillagerAI.TargetX(0, MudBallHolder.Player, 2f, 2f, 0f, 10f));
            Assert.AreEqual(6f, MudBallVillagerAI.TargetX(1, MudBallHolder.Player, 2f, 2f, 0f, 10f));
            Assert.AreEqual(-10f, MudBallVillagerAI.TargetX(1, MudBallHolder.VillagerTwo, 0f, 4f, 0f, 10f));
            Assert.AreEqual(2f, MudBallVillagerAI.TargetX(0, MudBallHolder.VillagerTwo, 0f, 4f, 0f, 10f));
        }

        [Test]
        public void PotStrike_WindowFollowsDifficulty()
        {
            var settings = new PotStrikeSettings();
            Assert.AreEqual(0.15f, settings.WindowFor(DifficultyLevel.Easy));
            Assert.AreEqual(0.10f, settings.WindowFor(DifficultyLevel.Normal));
            Assert.AreEqual(0.07f, settings.WindowFor(DifficultyLevel.Hard));
            CollectionAssert.AreEqual(new[] { 0.8f, 0.65f, 0.5f }, settings.beatIntervals);
        }

        [TestCase(-0.11, PotStrikeJudgement.Early)]
        [TestCase(-0.10, PotStrikeJudgement.Hit)]
        [TestCase(0.0, PotStrikeJudgement.Hit)]
        [TestCase(0.10, PotStrikeJudgement.Hit)]
        [TestCase(0.11, PotStrikeJudgement.Late)]
        public void PotStrike_PressIsJudgedAgainstSilentFifthBeat(double offset, PotStrikeJudgement expected)
        {
            var round = new PotStrikeRound(10.0, 0.5, 0.1, 0.4);
            Assert.AreEqual(12.0, round.TargetTime, 1e-9);
            Assert.IsTrue(round.Press(12.0 + offset));
            Assert.AreEqual(expected, round.Judgement);
        }

        [Test]
        public void PotStrike_OnlyFirstPressAfterFourthBeatCounts()
        {
            var round = new PotStrikeRound(10.0, 0.5, 0.1, 0.4);
            Assert.IsFalse(round.Press(11.4), "before the fourth beat");
            Assert.IsTrue(round.Press(11.6));
            Assert.AreEqual(PotStrikeJudgement.Early, round.Judgement);
            Assert.IsFalse(round.Press(12.0));
            Assert.AreEqual(PotStrikeJudgement.Early, round.Judgement);

            var silent = new PotStrikeRound(10.0, 0.5, 0.1, 0.4);
            Assert.IsFalse(silent.Expire(12.4));
            Assert.IsTrue(silent.Expire(12.6));
            Assert.AreEqual(PotStrikeJudgement.NoPress, silent.Judgement);
        }

        [Test]
        public void Rewards_MudBall_OnlyOnceAndOnlyOnWin()
        {
            var ledger = new MiniGameRewardLedger();
            var settings = new MudBallSettings();
            Assert.AreEqual(0, ledger.ClaimMudBall(MudBallResult.Draw, settings).coins);

            MiniGameReward first = ledger.ClaimMudBall(MudBallResult.Win, settings);
            Assert.AreEqual(30, first.coins);
            Assert.AreEqual(1, first.potions);
            Assert.AreEqual(0, ledger.ClaimMudBall(MudBallResult.Win, settings).coins);

            var data = new SaveData();
            ledger.CaptureInto(data);
            ledger.CaptureInto(data);
            Assert.AreEqual(1, data.potionCount);
            Assert.IsTrue(data.mudBallRewardClaimed);

            var reloaded = new MiniGameRewardLedger();
            reloaded.Reset(data);
            Assert.AreEqual(0, reloaded.ClaimMudBall(MudBallResult.Win, settings).potions);
        }

        [Test]
        public void Rewards_Pots_PayOnlyAboveBest()
        {
            var ledger = new MiniGameRewardLedger();
            var settings = new PotStrikeSettings();
            Assert.AreEqual(40, ledger.ClaimPots(2, settings).coins);
            Assert.AreEqual(0, ledger.ClaimPots(1, settings).coins);
            Assert.AreEqual(0, ledger.ClaimPots(2, settings).coins);
            Assert.AreEqual(20, ledger.ClaimPots(3, settings).coins);

            var data = new SaveData { bestPotCount = -4 };
            data.Sanitize();
            Assert.AreEqual(0, data.bestPotCount);
            ledger.CaptureInto(data);
            Assert.AreEqual(3, data.bestPotCount);
        }
    }
}
