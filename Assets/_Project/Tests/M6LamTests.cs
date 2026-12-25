using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace HacHo.Tests
{
    /// <summary>M6-01 and M6-04: Lam's movement and swords, the flashback games and the duel rules.</summary>
    public class M6LamTests
    {
        // --- Playable Lam ---

        [Test]
        public void AirJump_IsOnlyForFightersWithMoreThanOneJump()
        {
            Assert.IsFalse(MovementConfig.CanAirJump(maxJumps: 1, airJumpsUsed: 0));
            Assert.IsTrue(MovementConfig.CanAirJump(maxJumps: 2, airJumpsUsed: 0));
            Assert.IsFalse(MovementConfig.CanAirJump(maxJumps: 2, airJumpsUsed: 1));
        }

        [Test]
        public void MovementConfig_DefaultsToOneJump()
        {
            var config = ScriptableObject.CreateInstance<MovementConfig>();
            Assert.AreEqual(1, config.maxJumps);
            Object.DestroyImmediate(config);
        }

        [Test]
        public void TwinSwords_KeyKCutsInsteadOfThrowing_AndNeverBreak()
        {
            Assert.AreEqual(GrabInputAction.HeavyAttack, WeaponRules.ResolveGrabInput(true, WeaponThrowMode.HeavyAttack));
            Assert.AreEqual(GrabInputAction.Grapple, WeaponRules.ResolveGrabInput(false, WeaponThrowMode.HeavyAttack));
            Assert.IsFalse(WeaponRules.IsBroken(WeaponRules.ApplyWear(0, maxDurability: 0), maxDurability: 0));
        }

        [Test]
        public void WeaponSlot_DrawLock_SheathesAndBlocksDrawing()
        {
            var weapon = ScriptableObject.CreateInstance<WeaponDef>();
            var slot = new WeaponSlot();
            slot.Equip(weapon, 5, out _, out _);
            Assert.IsTrue(slot.IsDrawn);

            slot.SetDrawLocked(true);
            Assert.IsFalse(slot.IsDrawn);
            Assert.IsFalse(slot.ToggleDrawn());
            slot.Equip(weapon, 5, out _, out _);
            Assert.IsFalse(slot.IsDrawn);

            slot.SetDrawLocked(false);
            Assert.IsFalse(slot.IsDrawn, "unlocking must not draw by itself");
            Assert.IsTrue(slot.ToggleDrawn());
            Object.DestroyImmediate(weapon);
        }

        // --- Flashback ---

        [Test]
        public void StrawTrial_DefaultsNeedTheDoubleJump_Within90Seconds()
        {
            var settings = new StrawTrialSettings();
            Assert.AreEqual(90f, settings.timeLimitSeconds);
            Assert.IsTrue(settings.TallPostNeedsDoubleJump(2.5f));
            Assert.Less(settings.lowPostHeight, 2.5f);
        }

        [Test]
        public void StrawTrial_WinsOnTheLastDummy_AndKeepsTheBestTime()
        {
            var trial = new StrawTrial(new StrawTrialSettings());
            trial.Start(2);
            trial.Tick(40f);
            trial.Cut();
            Assert.AreEqual(StrawTrialState.Running, trial.State);
            trial.Cut();
            Assert.AreEqual(StrawTrialState.Won, trial.State);
            Assert.AreEqual(40f, trial.BestSeconds, 0.001f);

            trial.Start(1);
            trial.Tick(60f);
            trial.Cut();
            Assert.AreEqual(40f, trial.BestSeconds, 0.001f);
        }

        [Test]
        public void StrawTrial_TimesOut_AndCanBeRetried()
        {
            var trial = new StrawTrial(new StrawTrialSettings());
            trial.Start(3);
            trial.Tick(90f);
            Assert.AreEqual(StrawTrialState.TimedOut, trial.State);
            trial.Cut();
            Assert.AreEqual(0, trial.CutCount);
            trial.Start(3);
            Assert.AreEqual(90f, trial.RemainingSeconds);
            Assert.AreEqual(StrawTrialState.Running, trial.State);
        }

        [Test]
        public void MockFight_EndsWhenAllChildrenSit_OrLamIsTouchedOften()
        {
            var settings = new MockFightSettings { lamTouchLimit = 2 };
            var round = new MockFightRound(settings);
            round.Start(2);
            round.ChildSatDown();
            round.LamTouched();
            Assert.AreEqual(MockFightState.Running, round.State);
            round.ChildSatDown();
            Assert.AreEqual(MockFightState.LamWon, round.State);

            round.Start(2);
            round.LamTouched();
            round.LamTouched();
            Assert.AreEqual(MockFightState.ChildrenWon, round.State);
        }

        [Test]
        public void Playmate_WarnsBeforeEveryTap_AndWaitsForItsTurn()
        {
            var settings = new MockFightSettings();
            var child = new PlaymateMind(settings);
            child.Begin(0.1f);
            Assert.AreEqual(PlaymateState.Approach, child.Tick(0.2f, 5f, true));
            Assert.AreEqual(PlaymateState.Approach, child.Tick(0.2f, 1f, mayStrike: false));
            Assert.AreEqual(PlaymateState.Raise, child.Tick(0.2f, 1f, mayStrike: true));
            Assert.AreEqual(PlaymateState.Raise, child.Tick(settings.raiseSeconds * 0.5f, 1f, true));
            Assert.AreEqual(PlaymateState.Swing, child.Tick(settings.raiseSeconds, 1f, true));
            Assert.AreEqual(PlaymateState.Rest, child.Tick(settings.swingSeconds, 1f, true));
        }

        [Test]
        public void Playmate_SitsDownAfterTwoSeparateTouches()
        {
            var child = new PlaymateMind(new MockFightSettings());
            child.Begin(0f);
            Assert.IsFalse(child.Touch());
            Assert.IsFalse(child.Touch(), "a flurry counts once");
            Assert.AreEqual(1, child.Touches);
            child.Tick(1f, 5f, true);
            Assert.IsTrue(child.Touch());
            Assert.AreEqual(PlaymateState.SatDown, child.State);
            Assert.AreEqual(PlaymateState.SatDown, child.Tick(10f, 1f, true));
        }

        [Test]
        public void FlashbackProgress_AcceptsAnyOrder()
        {
            var progress = new FlashbackProgress();
            progress.Complete(FlashbackStep.MockFight);
            progress.Complete(FlashbackStep.StrawTrial);
            Assert.AreEqual(FlashbackStep.CopyPage, progress.Next);
            Assert.IsFalse(progress.IsComplete);
            progress.Complete(FlashbackStep.CopyPage);
            Assert.IsTrue(progress.IsComplete);
        }

        // --- Duel ---

        [Test]
        public void Stance_ReachesZeroOnce_AndNeverGoesBelow()
        {
            var duel = new LamDuelProgress(100, 60f);
            Assert.IsFalse(duel.LoseStance(30));
            Assert.AreEqual(70, duel.Stance);
            Assert.IsTrue(duel.LoseStance(500));
            Assert.AreEqual(0, duel.Stance);
            Assert.IsFalse(duel.LoseStance(10));
        }

        [Test]
        public void PhaseTwo_StartsAfterASurvivedStagger_WithFullStance()
        {
            var duel = new LamDuelProgress(100, 60f);
            duel.LoseStance(100);
            Assert.AreEqual(1, duel.Phase);
            duel.SurviveStagger();
            Assert.AreEqual(2, duel.Phase);
            Assert.AreEqual(100, duel.Stance);
        }

        [Test]
        public void PhaseTwo_StartsAfterSixtySeconds_KeepingStance()
        {
            var duel = new LamDuelProgress(100, 60f);
            duel.LoseStance(40);
            duel.Tick(59f);
            Assert.IsFalse(duel.PhaseOneTimedOut);
            duel.Tick(1f);
            Assert.IsTrue(duel.PhaseOneTimedOut);
            duel.EnterPhaseTwo();
            Assert.IsFalse(duel.PhaseOneTimedOut);
            Assert.AreEqual(60, duel.Stance);
        }

        [Test]
        public void Restart_KeepsThePhase_ButANewFightDoesNot()
        {
            var duel = new LamDuelProgress(100, 60f);
            duel.EnterPhaseTwo();
            duel.LoseStance(50);
            duel.RestartPhase();
            Assert.AreEqual(2, duel.Phase);
            Assert.AreEqual(100, duel.Stance);
            duel.ResetFight();
            Assert.AreEqual(1, duel.Phase);
        }

        [Test]
        public void Lam_CanBeGrabbedOnlyWhileStaggered()
        {
            foreach (LamBossState state in System.Enum.GetValues(typeof(LamBossState)))
            {
                Assert.AreEqual(state == LamBossState.Staggered, LamDuelRules.CanBeGrabbed(state), state.ToString());
            }
        }

        [Test]
        public void Duel_StartsOver_OnlyWhenTruongWasThrown()
        {
            Assert.IsTrue(LamDuelRules.TruongWasThrown(lamGrabbed: true, 50, 50));
            Assert.IsTrue(LamDuelRules.TruongWasThrown(lamGrabbed: false, 50, 38));
            Assert.IsFalse(LamDuelRules.TruongWasThrown(lamGrabbed: false, 50, 50));
        }

        [Test]
        public void Lunge_StopsInFrontOfTruong()
        {
            Assert.AreEqual(0.45f, LamDuelRules.ClampStep(1.5f, 1.05f, 2f), 0.001f);
            Assert.AreEqual(0.5f, LamDuelRules.ClampStep(3f, 1.05f, 0.5f), 0.001f);
            Assert.AreEqual(0f, LamDuelRules.ClampStep(0.6f, 1.05f, 0.5f), 0.001f);
        }

        [Test]
        public void MovePicker_ShowsEveryMoveFirst_ThenNeverRepeats()
        {
            var random = new System.Random(3);
            var picker = new LamMovePicker(n => random.Next(n));
            var seen = new HashSet<LamMoveKind>();
            LamMoveKind last = LamMoveKind.Nam;
            for (int i = 0; i < LamMovePicker.KindCount; i++) seen.Add(last = picker.Next());
            Assert.AreEqual(LamMovePicker.KindCount, seen.Count);

            for (int i = 0; i < 300; i++)
            {
                LamMoveKind next = picker.Next();
                Assert.AreNotEqual(last, next);
                last = next;
            }
        }

        [Test]
        public void SwordChain_HasFiveCuts_AndOnlyTheFifthIsRed()
        {
            StaffAttackSpec[] chain = LamAttackSpecs.SwordChain;
            Assert.AreEqual(5, chain.Length);
            for (int i = 0; i < 4; i++) Assert.AreEqual(AttackHeight.Giua, chain[i].Height);
            Assert.AreEqual(AttackHeight.ChopDo, chain[4].Height);
            Assert.IsTrue(CombatCalculator.CanParryHeight(chain[4].Height));
            Assert.IsFalse(CombatCalculator.CanNormalGuardHeight(chain[4].Height));
        }

        [Test]
        public void FifthCut_LeavesTimeToLetGoOfGuardAndParry()
        {
            const int parryLockoutFrames = 20;
            const int reactionFrames = 12;
            Assert.GreaterOrEqual(LamAttackSpecs.SwordChain[4].StartupFrames, parryLockoutFrames + reactionFrames);
        }

        [Test]
        public void HoViTao_IsLow_AndAJumpClearsIt()
        {
            Assert.AreEqual(AttackHeight.Thap, LamAttackSpecs.HoViTao.Height);
            Assert.LessOrEqual(LamAttackSpecs.HoViTao.HitboxTop, GaDauLinhAttackSpecs.LowMaxTop);
        }
    }
}
