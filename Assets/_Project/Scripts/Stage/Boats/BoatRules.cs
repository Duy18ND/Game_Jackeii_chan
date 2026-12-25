using UnityEngine;

namespace HacHo
{
    /// <summary>Pure boat row geometry, covered by M5BossTests.</summary>
    public static class BoatRules
    {
        /// <summary>Index of the boat whose deck is closest to x, or -1 when no boat takes people back.</summary>
        public static int FindNearest(float x, float[] centers, float[] halfWidths, bool[] accepts)
        {
            int best = -1;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < centers.Length; i++)
            {
                if (!accepts[i]) continue;
                float distance = Mathf.Max(0f, Mathf.Abs(x - centers[i]) - halfWidths[i]);
                if (distance >= bestDistance) continue;
                best = i;
                bestDistance = distance;
            }
            return best;
        }

        /// <summary>Widest gap a plain jump clears: his box may leave and land with only a corner on the deck.</summary>
        public static float MaxJumpGap(float moveSpeed, float timeToJumpApex, float coyoteTime, float bodyWidth)
        {
            return moveSpeed * (timeToJumpApex * 2f + coyoteTime) + bodyWidth;
        }

        /// <summary>Length of a row: a water gap before, between and after the boats.</summary>
        public static float RowLength(int boatCount, float boatWidth, float gap)
        {
            return boatCount * boatWidth + (boatCount + 1) * gap;
        }
    }
}
