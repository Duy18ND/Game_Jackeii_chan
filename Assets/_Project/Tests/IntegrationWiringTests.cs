using NUnit.Framework;
using UnityEngine;

namespace HacHo.Tests
{
    /// <summary>Wiring between systems: coin wallet and save data.</summary>
    public class IntegrationWiringTests
    {
        private GameObject _go;
        private CoinWallet _wallet;

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject("WalletTest");
            _wallet = _go.AddComponent<CoinWallet>();
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_go);

        [Test]
        public void CoinSaveBinding_Capture_WritesWalletAmount()
        {
            _wallet.Add(37);
            var data = new SaveData { coins = 5 };

            CoinSaveBinding.Capture(_wallet, data);

            Assert.AreEqual(37, data.coins);
        }

        [Test]
        public void CoinSaveBinding_Apply_ReplacesWalletAmountAndClampsNegative()
        {
            _wallet.Add(10);

            CoinSaveBinding.Apply(_wallet, new SaveData { coins = 120 });
            Assert.AreEqual(120, _wallet.Amount);

            CoinSaveBinding.Apply(_wallet, new SaveData { coins = -4 });
            Assert.AreEqual(0, _wallet.Amount);
        }

        [Test]
        public void CoinSaveBinding_MissingWalletOrData_DoesNothing()
        {
            _wallet.Add(8);
            var data = new SaveData { coins = 3 };

            CoinSaveBinding.Capture(null, data);
            CoinSaveBinding.Capture(_wallet, null);
            CoinSaveBinding.Apply(_wallet, null);
            CoinSaveBinding.Apply(null, data);

            Assert.AreEqual(3, data.coins);
            Assert.AreEqual(8, _wallet.Amount);
        }
    }
}
