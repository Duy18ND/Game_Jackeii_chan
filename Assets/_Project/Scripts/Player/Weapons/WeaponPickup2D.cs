using System.Collections.Generic;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M2-01: a weapon lying on the ground. No collider: WeaponHolder checks distance against the Active list.
    /// </summary>
    public class WeaponPickup2D : MonoBehaviour
    {
        private static readonly List<WeaponPickup2D> ActiveList = new List<WeaponPickup2D>(8);

        [SerializeField] private WeaponDef weapon;
        [Tooltip("0 = full durability.")]
        [SerializeField] private int durability;
        [SerializeField] private SpriteRenderer visual;

        private bool _needsExit;

        public static IReadOnlyList<WeaponPickup2D> Active => ActiveList;
        public WeaponDef Weapon => weapon;
        public int Durability => durability;

        /// <summary>True right after a drop, until the holder has stepped out of range once.</summary>
        public bool NeedsExit => _needsExit;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => ActiveList.Clear();

        public void Configure(WeaponDef weaponDef, int remainingDurability, SpriteRenderer visualRenderer)
        {
            weapon = weaponDef;
            durability = remainingDurability;
            visual = visualRenderer;
            ApplyVisual();
        }

        public void ClearExitRequirement() => _needsExit = false;

        public static WeaponPickup2D Spawn(WeaponDef weaponDef, int remainingDurability, Vector2 position, Sprite sprite)
        {
            var go = new GameObject("Pickup_" + weaponDef.weaponId);
            go.transform.position = position;

            var visualGo = new GameObject("Visual");
            visualGo.transform.SetParent(go.transform, false);
            var renderer = visualGo.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 6;

            var pickup = go.AddComponent<WeaponPickup2D>();
            pickup.Configure(weaponDef, remainingDurability, renderer);
            pickup._needsExit = true;
            return pickup;
        }

        public void Consume()
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        private void OnEnable()
        {
            if (!ActiveList.Contains(this)) ActiveList.Add(this);
            ApplyVisual();
        }

        private void OnDisable() => ActiveList.Remove(this);

        private void ApplyVisual()
        {
            if (visual == null || weapon == null) return;
            visual.color = weapon.color;
            visual.transform.localScale = new Vector3(weapon.visualSize.x, weapon.visualSize.y, 1f);
            visual.transform.localPosition = new Vector3(0f, weapon.visualSize.y * 0.5f, 0f);
        }
    }
}
