using System;

namespace HacHo
{
    /// <summary>Counts the guards left around each threatened villager.</summary>
    public sealed class RescueState
    {
        private readonly int[] _guardCounts;
        private readonly int[] _remaining;

        public RescueState(params int[] guardsPerVillager)
        {
            _guardCounts = guardsPerVillager != null ? (int[])guardsPerVillager.Clone() : Array.Empty<int>();
            _remaining = (int[])_guardCounts.Clone();
        }

        public int VillagerCount => _remaining.Length;

        public bool IsFreed(int villager) => _remaining[villager] <= 0;

        public bool AllFreed
        {
            get
            {
                for (int i = 0; i < _remaining.Length; i++)
                {
                    if (_remaining[i] > 0) return false;
                }

                return _remaining.Length > 0;
            }
        }

        /// <summary>True only for the defeat that frees this villager.</summary>
        public bool GuardDefeated(int villager)
        {
            if (villager < 0 || villager >= _remaining.Length || _remaining[villager] <= 0) return false;
            _remaining[villager]--;
            return _remaining[villager] == 0;
        }

        public void Reset() => Array.Copy(_guardCounts, _remaining, _remaining.Length);
    }
}
