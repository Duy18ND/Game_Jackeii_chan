using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Drives the global wind read by the HacHo/WindSway shader (trees, bamboo, grass, reeds, flags).
    /// One per scene. Sets two global shader values every frame, zero GC:
    ///   _HacHoWindStrength : base strength * smooth gusts (Perlin noise)
    ///   _HacHoWindTime     : accumulated game time (stops during hit-stop, so the world freezes too)
    /// Stronger wind for an area (e.g. đầu đê) = call SetStrengthMultiplier from a trigger or section.
    /// </summary>
    public class WindController : MonoBehaviour
    {
        private static readonly int StrengthId = Shader.PropertyToID("_HacHoWindStrength");
        private static readonly int TimeId = Shader.PropertyToID("_HacHoWindTime");

        [Tooltip("Base wind strength. 1 = gentle village breeze.")]
        [Min(0f)] [SerializeField] private float baseStrength = 1f;

        [Tooltip("How much gusts add on top of the base (0 = steady wind).")]
        [Range(0f, 1f)] [SerializeField] private float gustAmount = 0.35f;

        [Tooltip("Gust changes per second.")]
        [Min(0.01f)] [SerializeField] private float gustFrequency = 0.25f;

        [Tooltip("Seconds to blend to a new strength multiplier.")]
        [Min(0.01f)] [SerializeField] private float blendSeconds = 1.5f;

        private float _multiplier = 1f;
        private float _targetMultiplier = 1f;
        private float _windTime;

        public void SetStrengthMultiplier(float multiplier) => _targetMultiplier = Mathf.Max(0f, multiplier);

        private void OnEnable()
        {
            _windTime = 0f;
            Push(0f);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _windTime += dt;
            _multiplier = Mathf.MoveTowards(_multiplier, _targetMultiplier, dt / blendSeconds);
            float gust = (Mathf.PerlinNoise(_windTime * gustFrequency, 0.37f) - 0.5f) * 2f * gustAmount;
            Push(baseStrength * _multiplier * (1f + gust));
        }

        private void OnDisable() => Shader.SetGlobalFloat(StrengthId, 0f);

        private void Push(float strength)
        {
            Shader.SetGlobalFloat(StrengthId, strength);
            Shader.SetGlobalFloat(TimeId, _windTime);
        }
    }
}
