using NUnit.Framework;

namespace HacHo.Tests
{
    /// <summary>AreaCrossfade.ComputeWeights: which far layers of màn 1 show for a camera X.</summary>
    public class ArtCrossfadeTests
    {
        // Two joints: fade 10..20 and 40..50, three areas.
        private static readonly float[] Start = { 10f, 40f };
        private static readonly float[] End = { 20f, 50f };

        private static float[] Weights(float x, int steps = 0)
        {
            var w = new float[3];
            AreaCrossfade.ComputeWeights(x, Start, End, steps, w);
            return w;
        }

        [Test]
        public void InsideAnArea_OnlyThatAreaShows()
        {
            Assert.That(Weights(0f), Is.EqualTo(new[] { 1f, 0f, 0f }));
            Assert.That(Weights(30f), Is.EqualTo(new[] { 0f, 1f, 0f }));
            Assert.That(Weights(99f), Is.EqualTo(new[] { 0f, 0f, 1f }));
        }

        [Test]
        public void AcrossAJoint_WeightsSumToOne()
        {
            float[] w = Weights(15f);
            Assert.That(w[0], Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(w[1], Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(w[2], Is.EqualTo(0f));
        }

        [Test]
        public void Steps_QuantiseTheFade()
        {
            float[] w = Weights(12f, 4); // t = 0.2 rounds to 0.25
            Assert.That(w[1], Is.EqualTo(0.25f).Within(1e-5f));
            Assert.That(w[0], Is.EqualTo(0.75f).Within(1e-5f));
        }

        [Test]
        public void MissingJoints_LastListedAreaStaysOn()
        {
            var w = new float[3];
            AreaCrossfade.ComputeWeights(100f, new[] { 10f }, new[] { 20f }, 0, w);
            Assert.That(w, Is.EqualTo(new[] { 0f, 1f, 0f }));
        }

        [Test]
        public void HardCut_StartEqualsEnd_SwitchesAtTheSplit()
        {
            var w = new float[2];
            AreaCrossfade.ComputeWeights(65.9f, new[] { 66f }, new[] { 66f }, 0, w);
            Assert.That(w, Is.EqualTo(new[] { 1f, 0f }));
            AreaCrossfade.ComputeWeights(66.1f, new[] { 66f }, new[] { 66f }, 0, w);
            Assert.That(w, Is.EqualTo(new[] { 0f, 1f }));
        }

        [Test]
        public void AreaIndexAt_SplitsJointsInTheMiddle()
        {
            Assert.That(AreaCrossfade.AreaIndexAt(14f, Start, End, 3), Is.EqualTo(0));
            Assert.That(AreaCrossfade.AreaIndexAt(16f, Start, End, 3), Is.EqualTo(1));
            Assert.That(AreaCrossfade.AreaIndexAt(60f, Start, End, 3), Is.EqualTo(2));
        }

        [Test]
        public void Cut_GoesBlackSwapsOnceThenClears()
        {
            var cut = new AreaCutSequence(0.2f, 0.1f, 0.2f);
            cut.Request(3);
            Assert.That(cut.Tick(0.1f), Is.EqualTo(-1));
            Assert.That(cut.Darkness, Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(cut.Tick(0.11f), Is.EqualTo(3), "swap happens when fully black");
            Assert.That(cut.Darkness, Is.EqualTo(1f));
            Assert.That(cut.Tick(0.11f), Is.EqualTo(-1), "swap only once");
            cut.Tick(0.25f);
            Assert.That(cut.Darkness, Is.EqualTo(0f));
            Assert.That(cut.IsRunning, Is.False);
        }

        [Test]
        public void Cut_NewRequestWhileFadingIn_GoesDarkAgainFromCurrentLevel()
        {
            var cut = new AreaCutSequence(0.2f, 0f, 0.2f);
            cut.Request(1);
            cut.Tick(0.25f); // black, swap to 1
            cut.Tick(0.01f); // hold over
            cut.Tick(0.1f);  // half way back in
            float before = cut.Darkness;
            cut.Request(2);
            Assert.That(cut.Current, Is.EqualTo(AreaCutSequence.Phase.FadingOut));
            Assert.That(cut.Tick(0f), Is.EqualTo(-1));
            Assert.That(cut.Darkness, Is.EqualTo(before).Within(1e-4f));
        }
    }
}
