using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>M3-05: Trường's coin wallet. Coin pickups magnet towards the Active wallet.</summary>
    public class CoinWallet : MonoBehaviour
    {
        private readonly CoinPurse _purse = new CoinPurse();

        public static CoinWallet Active { get; private set; }
        public int Amount => _purse.Amount;

        public event Action<int> OnChanged
        {
            add => _purse.OnChanged += value;
            remove => _purse.OnChanged -= value;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Active = null;

        public void Add(int value) => _purse.Add(value);

        public bool TrySpend(int cost) => _purse.TrySpend(cost);

        /// <summary>For save loading.</summary>
        public void SetAmount(int value) => _purse.Set(value);

        private void OnEnable() => Active = this;

        private void OnDisable()
        {
            if (Active == this) Active = null;
        }
    }
}
