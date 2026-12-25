using System;

namespace HacHo
{
    /// <summary>Crossfade and ducking maths.</summary>
    public static class MusicMix
    {
        /// <summary>Moves progress (0..1) forward; a zero duration jumps to the end.</summary>
        public static float Advance(float progress, float deltaSeconds, float durationSeconds)
        {
            if (durationSeconds <= 0f) return 1f;
            return Math.Min(1f, progress + Math.Max(0f, deltaSeconds) / durationSeconds);
        }

        /// <summary>Equal-power gain of the incoming track.</summary>
        public static float FadeIn(float progress) => (float)Math.Sin(Clamp01(progress) * Math.PI * 0.5);

        /// <summary>Equal-power gain of the outgoing track.</summary>
        public static float FadeOut(float progress) => (float)Math.Cos(Clamp01(progress) * Math.PI * 0.5);

        /// <summary>Steps the duck gain towards duckGain while ducked, back to 1 otherwise.</summary>
        public static float Duck(float current, bool ducked, float duckGain, float attackSeconds,
            float releaseSeconds, float deltaSeconds)
        {
            float target = ducked ? Clamp01(duckGain) : 1f;
            float seconds = target < current ? attackSeconds : releaseSeconds;
            if (seconds <= 0f) return target;
            float step = (1f - Clamp01(duckGain)) * Math.Max(0f, deltaSeconds) / seconds;
            return target < current ? Math.Max(target, current - step) : Math.Min(target, current + step);
        }

        private static float Clamp01(float value) => Math.Max(0f, Math.Min(1f, value));
    }
}
