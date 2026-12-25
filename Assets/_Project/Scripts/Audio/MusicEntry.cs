using System;
using UnityEngine;

namespace HacHo
{
    [Serializable]
    public class MusicEntry
    {
        public MusicId id;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 0.55f;
    }
}
