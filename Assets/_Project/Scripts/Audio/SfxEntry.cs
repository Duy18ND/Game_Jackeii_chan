using System;
using UnityEngine;

namespace HacHo
{
    [Serializable]
    public class SfxEntry
    {
        public SfxId id;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 0.8f;
        [Tooltip("Random pitch variation, +- this fraction.")]
        [Range(0f, 0.3f)] public float pitchJitter = 0.06f;
        [Tooltip("Shortest time between two starts of this sound (seconds).")]
        [Min(0f)] public float minInterval = 0.05f;
        [Tooltip("Most copies of this sound playing at once.")]
        [Min(1)] public int maxVoices = 3;
    }
}
