using System;
using System.IO;
using System.Runtime.CompilerServices;
using NUnit.Framework;

namespace HacHo.Tests
{
    /// <summary>M4-07: audio rules and the generated WAV files.</summary>
    public class M4AudioTests
    {
        private static string AudioDir([CallerFilePath] string here = "") =>
            Path.Combine(Path.GetDirectoryName(here), "..", "Audio");

        private static void AssertWav(string folder, string name)
        {
            string path = Path.Combine(AudioDir(), folder, name + ".wav");
            Assert.IsTrue(File.Exists(path), path);
            byte[] data = File.ReadAllBytes(path);
            Assert.AreEqual(1, BitConverter.ToInt16(data, 22), name + " channels");
            Assert.AreEqual(44100, BitConverter.ToInt32(data, 24), name + " rate");
            Assert.AreEqual(16, BitConverter.ToInt16(data, 34), name + " bits");
        }

        [Test]
        public void EveryId_HasAGeneratedFile()
        {
            foreach (SfxId id in Enum.GetValues(typeof(SfxId)))
            {
                if (id != SfxId.None) AssertWav(AudioFileNames.IsDrum(id) ? "Drum" : "Sfx", AudioFileNames.For(id));
            }
            foreach (MusicId id in Enum.GetValues(typeof(MusicId)))
            {
                if (id != MusicId.None) AssertWav("Music", AudioFileNames.For(id));
            }
            foreach (AmbienceId id in Enum.GetValues(typeof(AmbienceId)))
            {
                if (id != AmbienceId.None) AssertWav("Ambience", AudioFileNames.For(id));
            }
        }

        [Test]
        public void DrumFileNames_MatchTheCueIds()
        {
            Assert.AreEqual("drum_" + DrumCueType.VaoThe.ToCueId(), AudioFileNames.For(SfxId.DrumVaoThe));
            Assert.AreEqual("drum_" + DrumCueType.SapNga.ToCueId(), AudioFileNames.For(SfxId.DrumSapNga));
            Assert.AreEqual("drum_" + DrumCueType.QuaNguy.ToCueId(), AudioFileNames.For(SfxId.DrumQuaNguy));
            Assert.AreEqual("drum_" + DrumCueType.PhanThangBai.ToCueId(), AudioFileNames.For(SfxId.DrumPhanThangBai));
        }

        [Test]
        public void Throttle_LimitsIntervalAndVoices()
        {
            var throttle = new SfxThrottle();
            Assert.IsTrue(throttle.TryAcquire(SfxId.Coin, 0f, 1f, 0.1f, 2));
            Assert.IsFalse(throttle.TryAcquire(SfxId.Coin, 0.05f, 1f, 0.1f, 2), "too soon");
            Assert.IsTrue(throttle.TryAcquire(SfxId.Coin, 0.2f, 1f, 0.1f, 2));
            Assert.IsFalse(throttle.TryAcquire(SfxId.Coin, 0.4f, 1f, 0.1f, 2), "both voices busy");
            Assert.IsTrue(throttle.TryAcquire(SfxId.Eat, 0.4f, 1f, 0.1f, 2), "other sounds are separate");
            Assert.IsTrue(throttle.TryAcquire(SfxId.Coin, 1.05f, 1f, 0.1f, 2), "first voice ended");
        }

        [Test]
        public void Arbiter_PlaysTheHighestRequest_AndFallsBack()
        {
            var arbiter = new MusicArbiter();
            object arena = new object(), boss = new object();
            Assert.AreEqual(MusicId.Festival, arbiter.Current);
            arbiter.Request(boss, MusicId.Boss);
            arbiter.Request(arena, MusicId.Fight);
            Assert.AreEqual(MusicId.Boss, arbiter.Current);
            arbiter.Release(boss);
            Assert.AreEqual(MusicId.Fight, arbiter.Current);
            arbiter.Release(arena);
            arbiter.Release(arena);
            Assert.AreEqual(MusicId.Festival, arbiter.Current);
        }

        [Test]
        public void Duck_ReachesTheDuckGain_AndRecoversFully()
        {
            float gain = 1f;
            for (int i = 0; i < 60; i++) gain = MusicMix.Duck(gain, true, 0.35f, 0.08f, 0.5f, 1f / 60f);
            Assert.AreEqual(0.35f, gain, 1e-5f);
            for (int i = 0; i < 60; i++) gain = MusicMix.Duck(gain, false, 0.35f, 0.08f, 0.5f, 1f / 60f);
            Assert.AreEqual(1f, gain, 1e-5f);
        }

        [Test]
        public void Crossfade_KeepsEqualPower()
        {
            for (float p = 0f; p <= 1f; p += 0.25f)
            {
                float a = MusicMix.FadeIn(p), b = MusicMix.FadeOut(p);
                Assert.AreEqual(1f, a * a + b * b, 1e-5f);
            }
            Assert.AreEqual(1f, MusicMix.Advance(0f, 0.1f, 0f));
        }

        [Test]
        public void Volumes_AreClampedAndMultiplied()
        {
            AudioVolumes.Reset();
            AudioVolumes.Master = 0.5f;
            AudioVolumes.Music = 2f;
            AudioVolumes.Drum = -1f;
            Assert.AreEqual(0.5f, AudioVolumes.MusicOutput, 1e-6f);
            Assert.AreEqual(0f, AudioVolumes.DrumOutput, 1e-6f);
            AudioVolumes.Reset();
        }

        [Test]
        public void HitSounds_FollowTheOutcome()
        {
            Assert.AreEqual(SfxId.ParryClack, FighterSoundRules.ForHit(true, true, false, true, false));
            Assert.AreEqual(SfxId.GuardBreak, FighterSoundRules.ForHit(true, false, true, true, false));
            Assert.AreEqual(SfxId.GuardBlock, FighterSoundRules.ForHit(true, false, false, false, true));
            Assert.AreEqual(SfxId.WeaponHit, FighterSoundRules.ForHit(false, false, false, false, true));
            Assert.AreEqual(SfxId.PunchHeavy, FighterSoundRules.ForHit(false, false, false, true, false));
            Assert.IsTrue(FighterSoundRules.IsWeaponAttack("gay_tre_nhe", false));
            Assert.IsFalse(FighterSoundRules.IsWeaponAttack("nhe_1", false));
            Assert.IsTrue(FighterSoundRules.IsSpecialAttack("ho_khieu"));
        }

        [Test]
        public void LostWeapon_BreakThrowOrKnockedAway()
        {
            Assert.AreEqual(SfxId.WeaponBreak, FighterSoundRules.ForWeaponLost(1, true, false));
            Assert.AreEqual(SfxId.WeaponThrow, FighterSoundRules.ForWeaponLost(1, false, false));
            Assert.AreEqual(SfxId.WeaponHit, FighterSoundRules.ForWeaponLost(5, false, true));
        }
    }
}
