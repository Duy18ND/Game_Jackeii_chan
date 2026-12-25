using System;

namespace HacHo
{
    /// <summary>M4-05: pure playback maths.</summary>
    public static class VfxTimeline
    {
        public static float Duration(float durationSeconds, float frameSeconds, int frameCount)
        {
            if (durationSeconds > 0f) return durationSeconds;
            return Math.Max(1, frameCount) * Math.Max(0.01f, frameSeconds);
        }

        public static int FrameIndex(float age, float frameSeconds, int frameCount, bool loop)
        {
            if (frameCount <= 1 || age <= 0f) return 0;
            int index = (int)(age / Math.Max(0.01f, frameSeconds));
            return loop ? index % frameCount : Math.Min(index, frameCount - 1);
        }

        public static float Progress(float age, float duration) =>
            duration <= 0f ? 1f : Math.Min(1f, Math.Max(0f, age / duration));

        public static float Alpha(float progress, float fadeStart, float baseAlpha)
        {
            if (progress <= fadeStart || fadeStart >= 1f) return baseAlpha;
            return baseAlpha * Math.Max(0f, (1f - progress) / (1f - fadeStart));
        }

        public static float Scale(float progress, float start, float end)
        {
            float inv = 1f - progress;
            return start + (end - start) * (1f - inv * inv); // ease out
        }
    }
}
