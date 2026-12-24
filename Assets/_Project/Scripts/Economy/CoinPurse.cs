using System;

namespace HacHo
{
    /// <summary>Pure coin balance rules: never negative, never overflows.</summary>
    public sealed class CoinPurse
    {
        public int Amount { get; private set; }

        public event Action<int> OnChanged;

        public void Add(int value)
        {
            if (value <= 0) return;
            Set(value > int.MaxValue - Amount ? int.MaxValue : Amount + value);
        }

        public bool TrySpend(int cost)
        {
            if (cost < 0 || cost > Amount) return false;
            Set(Amount - cost);
            return true;
        }

        public void Set(int value)
        {
            int clamped = Math.Max(0, value);
            if (clamped == Amount) return;
            Amount = clamped;
            OnChanged?.Invoke(Amount);
        }
    }
}
