using UnityEngine;

namespace HacHo
{
    /// <summary>Turns a standard player rig into Lam: her HP, movement and twin swords.</summary>
    [RequireComponent(typeof(FighterMotor))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(WeaponHolder))]
    public class LamPlayer : MonoBehaviour
    {
        [SerializeField] private LamPlayerDef def;

        private PlayerController _controller;
        private WeaponHolder _weapon;

        public void Configure(LamPlayerDef lamDef) => def = lamDef;

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _weapon = GetComponent<WeaponHolder>();
        }

        private void OnEnable()
        {
            if (_controller != null) _controller.OnPlayerRespawned += TakeSwords;
        }

        private void OnDisable()
        {
            if (_controller != null) _controller.OnPlayerRespawned -= TakeSwords;
        }

        private void Start()
        {
            if (def == null)
            {
                Debug.LogError("[LamPlayer] Missing LamPlayerDef; run M6LamBuilder again", this);
                return;
            }

            if (def.movement != null) GetComponent<FighterMotor>().SetConfig(def.movement);
            GetComponent<HealthComponent>().SetMaxHealth(def.maxHealth);
            TakeSwords();
        }

        private void TakeSwords()
        {
            if (def != null && def.twinSwords != null && !_weapon.HasWeapon) _weapon.Equip(def.twinSwords, 0);
        }
    }
}
