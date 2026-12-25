using UnityEngine;

namespace HacHo
{
    public enum EnemyArchetype
    {
        TayKhong = 0,
        Dao = 1,
        Gay = 2,
        NemBun = 3,
        Vat = 4
    }

    /// <summary>
    /// Secondary EnemyBrain timing/spacing numbers. Field defaults are kept when an asset does not serialize them.
    /// </summary>
    [System.Serializable]
    public class EnemyBrainTuning
    {
        [Header("Attack Pacing")]
        [Tooltip("Lower bound of the random attack cooldown given on (re)spawn so enemies do not attack in unison.")]
        [Min(0f)] public float minSpawnCooldownSeconds = 0.45f;
        [Tooltip("Upper bound of the random attack cooldown given on (re)spawn.")]
        [Min(0f)] public float maxSpawnCooldownSeconds = 0.95f;
        [Tooltip("Minimum cooldown after an attack is interrupted (hit during it, or aborted by EnemyDirector).")]
        [Min(0f)] public float interruptedCooldownSeconds = 0.55f;
        [Tooltip("Minimum cooldown after being staggered (mất thế).")]
        [Min(0f)] public float staggeredCooldownSeconds = 0.6f;
        [Tooltip("Cooldown after a grapple ends without a winner (escape or cancel).")]
        [Min(0f)] public float grappleReleaseCooldownSeconds = 0.8f;
        [Tooltip("Recovery after a grab lunge that never latches on.")]
        [Min(0f)] public float missedLungeRecoverySeconds = 0.4f;

        [Header("Spacing")]
        [Tooltip("Multiplier on moveSpeedFactor while backing away inside retreatRange.")]
        [Min(0f)] public float retreatSpeedScale = 0.85f;
        [Tooltip("Added to preferredRange: closer than this without an attack slot, the enemy backs off.")]
        [Min(0f)] public float waitSlotSpacingPadding = 1.2f;
        [Tooltip("Multiplier on moveSpeedFactor while backing off to wait for an attack slot.")]
        [Min(0f)] public float waitSlotBackOffScale = 0.35f;

        [Header("Feint Reaction & Guard")]
        [Tooltip("Max X distance at which a guarding-capable enemy bites on Truong's feint.")]
        [Min(0f)] public float feintReactionRange = 4.2f;
        [Tooltip("How far behind Truong's facing direction (units) the enemy may be and still react to the feint.")]
        [Min(0f)] public float feintBehindTolerance = 0.5f;
        [Tooltip("Fraction of damage removed by the enemy's guard.")]
        [Range(0f, 1f)] public float guardDamageReduction = 0.8f;

        [Header("Knockback")]
        [Tooltip("Knockback speed when Truong throws this enemy.")]
        [Min(0f)] public float thrownKnockbackSpeed = 5.5f;
        [Tooltip("Knockback speed when a grapple ends without a winner.")]
        [Min(0f)] public float grappleReleaseKnockbackSpeed = 4.5f;
        [Tooltip("Knockback speed when hit while kneeling in surrender.")]
        [Min(0f)] public float surrenderedHitKnockbackSpeed = 5f;
        [Tooltip("Hitstun when hit while kneeling in surrender.")]
        [Min(0f)] public float surrenderedHitHitstunSeconds = 0.3f;

        [Header("Flee")]
        [Tooltip("Seconds the enemy runs away before being removed.")]
        [Min(0f)] public float fleeDurationSeconds = 2.6f;

        [Header("Projectile")]
        [Tooltip("Mud ball spawn offset from the enemy's feet; X is mirrored by facing direction.")]
        public Vector2 mudSpawnOffset = new Vector2(0.8f, 1.75f);
    }

    /// <summary>
    /// Sub-boss extras (SPEC_M2 §1). With enabled = false the enemy behaves exactly like a normal Lính Bóng.
    /// </summary>
    [System.Serializable]
    public class EliteSettings
    {
        public bool enabled;
        [Tooltip("Attacks in order; replaces primary/secondary attack.")]
        public AttackPatternStep[] pattern = new AttackPatternStep[0];
        [Tooltip("Rest after each full pattern: the moment to hit or grab.")]
        [Min(0f)] public float breathSeconds = 1.2f;
        [Tooltip("Flinch when a heavy hit lands outside the breath.")]
        [Min(0f)] public float heavyFlinchSeconds = 0.3f;
        [Tooltip("A won grapple finishes the fight at or under this HP ratio.")]
        [Range(0f, 1f)] public float throwFinishRatio = 0.5f;
        [Tooltip("Damage of a won grapple above that ratio (never lethal).")]
        [Min(0)] public int throwDamage = 20;
        [Min(0f)] public float knockdownSeconds = 1f;
        [Min(0.1f)] public float visualScale = 1f;

