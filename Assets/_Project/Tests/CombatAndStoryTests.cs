using NUnit.Framework;

namespace HacHo.Tests
{
    /// <summary>
    /// M0-10 EditMode tests covering GDD v2 rules:
    /// damage scaling + guard reduction, directional guard (back hit), height rules (Cao/Giua/Thap/Nam/ChopDo),
    /// parry window + 20-frame anti-spam lockout, Guard Stamina drain, Charge threshold (15f -> 40f, 10..16 dmg),
    /// Tâm tracker, and 3-ending selection.
    /// </summary>
    public class CombatAndStoryTests
    {
        [Test]
        public void DamageCalculation_AppliesDifficultyMultiplierAndGuardReduction()
        {
            Assert.AreEqual(6, CombatCalculator.CalculateDamage(10, true, 0.6f, false, 0.8f));
            Assert.AreEqual(10, CombatCalculator.CalculateDamage(10, true, 1.0f, false, 0.8f));
            Assert.AreEqual(13, CombatCalculator.CalculateDamage(10, true, 1.3f, false, 0.8f));

            // Guard reduces damage by 80%
            Assert.AreEqual(2, CombatCalculator.CalculateDamage(10, true, 1.0f, true, 0.8f));
            Assert.AreEqual(3, CombatCalculator.CalculateDamage(14, true, 1.0f, true, 0.8f));

            // Player attacks ignore enemy difficulty multiplier
            Assert.AreEqual(12, CombatCalculator.CalculateDamage(12, false, 1.3f, false, 0.8f));
        }

        [Test]
        public void DirectionalGuard_BlocksFrontHitsAndRejectsBackHits()
        {
            // Defender facing right (+1), enemy attacking left (-1) -> Front hit
            Assert.IsTrue(CombatCalculator.IsHitFromFront(defenderFacing: 1, attackFacing: -1));
            // Defender facing left (-1), enemy attacking right (+1) -> Front hit
            Assert.IsTrue(CombatCalculator.IsHitFromFront(defenderFacing: -1, attackFacing: 1));
            // Same facing direction -> Attack came from behind -> NOT blockable
            Assert.IsFalse(CombatCalculator.IsHitFromFront(defenderFacing: 1, attackFacing: 1));
            Assert.IsFalse(CombatCalculator.IsHitFromFront(defenderFacing: -1, attackFacing: -1));
        }

        [Test]
        public void AttackHeightRules_EnforceCrouchDodgeGuardAndParry()
        {
            // Crouch dodges ONLY Cao
            Assert.IsTrue(CombatCalculator.CanCrouchDodge(AttackHeight.Cao));
            Assert.IsFalse(CombatCalculator.CanCrouchDodge(AttackHeight.Giua));
            Assert.IsFalse(CombatCalculator.CanCrouchDodge(AttackHeight.Thap));

            // Normal guard blocks Cao & Giua; cannot block Thap, Nam, ChopDo
            Assert.IsTrue(CombatCalculator.CanNormalGuardHeight(AttackHeight.Cao));
            Assert.IsTrue(CombatCalculator.CanNormalGuardHeight(AttackHeight.Giua));
            Assert.IsFalse(CombatCalculator.CanNormalGuardHeight(AttackHeight.Thap));
            Assert.IsFalse(CombatCalculator.CanNormalGuardHeight(AttackHeight.Nam));
            Assert.IsFalse(CombatCalculator.CanNormalGuardHeight(AttackHeight.ChopDo));

            // Parry works on Cao, Giua, and ChopDo (not Thap or Nam)
            Assert.IsTrue(CombatCalculator.CanParryHeight(AttackHeight.Cao));
            Assert.IsTrue(CombatCalculator.CanParryHeight(AttackHeight.Giua));
            Assert.IsTrue(CombatCalculator.CanParryHeight(AttackHeight.ChopDo));
            Assert.IsFalse(CombatCalculator.CanParryHeight(AttackHeight.Thap));
            Assert.IsFalse(CombatCalculator.CanParryHeight(AttackHeight.Nam));
        }

        [Test]
        public void ParryAntiSpam_LocksOutRePressWithin20Frames()
        {
            // 19 frames (~0.3167s) since releasing L -> locked out
            Assert.IsFalse(CombatCalculator.CanOpenParryWindow(19f / 60f, 20));
            // 20 frames (0.3333s) since releasing L -> allowed
            Assert.IsTrue(CombatCalculator.CanOpenParryWindow(20f / 60f, 20));
            Assert.IsTrue(CombatCalculator.CanOpenParryWindow(0.5f, 20));
        }

        [Test]
        public void ParryWindow_OpensOnlyOnFreshPressWhileAbleToGuard()
        {
            // Fresh press, able to guard, outside lockout -> window opens
            Assert.IsTrue(CombatCalculator.ShouldOpenParryWindow(true, 1f, 20));
            // L pressed during an attack/stun/air -> guard may start later, but no parry window
            Assert.IsFalse(CombatCalculator.ShouldOpenParryWindow(false, 1f, 20));
            // Re-press inside the 20-frame lockout -> no window even if able to guard
            Assert.IsFalse(CombatCalculator.ShouldOpenParryWindow(true, 10f / 60f, 20));
        }

