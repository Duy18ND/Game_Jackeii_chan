using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M3-05: a coin. Collected by touching a CoinWallet; flies to the Active wallet inside the magnet radius.
    /// </summary>
    [RequireComponent(typeof(CircleCollider2D))]
    public class CoinPickup2D : MonoBehaviour
    {
        [SerializeField] private PickupConfig config;
        [SerializeField, Min(1)] private int value = 1;

        private PickupBody _body;
        private CoinWallet _touching;
        private bool _magnetised;
        private bool _collected;

        public int Value => value;

        public static CoinPickup2D Spawn(PickupConfig config, int value, Vector2 position, Vector2 velocity, float groundY)
        {
            bool big = value >= config.bigCoinValue;
            GameObject go = PickupFactory.Create("Pickup_coin", position, config,
                big ? config.bigCoinColor : config.smallCoinColor,
                big ? config.bigCoinSize : config.smallCoinSize);
            var coin = go.AddComponent<CoinPickup2D>();
            coin.config = config;
            coin.value = value;
            PickupFactory.SetupTrigger(go.GetComponent<CircleCollider2D>(), config.pickupRadius);
            coin._body.Launch(velocity, groundY, config.gravity, config.collectDelaySeconds, config.despawnSeconds);
            return coin;
        }

        private void Awake() => GetComponent<CircleCollider2D>().isTrigger = true;

        private void Update()
        {
            if (config == null || _collected) return;

            float dt = Time.deltaTime;
            if (!_body.Tick(transform, dt) && !_magnetised)
            {
                Remove();
                return;
            }
            if (!_body.CanCollect) return;

            if (_touching != null)
            {
                Collect(_touching);
                return;
            }

            CoinWallet wallet = CoinWallet.Active;
            if (wallet == null) return;

            Vector3 target = wallet.transform.position;
            target.y += config.magnetTargetHeight;
            Vector3 position = transform.position;
            float sqrDistance = ((Vector2)(target - position)).sqrMagnitude;

            if (!_magnetised)
            {
                if (sqrDistance > config.magnetRadius * config.magnetRadius) return;
                _magnetised = true;
                _body.StopMoving();
            }

            target.z = position.z;
            position = Vector3.MoveTowards(position, target, config.magnetSpeed * dt);
            transform.position = position;

            float reach = config.magnetCollectDistance;
            if (((Vector2)(target - position)).sqrMagnitude <= reach * reach) Collect(wallet);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out CoinWallet wallet)) _touching = wallet;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (_touching != null && other.gameObject == _touching.gameObject) _touching = null;
        }

        private void Collect(CoinWallet wallet)
        {
            _collected = true;
            wallet.Add(value);
            Remove();
        }

        private void Remove()
        {
            _collected = true;
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
