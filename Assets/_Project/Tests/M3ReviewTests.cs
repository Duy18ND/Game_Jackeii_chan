using NUnit.Framework;

namespace HacHo.Tests
{
    public class M3ReviewTests
    {
        [Test]
        public void AreaCut_RequestWhileBlackSwapsWithinTheSameCut()
        {
            var cut = new AreaCutSequence(0.2f, 0.2f, 0.2f);
            cut.Request(1);
            Assert.AreEqual(1, cut.Tick(0.25f)); // fully black, area 1 shown

            cut.Request(0); // walked back during the hold
            Assert.AreEqual(0, cut.Tick(0.05f));
            Assert.AreEqual(1f, cut.Darkness);
            Assert.AreEqual(-1, cut.Tick(0.05f)); // swapped once only
        }

        // Man1 road screen 1: centre 188, start hut 173, saved at its right end 198.
        [TestCase(173f, false)]
        [TestCase(198f, true)]
        [TestCase(265f, true)]
        public void Arena_ContinueSkipsOnlyArenasBehindTheCheckpoint(float checkpointX, bool skipped)
        {
            Assert.AreEqual(skipped, CombatArenaSection.IsBehindCheckpoint(checkpointX, 188f));
        }
    }
}
