using NUnit.Framework;
using UnityEngine;

namespace HacHo.Tests
{
    /// <summary>M5: counter move rules, wrestler sub-boss rules, two mini games and the herb quest.</summary>
    public class M5QuestTests
    {
        [Test]
        public void Counter_OpensOnHighAttacks_ForTwentyFrames()
        {
            Assert.IsTrue(SpecialMoveRules.OpensCounter(AttackHeight.Cao));
            Assert.IsFalse(SpecialMoveRules.OpensCounter(AttackHeight.Giua));
            Assert.IsTrue(SpecialMoveRules.IsCounterOpen(0f, 20));
            Assert.IsTrue(SpecialMoveRules.IsCounterOpen(20f / 60f, 20));
            Assert.IsFalse(SpecialMoveRules.IsCounterOpen(21f / 60f, 20));
            Assert.IsFalse(SpecialMoveRules.IsCounterOpen(float.PositiveInfinity, 20));
        }

        [Test]
        public void CrouchDodge_IsSeenWhenTheHighSweepWouldHitStanding()
        {
            Vector2 offset = new Vector2(1.35f, 2.35f);
            Vector2 size = new Vector2(2.0f, 0.65f);
            Assert.IsTrue(CrouchDodgeRules.WouldHitStanding(new Vector2(2f, 0f), -1, offset, size, Vector2.zero, 1f, 3f));
            Assert.IsFalse(CrouchDodgeRules.WouldHitStanding(new Vector2(2f, 0f), 1, offset, size, Vector2.zero, 1f, 3f));
            Assert.IsFalse(CrouchDodgeRules.WouldHitStanding(new Vector2(6f, 0f), -1, offset, size, Vector2.zero, 1f, 3f));
        }

        [Test]
        public void Wrestler_GrabsTwice_AndNeedsTwoWonMatches()
        {
            var elite = new EliteSettings { enabled = true, grabsInRow = 2, throwsToWin = 2 };
            Assert.IsTrue(elite.NeedsAnotherGrab(1));
            Assert.IsFalse(elite.NeedsAnotherGrab(2));
            Assert.IsFalse(elite.IsThrowFinishing(0, 1, 90), "low HP does not shorten it");
            Assert.IsTrue(elite.IsThrowFinishing(1, 90, 90));
        }

        [Test]
        public void OtherSubBosses_StillUseTheHealthRatio()
        {
            var elite = new EliteSettings { enabled = true };
            Assert.IsFalse(elite.NeedsAnotherGrab(1));
            Assert.IsTrue(elite.IsThrowFinishing(0, 35, 70));
            Assert.IsFalse(elite.IsThrowFinishing(5, 36, 70));
        }

        private static float RowWholeRace(BoatRaceRound round, float beat, bool duck)
        {
            int side = 1;
            const float dt = 0.01f;
            int lastBeat = 0;
            for (int i = 0; i < 20000 && !round.IsOver; i++)
            {
                bool ducking = duck && round.BranchWarning;
                round.Tick(dt, ducking);
                int now = (int)((round.Elapsed + 0.005f) / beat);
                if (now == lastBeat) continue;
                lastBeat = now;
                if (round.Stroke(side, false) != BoatStroke.None) side = -side;
            }
            return round.Elapsed;
        }

        [Test]
        public void BoatRace_OnTheBeatAndDucking_Wins()
        {
            var settings = new BoatRaceSettings();
            var round = new BoatRaceRound(settings, settings.WindowFor(DifficultyLevel.Normal));
            RowWholeRace(round, settings.beatSeconds, duck: true);
            Assert.IsTrue(round.Won);
            Assert.AreEqual(0, round.BranchesHit);
        }

        [Test]
        public void BoatRace_SameOarAndMashing_DoNotCount()
        {
            var round = new BoatRaceRound(new BoatRaceSettings(), 0.13f);
            round.Tick(0.7f, false);
            Assert.AreEqual(BoatStroke.OnBeat, round.Stroke(-1, false));
            Assert.AreEqual(BoatStroke.None, round.Stroke(-1, false));
            Assert.AreEqual(BoatStroke.None, round.Stroke(1, false), "second stroke on one beat");
            Assert.AreEqual(1f, round.Distance, 0.001f);
        }

        [Test]
        public void BoatRace_NoRowing_LosesAfterNinetySeconds()
        {
            var round = new BoatRaceRound(new BoatRaceSettings(), 0.13f);
            for (int i = 0; i < 1000; i++) round.Tick(0.1f, false);
            Assert.IsTrue(round.IsOver);
            Assert.IsFalse(round.Won);
            Assert.Greater(round.BranchesHit, 0);
        }

        [Test]
        public void StiltWalk_Balancing_ReachesTheEnd_OnEveryDifficulty()
        {
            var settings = new StiltWalkSettings();
            foreach (DifficultyLevel level in new[] { DifficultyLevel.Easy, DifficultyLevel.Normal, DifficultyLevel.Hard })
            {
                var round = new StiltWalkRound(settings, settings.ForceScaleFor(level));
                for (int i = 0; i < 4000 && !round.IsOver; i++) round.Tick(1f / 60f, -round.Tilt * 4f);
                Assert.IsTrue(round.Won, level.ToString());
            }
        }

        [Test]
        public void StiltWalk_HandsOff_Falls()
        {
            var settings = new StiltWalkSettings();
            var round = new StiltWalkRound(settings, 1f);
            for (int i = 0; i < 4000 && !round.IsOver; i++) round.Tick(1f / 60f, 0f);
            Assert.Greater(round.Falls, 0);
            Assert.IsFalse(round.Won);
        }

        [Test]
        public void MiniGameRewards_PayOncePerSave()
        {
            var ledger = new MiniGameRewardLedger();
            var boat = new BoatRaceSettings();
            var stilt = new StiltWalkSettings();
            Assert.AreEqual(0, ledger.ClaimBoatRace(false, boat).coins);
            Assert.AreEqual(40, ledger.ClaimBoatRace(true, boat).coins);
            Assert.AreEqual(40, ledger.ClaimStiltWalk(true, stilt).coins);
            var data = new SaveData();
            ledger.CaptureInto(data);
            ledger.CaptureInto(data);
            Assert.AreEqual(1, data.qiPotionCount);

            var loaded = new MiniGameRewardLedger();
            loaded.Reset(data);
            Assert.AreEqual(0, loaded.ClaimBoatRace(true, boat).coins);
            Assert.AreEqual(0, loaded.ClaimStiltWalk(true, stilt).coins);
        }

        [Test]
        public void HerbQuest_GivesTenMaxHealthOnce()
        {
            var quest = new HerbQuest();
            for (int i = 1; i <= 4; i++) quest.Collect("cay_" + i);
            Assert.IsFalse(quest.TryComplete());
            Assert.IsFalse(quest.Collect("cay_1"));
            quest.Collect("cay_5");
            Assert.IsTrue(quest.TryComplete());

            var data = new SaveData();
            quest.CaptureInto(data);
            quest.CaptureInto(data);
            Assert.AreEqual(110, data.maxHealth);

            var loaded = new HerbQuest();
            loaded.Reset(data);
            Assert.IsTrue(loaded.IsCompleted);
            Assert.IsFalse(loaded.TryComplete());
            loaded.CaptureInto(data);
            Assert.AreEqual(110, data.maxHealth);
        }
    }
}
