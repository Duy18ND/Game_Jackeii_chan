using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Global hit-stop (freeze frames) on impact. Frames are counted at 60 fps and timed in
    /// unscaled real time, so the freeze length is the same with or without debug slow motion.
    /// Overlapping requests extend the freeze to the longest remaining one instead of stacking.
    /// After the freeze, time scale goes back to the debug slow-motion value (0.25x or 1x).
    /// </summary>
    public static class HitStopService
    {
        private const float FrameSeconds = 1f / 60f;

        private static float _freezeUntilUnscaled;
        private static HitStopRunner _runner;

        public static bool IsFrozen { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _freezeUntilUnscaled = 0f;
            _runner = null;
            IsFrozen = false;
        }

        public static void Request(int frames)
        {
            if (frames <= 0 || !Application.isPlaying) return;

            float until = Time.unscaledTime + frames * FrameSeconds;
            if (until > _freezeUntilUnscaled) _freezeUntilUnscaled = until;

            EnsureRunner();
            IsFrozen = true;
            Time.timeScale = 0f;
        }

        /// <summary>Called every frame by the runner; ends the freeze when its time is up.</summary>
        internal static void Tick()
        {
            if (!IsFrozen) return;

            if (Time.unscaledTime >= _freezeUntilUnscaled)
            {
                IsFrozen = false;
                Time.timeScale = M0DebugState.SlowMotionActive ? 0.25f : 1f;
            }
            else
            {
                // Keep frozen even if something (e.g. the slow-motion toggle) changed time scale mid-freeze.
                Time.timeScale = 0f;
            }
        }

        private static void EnsureRunner()
        {
            if (_runner != null) return;
            var go = new GameObject("[HitStopService]");
            go.hideFlags = HideFlags.HideInHierarchy;
            Object.DontDestroyOnLoad(go);
            _runner = go.AddComponent<HitStopRunner>();
        }

        private sealed class HitStopRunner : MonoBehaviour
        {
            private void Update() => Tick();

            private void OnDestroy()
            {
                if (_runner != this) return;
                _runner = null;
                if (IsFrozen)
                {
                    IsFrozen = false;
                    Time.timeScale = M0DebugState.SlowMotionActive ? 0.25f : 1f;
                }
            }
        }
    }
}