        [Test]
        public void GuardConfig_DefaultsMatchGddV2()
        {
            var cfg = UnityEngine.ScriptableObject.CreateInstance<GuardConfig>();
            try
            {
                Assert.That(cfg.damageReduction, Is.EqualTo(0.8f).Within(0.0001f));
                Assert.That(cfg.maxGuardStamina, Is.EqualTo(100f).Within(0.0001f));
                Assert.That(cfg.lightHitCost, Is.EqualTo(10f).Within(0.0001f));
                Assert.That(cfg.heavyHitCost, Is.EqualTo(25f).Within(0.0001f));
                Assert.AreEqual(20, cfg.parryRePressLockoutFrames);
                Assert.That(cfg.parryStaggerSeconds, Is.EqualTo(0.6f).Within(0.0001f));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(cfg);
            }
        }

        [Test]
        public void GuardStaminaDrain_ScalesWithHitWeightAndDifficulty()
        {
            // Light (-10) & Heavy (-25) across Easy (0.7), Normal (1.0), Hard (1.3)
            Assert.That(CombatCalculator.CalculateGuardStaminaDrain(false, 10f, 25f, 0.7f), Is.EqualTo(7f).Within(0.01f));
            Assert.That(CombatCalculator.CalculateGuardStaminaDrain(false, 10f, 25f, 1.0f), Is.EqualTo(10f).Within(0.01f));
            Assert.That(CombatCalculator.CalculateGuardStaminaDrain(true, 10f, 25f, 1.0f), Is.EqualTo(25f).Within(0.01f));
            Assert.That(CombatCalculator.CalculateGuardStaminaDrain(true, 10f, 25f, 1.3f), Is.EqualTo(32.5f).Within(0.01f));
        }

        [Test]
        public void ChargeAttack_Threshold15FramesAndDamageScales10To16At40Frames()
        {
            Assert.IsFalse(CombatCalculator.HasCrossedChargeThreshold(15, 15));
            Assert.IsTrue(CombatCalculator.HasCrossedChargeThreshold(16, 15));

            Assert.AreEqual(10, CombatCalculator.CalculateChargeDamage(15, 15, 40, 10, 16));
            Assert.AreEqual(13, CombatCalculator.CalculateChargeDamage(28, 15, 40, 10, 16));
            Assert.AreEqual(16, CombatCalculator.CalculateChargeDamage(40, 15, 40, 10, 16));
            Assert.AreEqual(16, CombatCalculator.CalculateChargeDamage(60, 15, 40, 10, 16));
        }

        [Test]
        public void ParryWindow_MatchesDifficultyFrameCountsAt60Fps()
        {
            Assert.IsTrue(CombatCalculator.IsWithinParryWindow(0.16f, 10));
            Assert.IsFalse(CombatCalculator.IsWithinParryWindow(0.18f, 10));

            Assert.IsTrue(CombatCalculator.IsWithinParryWindow(0.10f, 6));
            Assert.IsFalse(CombatCalculator.IsWithinParryWindow(0.11f, 6));

            Assert.IsTrue(CombatCalculator.IsWithinParryWindow(0.06f, 4));
            Assert.IsFalse(CombatCalculator.IsWithinParryWindow(0.08f, 4));
        }

        [Test]
        public void TamTracker_AppliesEventsAndClampsToRange()
        {
            var tam = new TamTracker();
            Assert.AreEqual(50, tam.Score);
            Assert.AreEqual(TamTier.Medium, tam.Tier);

            for (int i = 0; i < 5; i++) tam.SpareEnemy();
            tam.SpareBoss();
            tam.RescueVillager();
            tam.RescueVillager();
            Assert.AreEqual(73, tam.Score);
            Assert.AreEqual(TamTier.High, tam.Tier);

            for (int i = 0; i < 8; i++) tam.HitSurrendered();
            Assert.AreEqual(33, tam.Score);
            Assert.AreEqual(TamTier.Low, tam.Tier);

            tam.Add(-500);
            Assert.AreEqual(0, tam.Score);
            tam.Add(500);
            Assert.AreEqual(100, tam.Score);
        }

        [Test]
        public void EndingEvaluator_SelectsCorrectEndingPerKetCucJson()
        {
            Assert.AreEqual(EndingEvaluator.TruyenQuyen, EndingEvaluator.Evaluate(9, TamTier.High, true));
            Assert.AreEqual(EndingEvaluator.HaiNgaDuong, EndingEvaluator.Evaluate(9, TamTier.High, false));
            Assert.AreEqual(EndingEvaluator.DongCuaVoDuong, EndingEvaluator.Evaluate(9, TamTier.Low, false));
            Assert.AreEqual(EndingEvaluator.DongCuaVoDuong, EndingEvaluator.Evaluate(5, TamTier.Low, false));
            Assert.AreEqual(EndingEvaluator.HaiNgaDuong, EndingEvaluator.Evaluate(8, TamTier.High, false));
            Assert.AreEqual(EndingEvaluator.HaiNgaDuong, EndingEvaluator.Evaluate(9, TamTier.Medium, false));
        }
    }
}
