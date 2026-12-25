using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Player volume settings (0..1). The settings menu sets these and persists them; players read the
    /// Output values. Ambience follows the sfx volume.
    /// </summary>
    public static class AudioVolumes
    {
        private static float _master = 1f;
        private static float _music = 1f;
        private static float _sfx = 1f;
        private static float _drum = 1f;

        public static event Action Changed;

        public static float Master { get => _master; set => Set(ref _master, value); }
        public static float Music { get => _music; set => Set(ref _music, value); }
        public static float Sfx { get => _sfx; set => Set(ref _sfx, value); }
        public static float Drum { get => _drum; set => Set(ref _drum, value); }

        public static float MusicOutput => _master * _music;
        public static float SfxOutput => _master * _sfx;
        public static float DrumOutput => _master * _drum;

        public static void Reset()
        {
            Master = 1f;
            Music = 1f;
            Sfx = 1f;
            Drum = 1f;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Changed = null;
            _master = _music = _sfx = _drum = 1f;
        }

        private static void Set(ref float field, float value)
        {
            float clamped = float.IsNaN(value) ? 0f : Math.Max(0f, Math.Min(1f, value));
            if (clamped == field) return;
            field = clamped;
            Changed?.Invoke();
        }
    }
}
