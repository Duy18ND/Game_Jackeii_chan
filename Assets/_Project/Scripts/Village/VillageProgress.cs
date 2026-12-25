using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>One per scene: saves finished village quests, pays their rewards and applies max HP on load.</summary>
    public class VillageProgress : MonoBehaviour
    {
        [SerializeField] private HealthComponent playerHealth;

        private readonly VillageLedger _ledger = new VillageLedger();
        private SaveService _service;
        private SaveData _session;

        /// <summary>Raised when the finished quests were replaced or extended by a save.</summary>
        public event Action OnLoaded;

        public void Configure(HealthComponent health) => playerHealth = health;

        public bool IsCompleted(string questId)
        {
            Sync();
            return _ledger.IsCompleted(questId);
        }

        /// <summary>Marks the quest done and pays its reward; false when this save already had it.</summary>
        public bool TryComplete(string questId, int coins = 0, int maxHealthBonus = 0, int maxHealthCap = 150)
        {
            Sync();
            if (!_ledger.TryComplete(questId)) return false;

            if (coins > 0)
            {
                if (CoinWallet.Active != null) CoinWallet.Active.Add(coins);
                else if (_session != null) _session.coins += coins;
            }

            if (maxHealthBonus > 0 && playerHealth != null)
            {
                int before = playerHealth.MaxHealth;
                int raised = VillageLedger.RaiseMaxHealth(before, maxHealthBonus, maxHealthCap);
                playerHealth.SetMaxHealth(raised, refill: false);
                // TODO(thiết kế): the new HP is also filled in at once.
                playerHealth.Heal(raised - before);
            }

            Capture(_session);
            return true;
        }

        private void OnEnable() => Bind(SaveService.Active);

        // The SaveService may run its Awake after this OnEnable.
        private void Start() => Sync();

        private void OnDisable() => Bind(null);

        private int PlayerMaxHealth => playerHealth != null ? playerHealth.MaxHealth : 0;

        private void Capture(SaveData data) => _ledger.CaptureInto(data, PlayerMaxHealth);

        private void Sync()
        {
            Bind(SaveService.Active);
            SaveData current = _service != null ? _service.Session : null;
            if (current == null || ReferenceEquals(current, _session)) return;

            // Another slot was opened: forget the old one. A first session keeps unsaved completions.
            if (_session != null) _ledger.Reset();
            _session = current;
            _ledger.Merge(current);
            if (playerHealth != null && current.maxHealth > playerHealth.MaxHealth)
            {
                playerHealth.SetMaxHealth(current.maxHealth);
            }

            OnLoaded?.Invoke();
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

        private void HandleCapture(SaveData data)
        {
            if (_session != null && !ReferenceEquals(data, _session)) _ledger.Reset(data);
            _session = data;
            Capture(data);
        }

        private void HandleApply(SaveData data)
        {
            _session = data;
            _ledger.Reset(data);
            if (playerHealth != null && data.maxHealth > 0) playerHealth.SetMaxHealth(data.maxHealth);
            OnLoaded?.Invoke();
        }
    }
}
