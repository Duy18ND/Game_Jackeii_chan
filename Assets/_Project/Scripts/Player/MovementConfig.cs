using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Tunable horizontal movement, jump, and crouch parameters loaded from Design/data/so_lieu_chien_dau.json.
    /// Keep all balancing numbers inside ScriptableObjects rather than hardcoding in MonoBehaviours.
    /// </summary>
    [CreateAssetMenu(fileName = "MovementConfig", menuName = "HacHo/Config/Movement Config")]
    public class MovementConfig : ScriptableObject
    {
        [Header("Horizontal Movement (so_lieu_chien_dau.json -> di_chuyen)")]
        [Tooltip("Walking speed in Unity units/sec (default 4.0 = 64 px/s at PPU 16).")]
        [Min(0.1f)] public float moveSpeed = 4.0f;

        [Tooltip("Speed multiplier when moving in mud (bun_cham = 0.4 slow -> 0.6 multiplier).")]
        [Range(0.1f, 1f)] public float mudSpeedMultiplier = 0.6f;

        [Tooltip("Rate at which knockback velocity decays to zero, in units/s^2.")]
        [Min(0f)] public float knockbackDeceleration = 18f;

        [Header("Jump (exact apex height & timing)")]
        [Tooltip("Jump apex height in Unity units (default 2.5 units = 40 px at PPU 16).")]
        [Min(0.1f)] public float jumpHeight = 2.5f;

        [Tooltip("Time in seconds to reach jump apex (default 0.35s).")]
        [Min(0.05f)] public float timeToJumpApex = 0.35f;

        [Tooltip("Maximum downward fall speed in Unity units/sec.")]
        [Min(1f)] public float maxFallSpeed = 20.0f;

        [Tooltip("Jumps before landing: 1 for Truong, 2 for Lam (GDD v2 §3).")]
        [Min(1)] public int maxJumps = 1;

        [Header("Jump Feel Assist")]
        [Tooltip("Grace window after stepping off a ledge where Jump still triggers.")]
        [Min(0f)] public float coyoteTime = 0.08f;

        [Tooltip("Input buffer window before touching ground where Jump queues.")]
        [Min(0f)] public float jumpBufferTime = 0.10f;

        [Header("Fighter Dimensions & Crouch (PPU 16: 48 px = 3.0 units)")]
        [Tooltip("Standing collider width in Unity units.")]
        [Min(0.25f)] public float standingWidth = 1.0f;

        [Tooltip("Standing collider height in Unity units (48 px / 16 PPU = 3.0).")]
        [Min(0.5f)] public float standingHeight = 3.0f;

        [Tooltip("Hitbox/hurtbox height ratio while crouching (ngoi_hitbox = 0.6 -> 60%).")]
        [Range(0.3f, 0.9f)] public float crouchHeightRatio = 0.6f;

        [Tooltip("Whether the fighter can move horizontally while crouching (0 = stationary crouch).")]
        [Range(0f, 1f)] public float crouchMoveMultiplier = 0.0f;

        [Header("Collision")]
        [Tooltip("Layer mask treated as solid ground and platforms.")]
        public LayerMask groundMask = 1 << 6; // Layer 6: Ground

        [Tooltip("Small skin width to avoid collider snagging against seams.")]
        [Min(0.005f)] public float skinWidth = 0.02f;

        /// <summary>Negative gravity acceleration (units/s^2) derived from jumpHeight and timeToJumpApex.</summary>
        public float Gravity => ComputeGravity(jumpHeight, timeToJumpApex);

        /// <summary>Positive initial jump velocity (units/s) derived from jumpHeight and timeToJumpApex.</summary>
        public float JumpVelocity => ComputeJumpVelocity(jumpHeight, timeToJumpApex);

        /// <summary>Crouched collider height (units) = standingHeight * crouchHeightRatio.</summary>
        public float CrouchHeight => ComputeCrouchHeight(standingHeight, crouchHeightRatio);

        /// <summary>Whether another jump may start in mid-air. The first jump belongs to the ground (or coyote time).</summary>
        public static bool CanAirJump(int maxJumps, int airJumpsUsed) => airJumpsUsed < maxJumps - 1;

        public static float ComputeGravity(float height, float apexTime)
        {
            float t = Mathf.Max(0.01f, apexTime);
            return -(2f * Mathf.Max(0.01f, height)) / (t * t);
        }

        public static float ComputeJumpVelocity(float height, float apexTime)
        {
            float t = Mathf.Max(0.01f, apexTime);
            return (2f * Mathf.Max(0.01f, height)) / t;
        }

        public static float ComputeCrouchHeight(float height, float ratio)
        {
            return Mathf.Max(0.1f, height * Mathf.Clamp(ratio, 0.1f, 1f));
        }
    }
}
