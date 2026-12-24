using NUnit.Framework;
using UnityEngine;

namespace HacHo.Tests
{
    /// <summary>M3-05: wallet, drop table, breakable hit count and xôi healing.</summary>
    public class EconomyTests
    {
        [Test]
        public void CoinPurse_AddAndSpend_NeverNegative()
        {
            var purse = new CoinPurse();
            purse.Add(50);
            purse.Add(-10);
            Assert.AreEqual(50, purse.Amount);

            Assert.IsFalse(purse.TrySpend(51));
            Assert.IsFalse(purse.TrySpend(-5));
            Assert.IsTrue(purse.TrySpend(30));
            Assert.AreEqual(20, purse.Amount);

            purse.Set(-100);
            Assert.AreEqual(0, purse.Amount);
        }

        [Test]
        public void CoinPurse_OnChanged_ReportsNewAmountOnlyOnChange()
        {
            var purse = new CoinPurse();
            int calls = 0;
            int last = -1;
            purse.OnChanged += value => { calls++; last = value; };

            purse.Add(5);
            purse.Set(5);
            purse.TrySpend(0);

            Assert.AreEqual(1, calls);
            Assert.AreEqual(5, last);
        }

        [Test]
        public void DropRules_CoinsStayInBounds()
        {
            Assert.AreEqual(3, DropRules.RollCoins(3, 6, 0f));
            Assert.AreEqual(6, DropRules.RollCoins(3, 6, 1f));
            for (int i = 0; i <= 100; i++)
            {
                int coins = DropRules.RollCoins(3, 6, i / 100f);
                Assert.That(coins, Is.InRange(3, 6));
            }
            Assert.AreEqual(4, DropRules.RollCoins(4, 1, 0.5f));
        }

        [Test]
        public void DropRules_SplitKeepsTotalValue()
        {
            DropRules.SplitCoins(13, 5, 2, out int big, out int small, out int remainder);
            Assert.AreEqual(13, big * 5 + small * 2 + remainder);
        }

        [Test]
        public void DropRules_XoiChanceExtremes()
        {
            Assert.IsFalse(DropRules.RollXoi(0f, 0f));
            Assert.IsTrue(DropRules.RollXoi(1f, 1f));
        }

        [Test]
        public void Breakable_BreaksExactlyOnTheNthHit()
        {
            var state = new BreakableState(3);
            Assert.IsFalse(state.RegisterHit(1));
            Assert.IsFalse(state.RegisterHit(1));
            Assert.IsTrue(state.RegisterHit(1));
            Assert.IsTrue(state.IsBroken);
            Assert.IsFalse(state.RegisterHit(1), "A broken prop must not break (and drop) twice.");
        }

        [Test]
        public void Heal_ClampsAtMaxHealth()
        {
            var go = new GameObject("HealTarget");
            var health = go.AddComponent<HealthComponent>();
            health.Configure(100, null);
            health.HealFull();
            health.ApplyDirectDamage(10, 0f, 0f, false);

            Assert.AreEqual(10, health.Heal(15));
            Assert.AreEqual(100, health.CurrentHealth);
            Assert.AreEqual(0, health.Heal(15));
            Object.DestroyImmediate(go);
        }
    }
}
