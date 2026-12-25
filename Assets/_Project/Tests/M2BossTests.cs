using System.Collections.Generic;
using NUnit.Framework;

namespace HacHo.Tests
{
    /// <summary>SPEC_M2 §2.6: attack picking, throw threshold, Tâm per ending, phase restart, minion cap.</summary>
    public class M2BossTests
    {
        private const int MaxHealth = 160;
        private const float Finish = 0.25f;

        private static BossPhase[] Phases() => new[]
        {
            new BossPhase { startHpRatio = 1f },
            new BossPhase { startHpRatio = 0.5f }
        };

        [Test]
        public void Picker_OpensWithTheFixedRound_ThenNeverRepeats()
        {
            var random = new System.Random(7);
            var picker = new StaffAttackPicker(n => random.Next(n));
            Assert.AreEqual(StaffAttackKind.QuetCon, picker.Next());
            Assert.AreEqual(StaffAttackKind.BoCon, picker.Next());
            StaffAttackKind last = picker.Next();
            Assert.AreEqual(StaffAttackKind.DamLao, last);

            var seen = new HashSet<StaffAttackKind>();
            for (int i = 0; i < 500; i++)
            {
                StaffAttackKind next = picker.Next();
                Assert.AreNotEqual(last, next);
                seen.Add(next);
                last = next;
            }
            Assert.AreEqual(3, seen.Count);
        }

        [Test]
        public void Picker_BreathesAfterThreeAttacks_EachRound()
        {
            var picker = new StaffAttackPicker(n => 0);
            for (int round = 0; round < 3; round++)
            {
                for (int i = 0; i < 3; i++)
                {
                    Assert.IsFalse(picker.IsRoundComplete(3));
                    picker.Next();
                }
                Assert.IsTrue(picker.IsRoundComplete(3));
                picker.StartRound();
            }
        }

        [Test]
        public void Picker_Reset_ShowsTheOpeningRoundAgain()
        {
            var picker = new StaffAttackPicker(n => 1);
            for (int i = 0; i < 5; i++) picker.Next();
            picker.Reset();
            Assert.IsFalse(picker.IsRoundComplete(3));
            Assert.AreEqual(StaffAttackKind.QuetCon, picker.Next());
        }

        [Test]
        public void Waves_FirstAtOnce_ThenEveryInterval()
        {
            var waves = new MinionWaveTimer();
            waves.Restart();
            Assert.AreEqual(2, waves.Tick(0.1f, 0, 15f, 2, 2));
            Assert.AreEqual(0, waves.Tick(14.9f, 0, 15f, 2, 2));
            Assert.AreEqual(2, waves.Tick(0.2f, 0, 15f, 2, 2));
        }

        [TestCase(0, 2)]
        [TestCase(1, 1)]
        [TestCase(2, 0)]
        [TestCase(3, 0)]
        public void Waves_NeverExceedTheCap(int present, int expected)
        {
            var waves = new MinionWaveTimer();
            waves.Restart();
            Assert.AreEqual(expected, waves.Tick(0.1f, present, 15f, 2, 2));
        }

        [Test]
        public void Waves_SkipAFullWave_InsteadOfWaitingForRoom()
        {
            var waves = new MinionWaveTimer();
            waves.Restart();
            Assert.AreEqual(0, waves.Tick(0.1f, 2, 15f, 2, 2));
            Assert.AreEqual(0, waves.Tick(1f, 0, 15f, 2, 2));
        }

        [Test]
        public void Gate_BlocksHalfASecondAfterAMinionAttack()
        {
            var gate = new MinionAttackGate();
            Assert.IsTrue(gate.CanBossAttack(0.5f));
            gate.Tick(0.1f, true);
            Assert.IsFalse(gate.CanBossAttack(0.5f));
            gate.Tick(0.4f, false);
            Assert.IsFalse(gate.CanBossAttack(0.5f));
            gate.Tick(0.2f, false);
            Assert.IsTrue(gate.CanBossAttack(0.5f));
        }

        [TestCase(81, GaDauLinhStage.Phase1)]
        [TestCase(80, GaDauLinhStage.Phase2)]
        [TestCase(20, GaDauLinhStage.Phase2)] // a huge hit still plays the shout first
        public void Stage_FromPhase1(int health, GaDauLinhStage expected)
        {
            int phase = BossPhaseCalculator.GetPhaseIndex(health, MaxHealth, Phases());
            Assert.AreEqual(expected, GaDauLinhRules.NextStage(GaDauLinhStage.Phase1, phase, health, MaxHealth, Finish));
        }

