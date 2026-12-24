using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Area backdrops along a whole level: one controller for the chain of
    /// areas, so neighbouring joints never fight over the same renderers. Each area lists its far layers;
    /// joint i (between area i and i + 1) fades area i out and area i + 1 in while the camera goes from
    /// fadeStartX[i] to fadeEndX[i]. X values are relative to this object, so a prefab can sit anywhere.
    /// Shared layers (sky, mountains, clouds) are not listed and never change.
    /// Alpha is stepped (fadeSteps) to keep the flat woodblock look. A joint with start == end is a hard cut.
    /// <see cref="ForceArea"/> overrides the camera and shows one area only (AreaCutTransition swaps areas
    /// while the screen is black). Zero GC per frame: buffers are made once, and a renderer is only written
    /// when its area's alpha changes.
    /// </summary>
    public class AreaCrossfade : MonoBehaviour
    {
        [Serializable]
        public class AreaLayers
        {
            [Tooltip("Area id, for reading the Inspector (e.g. man1_ruong_bun).")]
            public string id;

            [Tooltip("Far layers of this area.")]
            public SpriteRenderer[] renderers = new SpriteRenderer[0];
        }

        [Tooltip("Camera driving the fade. Defaults to Camera.main.")]
        [SerializeField] private Transform cameraTransform;

        [Tooltip("Areas in walking order, left to right.")]
        [SerializeField] private AreaLayers[] areas = new AreaLayers[0];

        [Tooltip("Per joint (areas - 1 entries): camera X, relative to this object, where the fade starts.")]
        [SerializeField] private float[] fadeStartX = new float[0];

        [Tooltip("Per joint: camera X, relative to this object, where the next area is fully shown (~1 screen later).")]
        [SerializeField] private float[] fadeEndX = new float[0];

        [Tooltip("Number of alpha steps. 0 = smooth.")]
        [Range(0, 16)] [SerializeField] private int fadeSteps = 6;

        private float[] _weights;
        private float[] _applied;

        private int _forcedArea = -1;

        public int AreaCount => areas != null ? areas.Length : 0;

        /// <summary>Shows only this area, whatever the camera does, until <see cref="ReleaseArea"/>.</summary>
        public void ForceArea(int index)
        {
            _forcedArea = Mathf.Clamp(index, 0, Mathf.Max(0, AreaCount - 1));
        }

        public void ReleaseArea() => _forcedArea = -1;

        /// <summary>Area that X (world) is in: joints split at the middle of their fade range.</summary>
        public int AreaIndexAt(float worldX) => AreaIndexAt(worldX - transform.position.x, fadeStartX, fadeEndX, AreaCount);

        /// <summary>World X of the split between area i and i + 1.</summary>
        public float BoundaryWorldX(int joint) => transform.position.x + (fadeStartX[joint] + fadeEndX[joint]) * 0.5f;

        public int JointCount => Mathf.Min(Mathf.Max(0, AreaCount - 1), Mathf.Min(fadeStartX.Length, fadeEndX.Length));

        /// <summary>Area index for X relative to the controller. Public and static for EditMode tests.</summary>
        public static int AreaIndexAt(float x, float[] startX, float[] endX, int areaCount)
        {
            if (areaCount <= 0) return 0;
            int joints = Mathf.Min(areaCount - 1, Mathf.Min(startX != null ? startX.Length : 0, endX != null ? endX.Length : 0));
            for (int j = 0; j < joints; j++)
            {
                if (x < (startX[j] + endX[j]) * 0.5f) return j;
            }

            return joints;
        }

        /// <summary>Set up from an editor builder (values are serialized with the scene or prefab).</summary>
        public void Configure(Transform cam, AreaLayers[] areaLayers, float[] startX, float[] endX, int steps = 6)
        {
            cameraTransform = cam;
            areas = areaLayers ?? new AreaLayers[0];
            fadeStartX = startX ?? new float[0];
            fadeEndX = endX ?? new float[0];
            fadeSteps = Mathf.Clamp(steps, 0, 16);
            _weights = null;
        }

        private void Start()
        {
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
            EnsureBuffers();
        }

        private void EnsureBuffers()
        {
            int n = AreaCount;
            if (_weights != null && _weights.Length == n) return;
            _weights = new float[n];
            _applied = new float[n];
            for (int i = 0; i < n; i++) _applied[i] = -1f; // force the first write
        }

        private void LateUpdate()
        {
            if (cameraTransform == null || AreaCount == 0) return;
            EnsureBuffers();
            if (_forcedArea >= 0)
            {
                for (int i = 0; i < _weights.Length; i++) _weights[i] = i == _forcedArea ? 1f : 0f;
            }
            else
            {
                ComputeWeights(cameraTransform.position.x - transform.position.x, fadeStartX, fadeEndX, fadeSteps, _weights);
            }

            for (int i = 0; i < _weights.Length; i++)
            {
                if (Mathf.Approximately(_weights[i], _applied[i])) continue;
                _applied[i] = _weights[i];
                if (areas[i] != null) SetAlpha(areas[i].renderers, _weights[i]);
            }
        }

        /// <summary>
        /// Visibility of each area for camera X (relative): 1 inside an area, (1 - t, t) across joint i.
        /// Joints must be in order and not overlap. Missing joint entries count as a hard cut at +infinity.
        /// Public and static for EditMode tests.
        /// </summary>
        public static void ComputeWeights(float x, float[] startX, float[] endX, int steps, float[] weights)
        {
            int n = weights.Length;
            for (int i = 0; i < n; i++) weights[i] = 0f;
            if (n == 0) return;

            int joints = Mathf.Min(n - 1, Mathf.Min(startX != null ? startX.Length : 0, endX != null ? endX.Length : 0));
            for (int j = 0; j < joints; j++)
            {
                if (x <= startX[j])
                {
                    weights[j] = 1f;
                    return;
                }

                if (x < endX[j] && endX[j] > startX[j])
                {
                    float t = Mathf.InverseLerp(startX[j], endX[j], x);
                    if (steps > 0) t = Mathf.Round(t * steps) / steps;
                    weights[j] = 1f - t;
                    weights[j + 1] = t;
                    return;
                }
            }

            weights[joints] = 1f;
        }

        private static void SetAlpha(SpriteRenderer[] group, float alpha)
        {
            if (group == null) return;
            for (int i = 0; i < group.Length; i++)
            {
                SpriteRenderer r = group[i];
                if (r == null) continue;
                Color c = r.color;
                c.a = alpha;
                r.color = c;
                r.enabled = alpha > 0.001f;
            }
        }
    }
}
