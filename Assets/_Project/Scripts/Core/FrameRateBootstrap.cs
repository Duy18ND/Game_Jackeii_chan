using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Locks the game to 60 updates per second before the first scene loads.
    /// Attack data is authored in frames at 60 fps (CombatCalculator.ReferenceFps), so physics steps at
    /// 1/60 s and rendering targets 60 fps:
    /// - PC with a ~60 Hz monitor: VSync on (60 fps, no tearing).
    /// - PC with a faster monitor (120/144 Hz): VSync off + targetFrameRate 60.
    /// - WebGL: the browser drives the frame loop (requestAnimationFrame); Unity advises leaving
    ///   targetFrameRate at its default there, so only the physics step is set.
    /// Combat timers already run on seconds, so gameplay stays correct even if a frame rate is missed.
    /// </summary>
    public static class FrameRateBootstrap
    {
        public const int TargetFps = (int)CombatCalculator.ReferenceFps;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Apply()
        {
            Time.fixedDeltaTime = 1f / TargetFps;

#if !UNITY_WEBGL
            double refresh = Screen.currentResolution.refreshRateRatio.value;
            bool sixtyHz = refresh > 58.5 && refresh < 61.5;
            QualitySettings.vSyncCount = sixtyHz ? 1 : 0;
            Application.targetFrameRate = sixtyHz ? -1 : TargetFps;
#endif
        }
    }
}
