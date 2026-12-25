using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Rocking boat numbers. Chốt/đề xuất in Design/docs/04 §3: ±15° range, slide past ±12°, 10 damage in the water.
    /// The rest is Đề xuất.
    /// </summary>
    [Serializable]
    public class RockingBoatSettings
    {
        [Header("Tilt (degrees)")]
        [Min(0f)] public float maxAngle = 15f;
        [Tooltip("Past this angle whoever stands at the low edge slides off.")]
        [Min(0f)] public float slipAngle = 12f;
        [Tooltip("The hull turns red past this angle, as a warning.")]
        [Min(0f)] public float warningAngle = 9f;
        [Tooltip("Tilt caused by one person of weight 1 standing at the very edge.")]
        [Min(0f)] public float degreesAtEdge = 10f;
        [Tooltip("How fast the boat follows the weight on it, degrees per second.")]
        [Min(0.1f)] public float followDegreesPerSecond = 25f;

        [Header("Standing long at the edge")]
        [Tooltip("The edge zone starts at this fraction of the half width.")]
        [Range(0f, 1f)] public float edgeStart = 0.7f;
        [Min(0f)] public float leanDegreesPerSecond = 2f;
        [Min(0f)] public float maxLeanDegrees = 8f;
        [Min(0f)] public float leanRecoveryPerSecond = 10f;
        [Tooltip("Time spent sliding at the low edge before falling: a last chance to step back or jump.")]
        [Min(0f)] public float slideSeconds = 0.35f;

        [Header("Water")]
        [Min(0)] public int waterDamage = 10;
        [Min(0f)] public float waterHitstunSeconds = 0.3f;
        [Tooltip("Feet this far under the deck count as fallen into the water.")]
        [Min(0.1f)] public float fallDepth = 1.2f;
    }
}
