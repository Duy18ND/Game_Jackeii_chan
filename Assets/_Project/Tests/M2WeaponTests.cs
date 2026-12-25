using NUnit.Framework;
using UnityEngine;

namespace HacHo.Tests
{
    /// <summary>M2-01/02/03/08: weapon slot, K resolution, special move gates and boss phase thresholds.</summary>
    public class M2WeaponTests
    {
        private static WeaponDef MakeWeapon(int durability)
        {
            var weapon = ScriptableObject.CreateInstance<WeaponDef>();
            weapon.maxDurability = durability;
            return weapon;
        }

        [Test]
        public void WeaponSlot_BreaksWhenDurabilityReachesZero()
        {
            WeaponDef weapon = MakeWeapon(3);
            var slot = new WeaponSlot();
            slot.Equip(weapon, 0, out _, out _);
            Assert.AreEqual(3, slot.Durability);

            Assert.IsFalse(slot.ApplyHitWear());
            Assert.IsFalse(slot.ApplyHitWear());
            Assert.IsTrue(slot.ApplyHitWear());
            Assert.IsFalse(slot.HasWeapon);
            Assert.IsFalse(slot.IsDrawn);
            Object.DestroyImmediate(weapon);
        }

        [Test]
        public void WeaponSlot_UnbreakableWeaponNeverBreaks()
        {
            WeaponDef weapon = MakeWeapon(0);
            var slot = new WeaponSlot();
            slot.Equip(weapon, 0, out _, out _);
            for (int i = 0; i < 100; i++) Assert.IsFalse(slot.ApplyHitWear());
            Assert.IsTrue(slot.HasWeapon);
            Object.DestroyImmediate(weapon);
        }

        [Test]
        public void WeaponSlot_HoldsOneWeaponAndReturnsTheReplacedOne()
        {
            WeaponDef first = MakeWeapon(20);
            WeaponDef second = MakeWeapon(15);
            var slot = new WeaponSlot();
            Assert.IsFalse(slot.ToggleDrawn(), "Empty slot has nothing to draw.");

            slot.Equip(first, 0, out WeaponDef none, out _);
            Assert.IsNull(none);
            slot.ApplyHitWear();

            slot.Equip(second, 7, out WeaponDef replaced, out int replacedDurability);
            Assert.AreSame(first, replaced);
            Assert.AreEqual(19, replacedDurability);
            Assert.AreSame(second, slot.Weapon);
            Assert.AreEqual(7, slot.Durability);

            Assert.IsTrue(slot.ToggleDrawn());
            Assert.IsFalse(slot.IsDrawn);
            Object.DestroyImmediate(first);
            Object.DestroyImmediate(second);
        }

        [Test]
        public void GrabInput_ThrowsOrPullsOnlyWithWeaponInHand()
        {
            Assert.AreEqual(GrabInputAction.Grapple, WeaponRules.ResolveGrabInput(false, WeaponThrowMode.Throw));
            Assert.AreEqual(GrabInputAction.Grapple, WeaponRules.ResolveGrabInput(false, WeaponThrowMode.Pull));
            Assert.AreEqual(GrabInputAction.Throw, WeaponRules.ResolveGrabInput(true, WeaponThrowMode.Throw));
            Assert.AreEqual(GrabInputAction.Pull, WeaponRules.ResolveGrabInput(true, WeaponThrowMode.Pull));
        }

        [Test]
        public void WeaponDrop_OnlyOnHeavyHitThatGetsThrough()
        {
            Assert.IsTrue(WeaponRules.ShouldDropOnHit(isHeavy: true, guarded: false, parried: false, guardBroken: false));
            Assert.IsTrue(WeaponRules.ShouldDropOnHit(isHeavy: true, guarded: true, parried: false, guardBroken: true));
            Assert.IsFalse(WeaponRules.ShouldDropOnHit(isHeavy: true, guarded: true, parried: false, guardBroken: false));
            Assert.IsFalse(WeaponRules.ShouldDropOnHit(isHeavy: true, guarded: true, parried: true, guardBroken: false));
            Assert.IsFalse(WeaponRules.ShouldDropOnHit(isHeavy: false, guarded: false, parried: false, guardBroken: false));
        }

        [Test]
        public void SpecialMove_NeedsPageAndOneSegment()
        {
            var go = new GameObject("EnergyTest");
            try
            {
                InnerEnergy energy = go.AddComponent<InnerEnergy>();
                Assert.AreEqual(SpecialMoveCheck.Locked, SpecialMoveRules.Check(true, false, energy.CanSpendSegments(1)));
                Assert.AreEqual(SpecialMoveCheck.NotEnoughEnergy, SpecialMoveRules.Check(true, true, energy.CanSpendSegments(1)));

                energy.AddPoints(energy.PointsPerSegment);
                Assert.AreEqual(SpecialMoveCheck.Ready, SpecialMoveRules.Check(true, true, energy.CanSpendSegments(1)));
                Assert.IsTrue(energy.TrySpendSegments(1));
                Assert.IsFalse(energy.CanSpendSegments(1));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void SpecialMove_BackInputSurvivesTheTurnAround()
        {
            Assert.AreEqual(SpecialMoveInput.Neutral, SpecialMoveRules.ResolveInput(0f, false, 1, 10f, 0.2f));
            Assert.AreEqual(SpecialMoveInput.Back, SpecialMoveRules.ResolveInput(-1f, false, 1, 10f, 0.2f));
            Assert.AreEqual(SpecialMoveInput.Back, SpecialMoveRules.ResolveInput(-1f, false, -1, 0.1f, 0.2f));
            Assert.AreEqual(SpecialMoveInput.Forward, SpecialMoveRules.ResolveInput(-1f, false, -1, 1f, 0.2f));
            Assert.AreEqual(SpecialMoveInput.Down, SpecialMoveRules.ResolveInput(1f, true, 1, 10f, 0.2f));
        }

        [Test]
        public void SpecialMove_DownDoesNotFallBackToPlainI()
        {
            Assert.IsFalse(SpecialMoveRules.FallsBackToNeutral(SpecialMoveInput.Down));
            Assert.IsTrue(SpecialMoveRules.FallsBackToNeutral(SpecialMoveInput.Forward));
        }

        [Test]
        public void BossPhase_AdvancesAtHpThresholds()
        {
            var phases = new[]
            {
                new BossPhase { startHpRatio = 1f },
                new BossPhase { startHpRatio = 0.6f },
                new BossPhase { startHpRatio = 0.25f }
            };

            Assert.AreEqual(0, BossPhaseCalculator.GetPhaseIndex(100, 100, phases));
            Assert.AreEqual(0, BossPhaseCalculator.GetPhaseIndex(61, 100, phases));
            Assert.AreEqual(1, BossPhaseCalculator.GetPhaseIndex(60, 100, phases));
            Assert.AreEqual(1, BossPhaseCalculator.GetPhaseIndex(26, 100, phases));
            Assert.AreEqual(2, BossPhaseCalculator.GetPhaseIndex(25, 100, phases));
            Assert.AreEqual(0, BossPhaseCalculator.GetPhaseIndex(10, 100, null));
        }
    }
}
