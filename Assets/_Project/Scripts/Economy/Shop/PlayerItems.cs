using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Truong's carried potions. Works directly on the session SaveData; before a session exists the counts
    /// wait in a local holder and join the save on the first capture.
    /// </summary>
    public class PlayerItems : MonoBehaviour
    {
        [SerializeField] private ShopCatalog catalog;

        private readonly SaveData _local = new SaveData();
        private ShopSettings _fallback;
        private SaveService _service;
        private HealthComponent _health;
        private InnerEnergy _innerEnergy;

        public event Action OnChanged;

        public ShopSettings Settings => catalog != null ? catalog.settings : _fallback ??= new ShopSettings();

        public SaveData Inventory =>
            SaveService.Active != null && SaveService.Active.Session != null ? SaveService.Active.Session : _local;

        public void Configure(ShopCatalog shopCatalog) => catalog = shopCatalog;

        public int Count(string itemId) => ItemInventory.Count(Inventory, itemId);

        public ShopResult TryBuy(ShopItemDef item, float priceMultiplier, CoinWallet wallet)
        {
            if (wallet == null) return ShopResult.NotEnoughCoins;
            ShopResult result = ShopRules.TryBuy(item, Inventory, priceMultiplier, wallet.TrySpend);
            if (result == ShopResult.Ok) OnChanged?.Invoke();
            return result;
        }

        // TODO(thiết kế): no approved button for potions yet; nothing calls these two.
        /// <summary>Drinks thuoc_hoi_mau. Refused (and kept) when dead or at full health.</summary>
        public bool TryUseHealPotion()
        {
            if (_health == null || _health.IsDead || _health.CurrentHealth >= _health.MaxHealth) return false;
            if (!ItemInventory.TryConsume(Inventory, ShopItemIds.ThuocHoiMau)) return false;
            _health.Heal(Settings.healAmount);
            OnChanged?.Invoke();
            return true;
        }

        /// <summary>Drinks thuoc_khi: one bar of Nội khí plus the gain boost of InnerEnergyConfig.</summary>
        public bool TryUseQiPotion()
        {
            if (_innerEnergy == null || (_health != null && _health.IsDead)) return false;
            if (!ItemInventory.TryConsume(Inventory, ShopItemIds.ThuocKhi)) return false;
            _innerEnergy.AddFromQiPotion();
            OnChanged?.Invoke();
            return true;
        }

        private void OnEnable()
        {
            _health = GetComponent<HealthComponent>();
            _innerEnergy = GetComponent<InnerEnergy>();
            if (_health != null) _health.LethalHitSurvival = Revive;
            Bind(SaveService.Active);
        }

        private void Start() => Bind(SaveService.Active);

        private void OnDisable()
        {
            if (_health != null) _health.LethalHitSurvival = null;
            Bind(null);
        }

        private int Revive(int maxHealth)
        {
            int health = ItemInventory.TryRevive(Inventory, Settings, maxHealth);
            if (health > 0)
            {
                M0DebugState.PushFrameLog("[Thuốc cứu] Trường tự dậy!");
                OnChanged?.Invoke();
            }

            return health;
        }

        private void Bind(SaveService service)
        {
            if (ReferenceEquals(_service, service)) return;

            if (!ReferenceEquals(_service, null))
            {
                _service.OnCapture -= HandleCapture;
                _service.OnApply -= HandleApply;
            }

            _service = service;
            if (ReferenceEquals(_service, null)) return;

            _service.OnCapture += HandleCapture;
            _service.OnApply += HandleApply;
        }

        private void HandleCapture(SaveData data) => ItemInventory.MoveAll(_local, data);

        private void HandleApply(SaveData data)
        {
            // A loaded save replaces whatever was bought before it.
            _local.potionCount = _local.qiPotionCount = _local.reviveCount = 0;
            ItemInventory.ClampToLimits(data, Settings);
            OnChanged?.Invoke();
        }
    }
}
