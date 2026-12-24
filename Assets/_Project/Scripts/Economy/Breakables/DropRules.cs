using System;

namespace HacHo
{
    /// <summary>Pure drop table maths. Rolls are passed in (0..1) so tests need no random state.</summary>
    public static class DropRules
    {
        public static int RollCoins(int min, int max, float roll01)
        {
            int low = Math.Max(0, min);
            int high = Math.Max(low, max);
            int offset = (int)(Math.Max(0f, roll01) * (high - low + 1));
            return Math.Min(high, low + offset);
        }

        public static bool RollXoi(float chance, float roll01) => chance >= 1f || roll01 < chance;

        /// <summary>Splits a coin total into big and small coin objects without losing value.</summary>
        public static void SplitCoins(int total, int bigValue, int smallValue, out int bigCount, out int smallCount, out int remainder)
        {
            int left = Math.Max(0, total);
            bigCount = bigValue > 0 ? left / bigValue : 0;
            left -= bigCount * Math.Max(0, bigValue);
            smallCount = smallValue > 0 ? left / smallValue : 0;
            remainder = left - smallCount * Math.Max(0, smallValue);
        }
    }
}
