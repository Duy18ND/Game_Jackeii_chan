using NUnit.Framework;

namespace HacHo.Tests
{
    /// <summary>SPEC_M2 §3: timing and shapes of Đội trưởng Bóng Gậy.</summary>
    public class M2CaptainTests
    {
        private const float FramesPerSecond = 60f;
        // MovementConfig defaults (SPEC_M2 §2.1 uses the same jump).
        private const float JumpHeight = 2.5f;
        private const float TimeToApex = 0.35f;
        private const float CrouchedHeight = 1.8f;

        [Test]
        public void SecondSweep_StartsInsidePostHitInvulnerability()
        {
            int gap = CaptainSpec.ChainedGapFrames(CaptainSpec.HighSweep, CaptainSpec.LowSweep);
            Assert.AreEqual(35, gap);
            Assert.LessOrEqual(gap, CaptainSpec.PlayerPostHitInvulnFrames);
        }

        [Test]
        public void HighSweep_PassesOverACrouch()
        {
            Assert.GreaterOrEqual(CaptainSpec.HighSweep.HitboxBottom, 2.0f);
            Assert.Greater(CaptainSpec.HighSweep.HitboxBottom, CrouchedHeight);
        }

        [Test]
        public void Jump_ClearsTheLowSweepActiveFrames()
        {
            Assert.LessOrEqual(CaptainSpec.LowSweep.HitboxTop, 0.8f);
            float airborne = CaptainSpec.SecondsAbove(CaptainSpec.LowSweep.HitboxTop, JumpHeight, TimeToApex);
            Assert.Greater(airborne * FramesPerSecond, CaptainSpec.LowSweep.Active);
        }

        [Test]
        public void SecondsAbove_IsZeroWhenTheJumpIsTooLow()
        {
            Assert.AreEqual(0f, CaptainSpec.SecondsAbove(3f, JumpHeight, TimeToApex));
        }

        [Test]
        public void Pattern_IsSweepsThrustSweepsThenBreath()
        {
            CaptainSpec.Strike[] strikes = CaptainSpec.PatternStrikes();
            bool[] chains = CaptainSpec.PatternChains();
            string[] expected = { "dt_quet_cao", "dt_quet_thap", "dt_thuc_gay", "dt_quet_cao", "dt_quet_thap" };
            Assert.AreEqual(expected.Length, strikes.Length);
            Assert.AreEqual(strikes.Length, chains.Length);

            var cursor = new AttackPatternCursor();
            for (int i = 0; i < strikes.Length; i++)
            {
                Assert.AreEqual(i, cursor.Index);
                Assert.AreEqual(expected[i], strikes[i].Id);
                Assert.AreEqual(strikes[i].Id == "dt_quet_cao", chains[i], "only the first sweep chains");
                bool breathes = cursor.Advance(strikes.Length);
                Assert.AreEqual(i == strikes.Length - 1, breathes);
            }

            Assert.AreEqual(1.2f, CaptainSpec.BreathSeconds);
        }

        [Test]
        public void ThrowFinishes_FromHalfHealth()
        {
            Assert.IsTrue(EliteRules.CanFinishByThrow(35, CaptainSpec.MaxHealth, CaptainSpec.ThrowFinishRatio));
            Assert.IsFalse(EliteRules.CanFinishByThrow(36, CaptainSpec.MaxHealth, CaptainSpec.ThrowFinishRatio));
        }
    }
}
