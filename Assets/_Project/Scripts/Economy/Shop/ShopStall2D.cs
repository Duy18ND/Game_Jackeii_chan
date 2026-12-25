using System.Collections.Generic;
using UnityEngine;

namespace HacHo
{
    /// <summary>Bà Lang's medicine stall (GDD v2 §11).</summary>
    public class ShopStall2D : RestMenuStation
    {
        [SerializeField] private ShopCatalog catalog;
        [SerializeField] private DifficultyConfig difficulty;
        [Tooltip("For stalls placed in man2 or later: open even without saved progress.")]
        [SerializeField] private bool openWithoutProgress;

        private readonly List<ShopItemDef> _items = new List<ShopItemDef>();
        private ShopSettings _fallback;
        private PlayerItems _playerItems;

        private ShopSettings Settings => catalog != null ? catalog.settings : _fallback ??= new ShopSettings();

        private float PriceMultiplier => difficulty != null
            ? difficulty.Get(M0DebugState.CurrentDifficulty).shopPriceMultiplier
            : M0DebugState.CurrentDifficultySettings.shopPriceMultiplier;

        private bool IsOpen => openWithoutProgress
            || ShopRules.IsOpen(SaveService.Active != null ? SaveService.Active.Session : null, Settings);

        protected override string EntryPrompt => "L: sạp thuốc Bà Lang";

        protected override string Title => !IsOpen
            ? "Bà Lang chưa dọn hàng (tạm)"
            : $"Sạp thuốc Bà Lang · {(CoinWallet.Active != null ? CoinWallet.Active.Amount : 0)} tiền";

        public void Configure(ShopCatalog shopCatalog, DifficultyConfig difficultyConfig, bool alwaysOpen)
        {
            catalog = shopCatalog;
            difficulty = difficultyConfig;
            openWithoutProgress = alwaysOpen;
        }

        protected override void Begin()
        {
            _playerItems = null;
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null && !player.TryGetComponent(out _playerItems))
            {
                _playerItems = player.AddComponent<PlayerItems>();
                _playerItems.Configure(catalog);
            }

            base.Begin();
        }

        protected override void FillRows(List<string> rows)
        {
            _items.Clear();
            if (!IsOpen || _playerItems == null) return;

            foreach (ShopItemDef item in Settings.items)
            {
                if (!item.sold) continue;
                _items.Add(item);
                rows.Add($"{item.displayName} ({item.description}) · {ShopRules.Price(item, PriceMultiplier)} tiền · "
                    + $"đang có {_playerItems.Count(item.id)}/{item.maxCarry}");
            }
        }

        protected override void Confirm(int index)
        {
            if (index >= _items.Count || _playerItems == null) return;

            ShopItemDef item = _items[index];
            switch (_playerItems.TryBuy(item, PriceMultiplier, CoinWallet.Active))
            {
                case ShopResult.Ok: Message = $"Đã mua {item.displayName}"; break;
                case ShopResult.Full: Message = "Không mang thêm được"; break;
                case ShopResult.NotEnoughCoins: Message = "Không đủ tiền"; break;
            }
        }
    }
}
