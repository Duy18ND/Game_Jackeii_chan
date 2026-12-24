using UnityEngine;

namespace HacHo
{
    /// <summary>M3-05/M3-06: keeps the wallet and SaveData.coins in step through the SaveService events.</summary>
    [RequireComponent(typeof(CoinWallet))]
    public class CoinSaveBinding : MonoBehaviour
    {
        private CoinWallet _wallet;
        private SaveService _service;

        private void Awake() => _wallet = GetComponent<CoinWallet>();

        private void OnEnable() => Bind(SaveService.Active);

        // The SaveService may run its Awake after this OnEnable, or be created later.
        private void Start() => Bind(SaveService.Active);

        private void Update()
        {
            if (!ReferenceEquals(_service, SaveService.Active)) Bind(SaveService.Active);
        }

        private void OnDisable() => Bind(null);

        public static void Capture(CoinWallet wallet, SaveData data)
        {
            if (wallet == null || data == null) return;
            data.coins = wallet.Amount;
        }

        public static void Apply(CoinWallet wallet, SaveData data)
        {
            if (wallet == null || data == null) return;
            wallet.SetAmount(data.coins);
        }

        private void Bind(SaveService service)
        {
            if (ReferenceEquals(_service, service)) return;

            // Plain reference checks: a destroyed service still has to be unsubscribed from.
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

        private void HandleCapture(SaveData data) => Capture(_wallet, data);

        private void HandleApply(SaveData data) => Apply(_wallet, data);
    }
}