        [Header("Wrestler sub-boss (bong_vat_luc_si)")]
        [Tooltip("Grabs in a row before he has to breathe (archetype Vat only).")]
        [Min(1)] public int grabsInRow = 1;
        [Tooltip("Pause before the next grab of the same run.")]
        [Min(0f)] public float nextGrabDelaySeconds = 0.3f;
        [Tooltip("Above 0: only this many won grapples beat him; strikes leave him at 1 HP and throwFinishRatio is unused.")]
        [Min(0)] public int throwsToWin;

        public bool NeedsAnotherGrab(int grabsDone) => grabsDone > 0 && grabsDone < grabsInRow;

        /// <summary>Whether the grapple being won now ends the fight.</summary>
        public bool IsThrowFinishing(int throwsAlreadyWon, int currentHealth, int maxHealth) =>
            throwsToWin > 0
                ? throwsAlreadyWon + 1 >= throwsToWin
                : EliteRules.CanFinishByThrow(currentHealth, maxHealth, throwFinishRatio);
    }

    /// <summary>
    /// M1-07: Data-driven Lính Bóng variant definition matching GDD v2 §13.1 & Design/data/dich_thuong.json.
    /// All balance numbers live in ScriptableObject assets under Assets/_Project/Data/Enemies/.
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyDef", menuName = "HacHo/Enemies/Enemy Definition")]
    public class EnemyDef : ScriptableObject
    {
        [Header("Identity (canonical IDs from AGENTS.md)")]
        public string enemyId = "linh_bong_tay_khong";
        public string displayName = "Lính Bóng (Tay không)";
        public EnemyArchetype archetype = EnemyArchetype.TayKhong;
        public string dropWeaponId = "";
        [Tooltip("Weapon left on the ground when defeated (asset matching dropWeaponId).")]
        public WeaponDef dropWeapon;

        [Header("Stats")]
        [Min(1)] public int maxHealth = 20;
        [Min(0.1f)] public float moveSpeedFactor = 0.62f;
        [Min(1f)] public float detectRange = 16f;
        [Min(0.5f)] public float preferredRange = 1.6f;
        [Min(0.5f)] public float attackRange = 1.75f;
        [Min(0f)] public float retreatRange = 0f;
        [Min(0.2f)] public float attackCooldownSeconds = 1.6f;

        [Header("Attacks")]
        public AttackDef primaryAttack;
        public AttackDef secondaryAttack;
        [Min(0f)] public float lungeSpeed = 0f;

        [Header("Guard & Feint Reaction (linh_bong_tay_khong)")]
        public bool canGuard;
        [Range(0f, 1f)] public float guardChance = 0.55f;
        [Min(0.1f)] public float guardDurationSeconds = 0.75f;
        [Min(0.1f)] public float feintOpenSeconds = 0.5f;

        [Header("Mud Projectile (linh_bong_nem_bun)")]
        [Min(1f)] public float projectileSpeed = 7.5f;
        [Min(0.2f)] public float projectileLifetime = 2.2f;
        [Range(0.1f, 1f)] public float mudSlowMultiplier = 0.6f;
        [Min(0.1f)] public float mudSlowSeconds = 1.0f;

        [Header("Grapple (linh_bong_vat)")]
        [Min(0.5f)] public float grabLungeRange = 2.2f;
        [Min(1f)] public float grabLungeSpeed = 5.5f;
        [Min(0.2f)] public float grabLungeDuration = 0.35f;
        [Tooltip("Centre-to-centre X distance at which the lunge latches onto Truong.")]
        [Min(0.3f)] public float grabContactRangeX = 1.25f;
        [Tooltip("Max vertical offset for the latch; jumping Truong is out of reach.")]
        [Min(0.1f)] public float grabContactRangeY = 0.9f;

        [Header("Surrender & Flee (GDD v2 §6 & §12)")]
        [Min(0.5f)] public float kneelDurationSeconds = 3.0f;
        [Min(0.2f)] public float fleeSpeedFactor = 1.15f;

        [Header("Brain Tuning (timing, spacing, knockback)")]
        public EnemyBrainTuning tuning = new EnemyBrainTuning();

        [Header("Sub-boss")]
        public EliteSettings elite = new EliteSettings();

        [Header("Grey-box Dong Ho Visual Distinction")]
        public Color bodyColor = new Color(0.184f, 0.290f, 0.420f, 1f); // Xanh Chàm #2F4A6B
        public Color accentColor = new Color(0.851f, 0.643f, 0.255f, 1f); // Vàng Hoa Hòe #D9A441
    }
}
