using System;

namespace HacHo
{
    /// <summary>Items, prices and potion effects with the spec defaults of GDD v2 §9 and §11.</summary>
    [Serializable]
    public class ShopSettings
    {
        public int healAmount = 40;
        public float reviveHealthRatio = 0.5f;

        [UnityEngine.Tooltip("Stages from which Bà Lang is around: reaching or finishing one opens the stall.")]
        public string[] openStageIds =
        {
            "man2_ben_van", "hoi_tuong_lam", "man3_con_muoi", "man4_cong_da", "man5_am_muoi_tam"
        };

        public ShopItemDef[] items =
        {
            new ShopItemDef { id = ShopItemIds.ThuocHoiMau, displayName = "Thuốc hồi", description = "+40 máu", price = 30, maxCarry = 2 },
            new ShopItemDef { id = ShopItemIds.ThuocKhi, displayName = "Thuốc khí", description = "+1 vạch nội khí, nạp nhanh hơn 30 giây", price = 40, maxCarry = 2 },
            new ShopItemDef { id = ShopItemIds.ThuocCuu, displayName = "Thuốc cứu", description = "Tự hồi sinh 1 lần", price = 80, maxCarry = 1 },
            // Picked up in stages only (HealPickup2D applies it at once); never sold or carried.
            new ShopItemDef { id = ShopItemIds.GoiXoi, displayName = "Gói xôi", description = "+15 máu", sold = false }
        };
    }
}
