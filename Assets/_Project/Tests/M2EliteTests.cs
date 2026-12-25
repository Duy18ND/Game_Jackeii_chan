using NUnit.Framework;

namespace HacHo.Tests
{
    /// <summary>SPEC_M2 §1: rules shared by bosses and sub-bosses.</summary>
    public class M2EliteTests
    {
        private static AttackPatternStep[] Captain() => new[]
        {
            new AttackPatternStep { chainNext = true },
            new AttackPatternStep(),
            new AttackPatternStep(),
            new AttackPatternStep { chainNext = true },
            new AttackPatternStep()
        };

        [TestCase(40, 160, 0.25f, true)]
        [TestCase(41, 160, 0.25f, false)]
        [TestCase(35, 70, 0.5f, true)]
        [TestCase(36, 70, 0.5f, false)]
        public void Throw_FinishesOnlyAtOrUnderTheThreshold(int hp, int max, float ratio, bool expected)
        {
            Assert.AreEqual(expected, EliteRules.CanFinishByThrow(hp, max, ratio));
        }

        [TestCase(160, 20, 20)]
        [TestCase(15, 20, 14)]
        [TestCase(1, 20, 0)]
        public void ThrowDamage_NeverKills(int hp, int damage, int expected)
        {
            Assert.AreEqual(expected, EliteRules.ClampThrowDamage(hp, damage));
        }

        [Test]
        public void LightHits_DoNotFlinchOutsideTheBreath()
        {
            HitReaction r = EliteRules.ResolvePoise(new HitReaction(0.6f, 1f), false, false, 0f, false, 0.3f);
            Assert.AreEqual(0f, r.HitstunSeconds);
            Assert.AreEqual(0f, r.KnockbackScale);
        }

        [Test]
        public void HeavyHit_FlinchesExceptDuringActiveFrames()
        {
            Assert.AreEqual(0.3f, EliteRules.ResolvePoise(new HitReaction(0.6f, 1f), true, false, 0f, false, 0.3f).HitstunSeconds);
            Assert.AreEqual(0f, EliteRules.ResolvePoise(new HitReaction(0.6f, 1f), true, false, 0f, true, 0.3f).HitstunSeconds);
        }

        [Test]
        public void HitDuringBreath_NeverOutlastsTheBreath()
        {
            Assert.AreEqual(0.2f, EliteRules.ResolvePoise(new HitReaction(0.6f, 1f), false, true, 0.2f, false, 0.3f).HitstunSeconds);
        }

        [Test]
        public void Pattern_WrapsOncePerLoop()
        {
            var cursor = new AttackPatternCursor();
            for (int i = 0; i < 4; i++) Assert.IsFalse(cursor.Advance(5));
            Assert.IsTrue(cursor.Advance(5));
            Assert.AreEqual(0, cursor.Index);
        }

        [Test]
        public void InterruptedChain_DoesNotResumeInTheMiddle()
        {
            var cursor = new AttackPatternCursor();
            Assert.IsFalse(cursor.SkipChain(Captain()));
            Assert.AreEqual(2, cursor.Index);
            Assert.IsFalse(cursor.SkipChain(Captain()));
            Assert.AreEqual(3, cursor.Index);
            Assert.IsTrue(cursor.SkipChain(Captain()));
            Assert.AreEqual(0, cursor.Index);
        }

        [Test]
        public void PhaseRestart_UsesThePhaseThreshold()
        {
            Assert.AreEqual(80, BossPhaseCalculator.GetPhaseStartHealth(160, 0.5f));
            Assert.AreEqual(160, BossPhaseCalculator.GetPhaseStartHealth(160, 1f));
        }
    }
}
