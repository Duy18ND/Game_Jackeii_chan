using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M3-05: breakable prop. Takes player hits through the normal Hurtbox2D and HealthComponent path and
    /// counts hits instead of damage. Creates its own Hurtbox child, so placing it only needs def and config.
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public class Breakable2D : MonoBehaviour
    {
        private const int HurtboxLayer = 9;
        // Large enough that HP never runs out; BreakableState decides when the prop breaks.
        private const int UnreachableHealth = 1000000;

        [SerializeField] private BreakableDef def;
        [SerializeField] private PickupConfig pickupConfig;

        private HealthComponent _health;
        private BreakableState _state;

        public BreakableDef Def => def;
        public bool IsBroken => _state.IsBroken;

        /// <summary>Raised once when the prop breaks (VFX, audio).</summary>
        public event Action<Breakable2D> OnBroken;

        public void Configure(BreakableDef breakableDef, PickupConfig config)
        {
            def = breakableDef;
            pickupConfig = config;
        }

        private void Awake() => _health = GetComponent<HealthComponent>();

        private void OnEnable() => _health.OnDamaged += HandleDamaged;

        private void OnDisable() => _health.OnDamaged -= HandleDamaged;

        // Start, not Awake: HealthComponent.Awake has run by now.
        private void Start()
        {
            if (def == null)
            {
                Debug.LogWarning($"[Breakable2D] {name} has no BreakableDef.", this);
                enabled = false;
                return;
            }

            _state = new BreakableState(def.hitPoints);
            _health.Configure(UnreachableHealth, GetComponentsInChildren<SpriteRenderer>());
            _health.HealFull();
            EnsureHurtbox();
        }

        private void EnsureHurtbox()
        {
            var hurtbox = GetComponentInChildren<Hurtbox2D>();
            if (hurtbox == null)
            {
                var go = new GameObject("Hurtbox") { layer = HurtboxLayer };
                go.transform.SetParent(transform, false);
                var box = go.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = def.hurtboxSize;
                box.offset = def.hurtboxOffset;
                hurtbox = go.AddComponent<Hurtbox2D>();
            }
            hurtbox.Configure(_health, false);
        }

        private void HandleDamaged(HitInfo hit, int damage, bool guarded, bool parried)
        {
            if (def == null) return;
            int weight = hit.Attack != null && hit.Attack.isHeavy ? def.heavyHitWeight : 1;
            if (_state.RegisterHit(weight)) Break();
        }

        private void Break()
        {
            SpawnDrops();
            OnBroken?.Invoke(this);
            gameObject.SetActive(false);
        }

        private void SpawnDrops()
        {
            if (pickupConfig == null) return;

            int coins = DropRules.RollCoins(def.coinsMin, def.coinsMax, UnityEngine.Random.value);
            DropRules.SplitCoins(coins, pickupConfig.bigCoinValue, pickupConfig.smallCoinValue,
                out int big, out int small, out int remainder);

            for (int i = 0; i < big; i++) SpawnCoin(pickupConfig.bigCoinValue);
            for (int i = 0; i < small; i++) SpawnCoin(pickupConfig.smallCoinValue);
            if (remainder > 0) SpawnCoin(remainder);

            if (DropRules.RollXoi(def.xoiChance, UnityEngine.Random.value))
            {
                HealPickup2D.Spawn(pickupConfig, DropOrigin(), ScatterVelocity(), transform.position.y);
            }
        }

        private void SpawnCoin(int value) =>
            CoinPickup2D.Spawn(pickupConfig, value, DropOrigin(), ScatterVelocity(), transform.position.y);

        private Vector2 DropOrigin() => (Vector2)transform.position + new Vector2(0f, pickupConfig.dropSpawnHeight);

        private Vector2 ScatterVelocity() => new Vector2(
            UnityEngine.Random.Range(-pickupConfig.scatterSpeedX, pickupConfig.scatterSpeedX),
            UnityEngine.Random.Range(0.6f, 1f) * pickupConfig.scatterSpeedY);
    }
}
