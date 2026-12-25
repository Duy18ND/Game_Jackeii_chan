using NUnit.Framework;

namespace HacHo.Tests
{
    public class M4VfxTests
    {
        [Test]
        public void Pool_NeverExceedsCapacity_AndStealsOldestOfLowestPriority()
        {
            var pool = new VfxSlotPool(24);
            int first = pool.Acquire(1);
            for (int i = 0; i < 23; i++) pool.Acquire(2);
            Assert.AreEqual(24, pool.ActiveCount);

            int extra = pool.Acquire(2);
            Assert.AreEqual(24, pool.ActiveCount);
            Assert.IsFalse(pool.IsAlive(first), "lowest priority is replaced");
            Assert.IsTrue(pool.IsAlive(extra));
        }

        [Test]
        public void Pool_RefusesWhenEverythingIsMoreImportant()
        {
            var pool = new VfxSlotPool(2);
            int a = pool.Acquire(3);
            int b = pool.Acquire(3);
            Assert.AreEqual(0, pool.Acquire(1));
            Assert.IsTrue(pool.IsAlive(a) && pool.IsAlive(b));
        }

        [Test]
        public void Pool_HandleIsStaleAfterReuse()
        {
            var pool = new VfxSlotPool(1);
            int a = pool.Acquire(1);
            pool.ReleaseSlot(VfxSlotPool.SlotOf(a));
            int b = pool.Acquire(1);
            Assert.IsFalse(pool.IsAlive(a));
            Assert.IsTrue(pool.IsAlive(b));
            Assert.IsFalse(pool.IsAlive(0));
        }

        [Test]
        public void Timeline_FramesFadeAndDuration()
        {
            Assert.AreEqual(0.2f, VfxTimeline.Duration(0f, 0.05f, 4), 1e-5f);
            Assert.AreEqual(0.9f, VfxTimeline.Duration(0.9f, 0.05f, 0), 1e-5f);
            Assert.AreEqual(3, VfxTimeline.FrameIndex(10f, 0.05f, 4, false));
            Assert.AreEqual(1, VfxTimeline.FrameIndex(0.26f, 0.05f, 4, true));
            Assert.AreEqual(0, VfxTimeline.FrameIndex(-1f, 0.05f, 4, false));
            Assert.AreEqual(1f, VfxTimeline.Alpha(0.5f, 0.6f, 1f), 1e-5f);
            Assert.AreEqual(0.5f, VfxTimeline.Alpha(0.8f, 0.6f, 1f), 1e-5f);
            Assert.AreEqual(0f, VfxTimeline.Alpha(1f, 0.6f, 1f), 1e-5f);
        }

        [Test]
        public void DrumPulses_FollowTheDrumBeats_AndCalmModeShowsOne()
        {
            Assert.AreEqual(3, DrumPulsePattern.Times(DrumCueType.VaoThe, false).Length);
            Assert.AreEqual(2, DrumPulsePattern.Times(DrumCueType.QuaNguy, false).Length);
            Assert.AreEqual(6, DrumPulsePattern.Times(DrumCueType.SapNga, false).Length);
            Assert.AreEqual(1, DrumPulsePattern.Times(DrumCueType.PhanThangBai, false).Length);
            Assert.AreEqual(1, DrumPulsePattern.Times(DrumCueType.SapNga, true).Length);
            Assert.AreEqual(0, DrumPulsePattern.Times(DrumCueType.None, false).Length);
        }

        [Test]
        public void ReducedFlashingSwitch_OverridesTheLibraryDefault()
        {
            VfxSettings.Reset();
            Assert.IsTrue(VfxSettings.Resolve(true));
            VfxSettings.ReducedFlashing = false;
            Assert.IsFalse(VfxSettings.Resolve(true));
            VfxSettings.Reset();
        }

        [Test]
        public void Rules_LandingDashGuardBreakAndWeaponBreak()
        {
            Assert.IsTrue(VfxRules.IsLanding(false, true, 0.3f, 0.15f));
            Assert.IsFalse(VfxRules.IsLanding(false, true, 0.05f, 0.15f));
            Assert.IsTrue(VfxRules.IsDashing(true, false, -9f, 6f, 1.25f));
            Assert.IsFalse(VfxRules.IsDashing(true, false, 6f, 6f, 1.25f));
            Assert.IsFalse(VfxRules.IsDashing(true, true, 9f, 6f, 1.25f));
            Assert.IsTrue(VfxRules.IsGuardBreak(true, false, true, true, false));
            Assert.IsFalse(VfxRules.IsGuardBreak(true, false, true, false, true));
            Assert.IsTrue(VfxRules.IsGuardBreak(true, false, false, false, true));
            Assert.IsTrue(VfxRules.IsWeaponBreak(true, 1, false, true, false));
            Assert.IsFalse(VfxRules.IsWeaponBreak(true, 1, false, false, false), "thrown");
            Assert.IsFalse(VfxRules.IsWeaponBreak(true, 1, false, true, true), "knocked away");
            Assert.IsFalse(VfxRules.IsWeaponBreak(true, 5, false, true, false));
        }

        [Test]
        public void Flecks_AreStableAndInRange()
        {
            for (int i = 0; i < 64; i++)
            {
                float h = FleckLayout.Hash(i, 1);
                Assert.That(h, Is.InRange(0f, 1f));
                Assert.AreEqual(h, FleckLayout.Hash(i, 1));
                Assert.That(FleckLayout.Glow(FleckLayout.Phase(123.4f, 1.4f, i)), Is.InRange(0f, 1f));
            }
        }
    }
}
