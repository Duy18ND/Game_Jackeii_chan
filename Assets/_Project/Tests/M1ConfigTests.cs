using NUnit.Framework;
using UnityEngine;

namespace HacHo.Tests
{
    /// <summary>Pins the defaults of balance numbers moved out of code to their previous literal values.</summary>
    public class M1ConfigTests
    {
        [Test]
        public void EnemyBrainTuning_DefaultsMatchPreviousLiterals()
        {
            var cfg = ScriptableObject.CreateInstance<EnemyDef>();
            Assert.That(cfg.tuning.minSpawnCooldownSeconds, Is.EqualTo(0.45f));
            Assert.That(cfg.tuning.maxSpawnCooldownSeconds, Is.EqualTo(0.95f));
            Assert.That(cfg.tuning.interruptedCooldownSeconds, Is.EqualTo(0.55f));
            Assert.That(cfg.tuning.staggeredCooldownSeconds, Is.EqualTo(0.6f));
            Assert.That(cfg.tuning.grappleReleaseCooldownSeconds, Is.EqualTo(0.8f));
            Assert.That(cfg.tuning.missedLungeRecoverySeconds, Is.EqualTo(0.4f));
            Assert.That(cfg.tuning.retreatSpeedScale, Is.EqualTo(0.85f));
            Assert.That(cfg.tuning.waitSlotSpacingPadding, Is.EqualTo(1.2f));
            Assert.That(cfg.tuning.waitSlotBackOffScale, Is.EqualTo(0.35f));
            Assert.That(cfg.tuning.feintReactionRange, Is.EqualTo(4.2f));
            Assert.That(cfg.tuning.feintBehindTolerance, Is.EqualTo(0.5f));
            Assert.That(cfg.tuning.guardDamageReduction, Is.EqualTo(0.8f));
            Assert.That(cfg.tuning.thrownKnockbackSpeed, Is.EqualTo(5.5f));
            Assert.That(cfg.tuning.grappleReleaseKnockbackSpeed, Is.EqualTo(4.5f));
            Assert.That(cfg.tuning.surrenderedHitKnockbackSpeed, Is.EqualTo(5f));
            Assert.That(cfg.tuning.surrenderedHitHitstunSeconds, Is.EqualTo(0.3f));
            Assert.That(cfg.tuning.fleeDurationSeconds, Is.EqualTo(2.6f));
            Assert.That(cfg.tuning.mudSpawnOffset, Is.EqualTo(new Vector2(0.8f, 1.75f)));
            Object.DestroyImmediate(cfg);
        }

        [Test]
        public void GrappleConfig_NewDefaultsMatchPreviousLiterals()
        {
            var cfg = ScriptableObject.CreateInstance<GrappleConfig>();
            Assert.That(cfg.grabMaxVerticalOffset, Is.EqualTo(1.35f));
            Assert.That(cfg.grabBehindTolerance, Is.EqualTo(0.35f));
            Assert.That(cfg.probeRadiusPadding, Is.EqualTo(1.2f));
            Assert.That(cfg.probeCenterOffset, Is.EqualTo(new Vector2(0.4f, 1.4f)));
            Assert.That(cfg.enemyGrabAdvantagePenalty, Is.EqualTo(0.1f));
            Assert.That(cfg.throwScreenShakeSeconds, Is.EqualTo(0.16f));
            Assert.That(cfg.thrownHitstunSeconds, Is.EqualTo(0.45f));
            Assert.That(cfg.thrownScreenShakeIntensity, Is.EqualTo(0.12f));
            Assert.That(cfg.thrownScreenShakeSeconds, Is.EqualTo(0.14f));
            Object.DestroyImmediate(cfg);
        }

        [Test]
        public void InnerEnergyConfig_QiPotionBoostDefaults()
        {
            var cfg = ScriptableObject.CreateInstance<InnerEnergyConfig>();
            Assert.That(cfg.qiPotionBoostMultiplier, Is.EqualTo(1.5f));
            Assert.That(cfg.qiPotionBoostSeconds, Is.EqualTo(30f));
            Object.DestroyImmediate(cfg);
        }

        [Test]
        public void MovementConfig_KnockbackDecelerationDefault()
        {
            var cfg = ScriptableObject.CreateInstance<MovementConfig>();
            Assert.That(cfg.knockbackDeceleration, Is.EqualTo(18f));
            Object.DestroyImmediate(cfg);
        }

        [Test]
        public void HealthComponent_HitReactionDefaultsMatchPreviousLiterals()
        {
            var go = new GameObject("health");
            var health = go.AddComponent<HealthComponent>();
            Assert.That(health.ParryHitstopFrames, Is.EqualTo(4));
            Assert.That(health.ParryShakeIntensity, Is.EqualTo(0.06f));
            Assert.That(health.ParryShakeSeconds, Is.EqualTo(0.08f));
            Assert.That(health.HitShakeSeconds, Is.EqualTo(0.14f));
            Assert.That(health.GuardedKnockbackScale, Is.EqualTo(0.4f));
            Assert.That(health.FallbackGuardBreakStunSeconds, Is.EqualTo(0.75f));
            Object.DestroyImmediate(go);
        }

        [Test]
        public void QiPotion_ParameterlessCallReadsBoostFromConfig()
        {
            var cfg = ScriptableObject.CreateInstance<InnerEnergyConfig>();
            cfg.qiPotionBoostMultiplier = 2f;
            var go = new GameObject("qi");
            var energy = go.AddComponent<InnerEnergy>();
            energy.Configure(cfg);

            energy.AddFromQiPotion();

            Assert.That(energy.GainMultiplier, Is.EqualTo(2f));
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(cfg);
        }
    }
}
