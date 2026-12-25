using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>Temporary sound of waves, used until a real clip is assigned.</summary>
    public static class WaveSound
    {
        private const int SampleRate = 22050;

        public static AudioClip Create(float seconds)
        {
            var data = new float[Mathf.Max(256, Mathf.CeilToInt(seconds * SampleRate))];
            var random = new System.Random(40);
            float low = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                float t = (float)i / data.Length;
                low += ((float)random.NextDouble() * 2f - 1f - low) * 0.12f; // low-pass: surf, not hiss
                float swell = 0.5f - 0.5f * (float)Math.Cos(2.0 * Math.PI * 3.0 * t); // three waves
                data[i] = Mathf.Clamp(low * swell * (0.5f + 0.5f * t) * 2.2f, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create("Sfx_SongTrieu_Tam", data.Length, 1, SampleRate, stream: false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
