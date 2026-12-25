using NUnit.Framework;

namespace HacHo.Tests
{
    /// <summary>M3-02 and M3-04 village rules.</summary>
    public class M3VillageTests
    {
        [Test]
        public void Tutorial_StepsOnlyAdvanceWhenDoneInOrder()
        {
            var tutorial = new KeoVatTutorial(new VillageSettings());
            tutorial.ReportJumped();
            tutorial.ReportGrabbed();
            tutorial.ReportThrow();
            Assert.AreEqual(KeoVatStep.Move, tutorial.Step);

            tutorial.ReportMoved(-1f);
            tutorial.ReportMoved(1f);
            Assert.AreEqual(KeoVatStep.Jump, tutorial.Step);
            tutorial.ReportJumped();
            tutorial.ReportCrouch(true, 0.3f);
            tutorial.ReportCrouch(false, 0.3f);
            tutorial.ReportCrouch(true, 0.3f);
            Assert.AreEqual(KeoVatStep.Crouch, tutorial.Step);
            tutorial.ReportCrouch(true, 0.3f);
            tutorial.ReportGrabbed();
            tutorial.ReportDrum();
            tutorial.ReportGrappleLost();
            Assert.AreEqual(KeoVatStep.Grab, tutorial.Step);

            tutorial.ReportGrabbed();
            tutorial.ReportDrum();
            tutorial.ReportThrow();
            Assert.IsTrue(tutorial.IsDone);
            Assert.IsFalse(tutorial.WasSkipped);
        }

        [Test]
        public void Tutorial_SkipNeedsAFreshHold()
        {
            var tutorial = new KeoVatTutorial(new VillageSettings { tutorialSkipHoldSeconds = 1f });
            tutorial.ReportSkipButton(true, 5f); // the press that opened the ring
            Assert.IsFalse(tutorial.IsDone);
            tutorial.ReportSkipButton(false, 0.1f);
            tutorial.ReportSkipButton(true, 0.6f);
            tutorial.ReportSkipButton(true, 0.6f);
            Assert.IsTrue(tutorial.IsDone);
            Assert.IsTrue(tutorial.WasSkipped);
        }

        [Test]
        public void FriendlyBout_BestOfThree()
        {
            var bout = new FriendlyBout(2);
            bout.RecordPlayerThrow();
            bout.RecordOpponentThrow();
            Assert.IsFalse(bout.IsOver);
            bout.RecordOpponentThrow();
            bout.RecordPlayerThrow(); // ignored once decided
            Assert.IsTrue(bout.IsOver);
            Assert.IsFalse(bout.PlayerWon);
            Assert.AreEqual(1, bout.PlayerThrows);
        }

        [Test]
        public void Rescue_EachVillagerFreedOnceAndResets()
        {
            var state = new RescueState(2, 1);
            Assert.IsFalse(state.GuardDefeated(0));
            Assert.IsTrue(state.GuardDefeated(0));
            Assert.IsFalse(state.GuardDefeated(0));
            Assert.IsFalse(state.AllFreed);
            Assert.IsTrue(state.GuardDefeated(1));
            Assert.IsTrue(state.AllFreed);
            state.Reset();
            Assert.IsFalse(state.IsFreed(0));
            Assert.IsFalse(state.AllFreed);
        }

        [Test]
        public void Ledger_RewardsOncePerSaveAndRoundTrips()
        {
            var ledger = new VillageLedger();
            Assert.IsTrue(ledger.TryComplete(VillageQuestIds.SoiVatGocGao));
            Assert.IsFalse(ledger.TryComplete(VillageQuestIds.SoiVatGocGao));

            var data = new SaveData();
            ledger.CaptureInto(data, 110);
            ledger.CaptureInto(data, 100);
            Assert.AreEqual(110, data.maxHealth);
            CollectionAssert.AreEqual(new[] { VillageQuestIds.SoiVatGocGao }, data.completedQuestIds);

            var loaded = new VillageLedger();
            loaded.Reset(data);
            Assert.IsFalse(loaded.TryComplete(VillageQuestIds.SoiVatGocGao));
            loaded.Reset(new SaveData());
            Assert.IsFalse(loaded.IsCompleted(VillageQuestIds.SoiVatGocGao));
        }

        [Test]
        public void Ledger_MaxHealthBonusIsCapped()
        {
            Assert.AreEqual(110, VillageLedger.RaiseMaxHealth(100, 10, 150));
            Assert.AreEqual(150, VillageLedger.RaiseMaxHealth(145, 10, 150));
            Assert.AreEqual(160, VillageLedger.RaiseMaxHealth(160, 10, 150));
        }
    }
}
