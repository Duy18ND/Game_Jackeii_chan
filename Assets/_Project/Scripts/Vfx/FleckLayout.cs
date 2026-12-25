using System;

namespace HacHo
{
    /// <summary>M4-05: deterministic fleck placement and twinkle.</summary>
    public static class FleckLayout
    {
        /// <summary>Stable pseudo-random value in [0, 1).</summary>
        public static float Hash(int index, int salt)
        {
            unchecked
            {
                uint h = (uint)(index * 374761393 + salt * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h % 10000u) / 10000f;
            }
        }

        public static float Phase(float time, float period, int index)
        {
            float v = time / Math.Max(0.05f, period) + Hash(index, 3);
            return v - (float)Math.Floor(v);
        }

        /// <summary>0 at the ends of the cycle, 1 in the middle.</summary>
        public static float Glow(float phase) => 1f - Math.Abs(phase * 2f - 1f);
    }
}
