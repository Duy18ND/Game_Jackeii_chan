using System;
using UnityEngine;

namespace HacHo
{
    [Serializable]
    public class AudioMixSettings
    {
        [Min(0f)] public float crossfadeSeconds = 1.5f;
        [Tooltip("Music and ambience gain while a drum cue or a grapple is active.")]
        [Range(0f, 1f)] public float duckGain = 0.35f;
        [Min(0f)] public float duckAttackSeconds = 0.08f;
        [Min(0f)] public float duckReleaseSeconds = 0.5f;
        [Min(1)] public int sfxSources = 14;

        [Header("Fighter movement sounds")]
        [Tooltip("Distance walked between two footsteps (world units).")]
        [Min(0.1f)] public float footstepStride = 1.5f;
        [Min(0f)] public float footstepMinSpeed = 0.5f;
        [Tooltip("Shorter time in the air makes no landing sound.")]
        [Min(0f)] public float landMinAirSeconds = 0.12f;
    }
}
