using System;
using UnityEngine;

namespace HacHo
{
    [Serializable]
    public class AmbienceEntry
    {
        public AmbienceId id;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 0.3f;
    }
}