        [TestCase(41, GaDauLinhStage.Phase2)]
        [TestCase(40, GaDauLinhStage.Phase2)]
        [TestCase(39, GaDauLinhStage.StaffThrown)]
        public void Stage_ThrowsTheStaffUnderAQuarter(int health, GaDauLinhStage expected)
        {
            Assert.AreEqual(expected, GaDauLinhRules.NextStage(GaDauLinhStage.Phase2, 1, health, MaxHealth, Finish));
        }

        [Test]
        public void Restart_ReturnsToTheStartOfTheCurrentPhase_WithTheStaff()
        {
            int phase = BossPhaseCalculator.GetPhaseIndex(30, MaxHealth, Phases());
            int health = BossPhaseCalculator.GetPhaseStartHealth(MaxHealth, Phases()[phase].startHpRatio);
            GaDauLinhStage stage = GaDauLinhRules.StageAtPhaseStart(phase);
            Assert.AreEqual(80, health);
            Assert.AreEqual(GaDauLinhStage.Phase2, stage);
            Assert.AreEqual(stage, GaDauLinhRules.NextStage(stage, phase, health, MaxHealth, Finish));
            Assert.AreEqual(GaDauLinhStage.Phase1, GaDauLinhRules.StageAtPhaseStart(0));
        }

        [TestCase(160, GrappleThrowOutcome.NotFinished)]
        [TestCase(41, GrappleThrowOutcome.NotFinished)]
        [TestCase(40, GrappleThrowOutcome.SpareBoss)]
        [TestCase(1, GrappleThrowOutcome.SpareBoss)]
        public void Throw_WinsOnlyAtOrUnderAQuarter(int health, GrappleThrowOutcome expected)
        {
            Assert.AreEqual(expected, GaDauLinhRules.ResolveThrow(health, MaxHealth, Finish));
        }

        [Test]
        public void Grab_OnlyWorksInOpenings()
        {
            var open = new[] { GaDauLinhState.Breathing, GaDauLinhState.LostStance, GaDauLinhState.GrabMissed };
            foreach (GaDauLinhState state in System.Enum.GetValues(typeof(GaDauLinhState)))
            {
                Assert.AreEqual(System.Array.IndexOf(open, state) >= 0, GaDauLinhRules.IsOpen(state), state.ToString());
            }
        }

        [TestCase(GaDauLinhState.Shouting, true)]
        [TestCase(GaDauLinhState.KnockedDown, true)]
        [TestCase(GaDauLinhState.Kneeling, true)]
        [TestCase(GaDauLinhState.Breathing, false)]
        [TestCase(GaDauLinhState.Startup, false)]
        [TestCase(GaDauLinhState.GrabMissed, false)]
        public void Hits_PassThroughWhileShoutingFallenOrKneeling(GaDauLinhState state, bool expected)
        {
            Assert.AreEqual(expected, GaDauLinhRules.IgnoresHits(state));
        }

        [Test]
        public void StageChange_NeverCutsAShoutFallGrappleOrDefeat()
        {
            Assert.IsFalse(GaDauLinhRules.CanBeInterrupted(GaDauLinhState.Shouting));
            Assert.IsFalse(GaDauLinhRules.CanBeInterrupted(GaDauLinhState.KnockedDown));
            Assert.IsFalse(GaDauLinhRules.CanBeInterrupted(GaDauLinhState.Grappled));
            Assert.IsFalse(GaDauLinhRules.CanBeInterrupted(GaDauLinhState.Kneeling));
            Assert.IsFalse(GaDauLinhRules.CanBeInterrupted(GaDauLinhState.Dead));
            Assert.IsTrue(GaDauLinhRules.CanBeInterrupted(GaDauLinhState.Active));
        }

        [Test]
        public void Hitboxes_MatchTheirCounter()
        {
            Assert.AreEqual(AttackHeight.Cao, GaDauLinhAttackSpecs.QuetCon.Height);
            Assert.GreaterOrEqual(GaDauLinhAttackSpecs.QuetCon.HitboxBottom, GaDauLinhAttackSpecs.HighMinBottom);
            Assert.AreEqual(3.0f, GaDauLinhAttackSpecs.QuetCon.Reach, 0.001f);

            Assert.AreEqual(AttackHeight.Thap, GaDauLinhAttackSpecs.DamLao.Height);
            Assert.LessOrEqual(GaDauLinhAttackSpecs.DamLao.HitboxTop, GaDauLinhAttackSpecs.LowMaxTop);

            Assert.AreEqual(AttackHeight.Giua, GaDauLinhAttackSpecs.BoCon.Height);
            Assert.IsTrue(GaDauLinhAttackSpecs.BoCon.IsHeavy);
            Assert.AreEqual(2.4f, GaDauLinhAttackSpecs.BoCon.Reach, 0.001f);
        }
    }
}
