using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// A High hitbox usually passes over a crouched hurtbox without touching it, so the dodge is detected
    /// against the box Truong would have had standing up.
    /// </summary>
    public static class CrouchDodgeRules
    {
        public static bool WouldHitStanding(Vector2 attackerFeet, int facing, Vector2 hitboxOffset, Vector2 hitboxSize,
            Vector2 targetFeet, float standingWidth, float standingHeight)
        {
            float centerX = attackerFeet.x + hitboxOffset.x * (facing >= 0 ? 1 : -1);
            float centerY = attackerFeet.y + hitboxOffset.y;
            return Mathf.Abs(centerX - targetFeet.x) < (hitboxSize.x + standingWidth) * 0.5f
                && centerY + hitboxSize.y * 0.5f > targetFeet.y
                && centerY - hitboxSize.y * 0.5f < targetFeet.y + standingHeight;
        }
    }
}
