using System;

namespace HacHo
{
    /// <summary>
    /// M4-05: fixed-capacity slot bookkeeping. Handles are positive and become stale when the slot is
    /// released or reused. No allocation after construction.
    /// </summary>
    public sealed class VfxSlotPool
    {
        private const int SlotBits = 8;
        private const int SlotMask = (1 << SlotBits) - 1;

        private readonly bool[] _active;
        private readonly int[] _priority;
        private readonly long[] _order;
        private readonly int[] _generation;
        private long _counter;

        public VfxSlotPool(int capacity)
        {
            capacity = Math.Max(1, Math.Min(SlotMask - 1, capacity));
            _active = new bool[capacity];
            _priority = new int[capacity];
            _order = new long[capacity];
            _generation = new int[capacity];
        }

        public int Capacity => _active.Length;
        public int ActiveCount { get; private set; }

        /// <summary>
        /// Free slot, else the oldest slot of the lowest priority not above <paramref name="priority"/>.
        /// Returns 0 (nothing to play) when every slot is more important.
        /// </summary>
        public int Acquire(int priority)
        {
            int pick = -1;
            for (int i = 0; i < _active.Length; i++)
            {
                if (!_active[i])
                {
                    pick = i;
                    break;
                }

                if (_priority[i] > priority) continue;
                if (pick < 0 || _priority[i] < _priority[pick] ||
                    (_priority[i] == _priority[pick] && _order[i] < _order[pick]))
                {
                    pick = i;
                }
            }

            if (pick < 0) return 0;
            if (!_active[pick]) ActiveCount++;
            _active[pick] = true;
            _priority[pick] = priority;
            _order[pick] = ++_counter;
            _generation[pick] = (_generation[pick] + 1) & 0x3FFFFF;
            return (_generation[pick] << SlotBits) | (pick + 1);
        }

        public static int SlotOf(int handle) => (handle & SlotMask) - 1;

        public bool IsActiveSlot(int slot) => _active[slot];

        public bool IsAlive(int handle)
        {
            int slot = SlotOf(handle);
            return slot >= 0 && slot < _active.Length && _active[slot] && _generation[slot] == handle >> SlotBits;
        }

        public void ReleaseSlot(int slot)
        {
            if (slot < 0 || slot >= _active.Length || !_active[slot]) return;
            _active[slot] = false;
            ActiveCount--;
        }
    }
}
