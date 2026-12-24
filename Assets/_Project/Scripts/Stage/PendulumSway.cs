using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Swings a hanging sprite (lantern, cloth on a string) around its pivot. Set the sprite pivot to the
    /// hanging point (Top Center). Phase comes from world X so a row of lanterns does not move in lockstep.
    /// Zero GC. Uses game time, so it freezes during hit-stop.
    /// </summary>
    public class PendulumSway : MonoBehaviour
    {
        [Tooltip("Maximum swing in degrees.")]
        [Range(0f, 45f)] [SerializeField] private float amplitudeDegrees = 6f;

        [Tooltip("Seconds for one full swing.")]
        [Min(0.1f)] [SerializeField] private float periodSeconds = 2.4f;

        [Tooltip("Add the global wind strength (WindController) to the swing.")]
        [SerializeField] private bool followWind = true;
        [Tooltip("Degrees the rest angle is pushed downwind (+ = bottom to the right, the scene's wind direction), times wind strength.")]
        [Range(-20f, 20f)] [SerializeField] private float windLeanDegrees = 3f;

        [Tooltip("Snap the angle to whole degrees for a choppier pixel-art look.")]
        [SerializeField] private bool snapToWholeDegrees = true;

        private static readonly int WindStrengthId = Shader.PropertyToID("_HacHoWindStrength");

        private Quaternion _baseRotation;
        private float _phase;
        private float _time;

        private void Start()
        {
            _baseRotation = transform.localRotation;
            _phase = transform.position.x * 0.9f;
        }

        private void Update()
        {
            _time += Time.deltaTime;
            float wind = followWind ? Mathf.Max(0.25f, Shader.GetGlobalFloat(WindStrengthId)) : 1f;
            float swing = Mathf.Sin(_time * (Mathf.PI * 2f / periodSeconds) + _phase) * amplitudeDegrees;
            float angle = (swing + (followWind ? windLeanDegrees : 0f)) * wind;
            if (snapToWholeDegrees) angle = Mathf.Round(angle);
            transform.localRotation = _baseRotation * Quaternion.Euler(0f, 0f, angle);
        }
    }
}
