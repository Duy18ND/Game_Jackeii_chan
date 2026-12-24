using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Contract implemented by any enemy or boss that can participate in wrestling grapples (M1-01/M1-03/M2+).
    /// </summary>
    public interface IGrappleTarget
    {
        Transform Transform { get; }
        HealthComponent Health { get; }
        float BodyHalfWidth { get; }

        /// <summary>True when enemy hitbox is currently active (GDD v2 §6.1: grabbing fails and Truong gets hit).</summary>
        bool IsAttackActive { get; }

        /// <summary>True when enemy is stunned/staggered (M1-03: instant grapple with +30% advantage).</summary>
        bool IsStaggered { get; }

        /// <summary>False if dead, kneeling/surrendered, fleeing, or ungrabbable.</summary>
        bool CanBeGrappled { get; }

        void OnGrappleEntered(Transform grappler);
        void OnGrappleLostThrownByPlayer(int throwDirection);
        void OnGrappleWonAgainstPlayer(int pushDirection);
        void OnGrappleReleased(bool staggerEnemy, float staggerSeconds, int pushDirection);
    }
}
