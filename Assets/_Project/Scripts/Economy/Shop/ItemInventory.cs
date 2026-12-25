using System;

namespace HacHo
{
    /// <summary>Pure carried-item rules; the counts live in SaveData (potionCount is thuoc_hoi_mau).</summary>
    public static class ItemInventory
    {
        public static int Count(SaveData data, string id)
        {
            if (data == null) return 0;
            switch (id)
            {
                case ShopItemIds.ThuocHoiMau: return data.potionCount;
                case ShopItemIds.ThuocKhi: return data.qiPotionCount;
                case ShopItemIds.ThuocCuu: return data.reviveCount;
                default: return 0;
            }
        }

        public static void Add(SaveData data, string id, int amount)
        {
            if (data == null) return;
            int value = Math.Max(0, Count(data, id) + amount);
            switch (id)
            {
                case ShopItemIds.ThuocHoiMau: data.potionCount = value; break;
                case ShopItemIds.ThuocKhi: data.qiPotionCount = value; break;
                case ShopItemIds.ThuocCuu: data.reviveCount = value; break;
            }
        }

        public static bool TryConsume(SaveData data, string id)
        {
            if (Count(data, id) <= 0) return false;
            Add(data, id, -1);
            return true;
        }

        /// <summary>Uses thuoc_cuu if carried. Returns the HP to stand up with, or 0.</summary>
        public static int TryRevive(SaveData data, ShopSettings settings, int maxHealth)
        {
            if (!TryConsume(data, ShopItemIds.ThuocCuu)) return 0;
            return Math.Max(1, (int)Math.Round(maxHealth * settings.reviveHealthRatio, MidpointRounding.AwayFromZero));
        }

        /// <summary>Drops anything above the carry limits (e.g. from mini game rewards).</summary>
        public static void ClampToLimits(SaveData data, ShopSettings settings)
        {
            if (data == null) return;
            foreach (ShopItemDef item in settings.items)
            {
                int excess = Count(data, item.id) - item.maxCarry;
                if (item.sold && excess > 0) Add(data, item.id, -excess);
            }
        }

        public static void MoveAll(SaveData from, SaveData to)
        {
            if (from == null || to == null || ReferenceEquals(from, to)) return;
            foreach (string id in new[] { ShopItemIds.ThuocHoiMau, ShopItemIds.ThuocKhi, ShopItemIds.ThuocCuu })
            {
                int count = Count(from, id);
                Add(to, id, count);
                Add(from, id, -count);
            }
        }
    }
}
