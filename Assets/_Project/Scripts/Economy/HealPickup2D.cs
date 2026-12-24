using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M3-05: gói xôi (GDD v2 §11). Heals the Player on touch; stays on the ground while HP is full.
    /// </summary>
    [RequireComponent(typeof(CircleCollider2D))]
    public class HealPickup2D : MonoBehaviour
    {
        [SerializeField] private PickupConfig config;

        private PickupBody _body;
        private HealthComponent _touching;
        private bool _consumed;

        public static HealPickup2D Spawn(PickupConfig config, Vector2 position, Vector2 velocity, float groundY)
        {
            GameObject go = PickupFactory.Create("Pickup_goi_xoi", position, config, config.xoiColor, config.xoiSize);
            var pickup = go.AddComponent<HealPickup2D>();
            pickup.config = config;
            PickupFactory.SetupTrigger(go.GetComponent<CircleCollider2D>(), config.pickupRadius);
            pickup._body.Launch(velocity, groundY, config.gravity, config.collectDelaySeconds, config.despawnSeconds);
            return pickup;
        }

        private void Awake() => GetComponent<CircleCollider2D>().isTrigger = true;

        private void Update()
        {
            if (config == null || _consumed) return;

            if (!_body.Tick(transform, Time.deltaTime))
            {
                Remove();
                return;
            }

            if (_body.CanCollect && _touching != null && _touching.Heal(config.xoiHealAmount) > 0) Remove();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player") && other.TryGetComponent(out HealthComponent health)) _touching = health;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (_touching != null && other.gameObject == _touching.gameObject) _touching = null;
        }

        private void Remove()
        {
            _consumed = true;
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
