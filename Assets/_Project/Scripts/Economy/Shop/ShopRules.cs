using System;

namespace HacHo
{
    /// <summary>Pure price, opening and purchase rules of Bà Lang's stall.</summary>
    public static class ShopRules
    {
        public static int Price(ShopItemDef item, float priceMultiplier)
        {
            float multiplier = priceMultiplier > 0f ? priceMultiplier : 1f;
            return Math.Max(0, (int)Math.Round(item.price * multiplier, MidpointRounding.AwayFromZero));
        }

        public static bool IsOpen(SaveData data, ShopSettings settings)
        {
            // TODO(thiết kế): the village right after man1 has no stall (Bà Lang appears in man2).
            if (data == null) return false;
            foreach (string stageId in settings.openStageIds)
            {
                if (data.stageId == stageId) return true;
                if (data.completedStageIds != null && Array.IndexOf(data.completedStageIds, stageId) >= 0) return true;
            }

            return false;
        }

        /// <summary>trySpend is CoinWallet.TrySpend (or CoinPurse.TrySpend).</summary>
        public static ShopResult TryBuy(ShopItemDef item, SaveData inventory, float priceMultiplier,
            Func<int, bool> trySpend)
        {
            if (item == null || inventory == null || !item.sold) return ShopResult.NotSold;
            if (ItemInventory.Count(inventory, item.id) >= item.maxCarry) return ShopResult.Full;
            if (trySpend == null || !trySpend(Price(item, priceMultiplier))) return ShopResult.NotEnoughCoins;

            ItemInventory.Add(inventory, item.id, 1);
            return ShopResult.Ok;
        }
    }
}
