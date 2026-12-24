using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M2-02: data for one weapon (GDD v2 §8). All balance numbers live here or in the referenced AttackDefs.
    /// </summary>
    [CreateAssetMenu(fileName = "WeaponDef", menuName = "HacHo/Combat/Weapon Definition")]
    public class WeaponDef : ScriptableObject
    {
        [Header("Identity")]
        public string weaponId = "gay_tre";
        public string displayName = "Gậy tre";
        [TextArea] public string strength = "";
        [TextArea] public string weakness = "";

        [Header("Attacks")]
        [Tooltip("Tap J.")]
        public AttackDef lightAttack;
        [Tooltip("Hold J (charge) and release.")]
        public AttackDef heavyAttack;
        [Tooltip("Projectile hit when K throws the weapon (deliveryKind = ThrownWeapon).")]
        public AttackDef throwAttack;
        [Min(0f)] public float reach = 2.0f;

        [Header("Durability (hits landed; 0 = never breaks)")]
        [Min(0)] public int maxDurability = 20;

        [Header("Throw (K)")]
        public WeaponThrowMode throwMode = WeaponThrowMode.Throw;
        [Min(0)] public int throwDamage = 10;
        [Min(0.1f)] public float throwSpeed = 14f;
        [Min(0.1f)] public float throwRange = 9f;
        public Vector2 throwHitboxSize = new Vector2(1.0f, 0.5f);
        [Tooltip("Height above the feet at which the thrown weapon flies.")]
        public float throwHeight = 1.75f;

        [Header("Pull (throwMode = Pull)")]
        [Min(0f)] public float pullRange = 3f;
        [Tooltip("Gap left between the two bodies after the pull.")]
        [Min(0f)] public float pullGap = 0.2f;
        [Min(0f)] public float pullStaggerSeconds = 0.5f;
        [Tooltip("Largest foot-height difference to a pulled enemy; higher or lower enemies (on a step) are not pulled.")]
        [Min(0f)] public float pullMaxHeightDifference = 0.5f;

        [Header("Grey-box visual")]
        public Color color = Color.gray;
        public Vector2 visualSize = new Vector2(1.6f, 0.15f);
    }
}
