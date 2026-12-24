using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Shared M0 runtime debug & difficulty state (0 GC when log unused).
    /// </summary>
    public static class M0DebugState
    {
        public static bool ShowHitboxes { get; private set; }
        // Debug.Log captures a stack trace per call and causes frame hitches; only log in Editor/development builds.
        public static bool LogAttackFrames { get; set; } = UnityEngine.Debug.isDebugBuild;
        public static bool SlowMotionActive { get; private set; }
        public static DifficultyLevel CurrentDifficulty { get; private set; } = DifficultyLevel.Normal;
        public static DifficultyConfig ActiveDifficultyConfig { get; set; }

        public static string LastAttackSummary { get; set; } = "—";
        public static string ArenaStatusText { get; set; } = "";
        public static float ActiveChargeRatio { get; set; }

        private static readonly string[] _frameLogs = new string[8];
        private static int _logWriteIndex;
        private static int _logCount;

        public static event Action<bool> OnShowHitboxesChanged;
        public static event Action<DifficultyLevel> OnDifficultyChanged;

        public static DifficultySettings CurrentDifficultySettings =>
            ActiveDifficultyConfig != null
                ? ActiveDifficultyConfig.Get(CurrentDifficulty)
                : new DifficultySettings
                {
                    parryFrames = 6,
                    guardDrainMultiplier = 1.0f,
                    grappleWarnSeconds = 0.4f,
                    sapNgaWindowSeconds = 0.5f,
                    enemyDamageMultiplier = 1.0f,
                    maxSimultaneousAttackers = 4,
                    shopPriceMultiplier = 1.0f
                };

        public static void SetShowHitboxes(bool show)
        {
            if (ShowHitboxes == show) return;
            ShowHitboxes = show;
            OnShowHitboxesChanged?.Invoke(show);
        }

        public static void ToggleShowHitboxes() => SetShowHitboxes(!ShowHitboxes);

        public static void SetSlowMotion(bool slow)
        {
            SlowMotionActive = slow;
            Time.timeScale = slow ? 0.25f : 1.0f;
            Time.fixedDeltaTime = (1f / 60f) * Time.timeScale;
        }

        public static void ToggleSlowMotion() => SetSlowMotion(!SlowMotionActive);

        public static void SetDifficulty(DifficultyLevel level)
        {
            CurrentDifficulty = level;
            OnDifficultyChanged?.Invoke(level);
        }

        public static void CycleDifficulty() => SetDifficulty(CurrentDifficulty.Next());

        public static void PushFrameLog(string message)
        {
            if (!LogAttackFrames) return;
            _frameLogs[_logWriteIndex] = message;
            _logWriteIndex = (_logWriteIndex + 1) % _frameLogs.Length;
            if (_logCount < _frameLogs.Length) _logCount++;
            UnityEngine.Debug.Log($"[HacHo FrameLog] {message}");
        }

        public static int GetFrameLogCount() => _logCount;

        public static string GetFrameLogAt(int reverseAgeIndex)
        {
            if (reverseAgeIndex < 0 || reverseAgeIndex >= _logCount) return string.Empty;
            int idx = (_logWriteIndex - 1 - reverseAgeIndex + _frameLogs.Length * 2) % _frameLogs.Length;
            return _frameLogs[idx];
        }

        public static void ResetOnSceneLoad()
        {
            SetSlowMotion(false);
            LastAttackSummary = "—";
            ArenaStatusText = "";
            ActiveChargeRatio = 0f;
            _logWriteIndex = 0;
            _logCount = 0;
        }
    }
}
