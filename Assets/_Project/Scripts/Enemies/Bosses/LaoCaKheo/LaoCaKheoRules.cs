using System;

namespace HacHo
{
    /// <summary>Pure rules of Lão Cà Kheo, covered by M6StageTests.</summary>
    public static class LaoCaKheoRules
    {
        /// <summary>On stilts only a Low hit counts, whatever weapon or move it comes from.</summary>
        public static bool ShakesStilts(LaoCaKheoStage stage, AttackHeight height)
        {
            return stage == LaoCaKheoStage.OnStilts && height == AttackHeight.Thap;
        }

        public static bool IgnoresHits(LaoCaKheoState state)
        {
            return state == LaoCaKheoState.Dormant || state == LaoCaKheoState.Steadying || state == LaoCaKheoState.Kneeling;
        }

        /// <summary>The whole of phase 2 is open to K. A grab during the blow itself fails in GrappleSystem.</summary>
        public static bool CanBeGrappled(LaoCaKheoStage stage, LaoCaKheoState state)
        {
            if (stage != LaoCaKheoStage.OffBalance) return false;
            return state == LaoCaKheoState.Approach || state == LaoCaKheoState.Startup || state == LaoCaKheoState.Active
                || state == LaoCaKheoState.Recovery || state == LaoCaKheoState.LostStance;
        }

        public static bool CanBeStaggered(LaoCaKheoState state)
        {
            return state == LaoCaKheoState.Approach || state == LaoCaKheoState.Startup || state == LaoCaKheoState.Active
                || state == LaoCaKheoState.Recovery || state == LaoCaKheoState.LostStance;
        }

        /// <summary>A stride follows every few blows; he cannot take one off balance.</summary>
        public static LaoCaKheoMove NextMove(LaoCaKheoStage stage, int blowsSinceStride, int blowsPerStride, bool hasRoom)
        {
            return stage == LaoCaKheoStage.OnStilts && hasRoom && blowsSinceStride >= blowsPerStride
                ? LaoCaKheoMove.BuocDai
                : LaoCaKheoMove.BoCon;
        }

        /// <summary>Where a stride over Truong ends; false when the wall leaves no room behind him.</summary>
        public static bool TryGetStrideLanding(float bossX, float playerX, float landingDistance, float minDistance,
            float minX, float maxX, out float landingX)
        {
            int direction = playerX >= bossX ? 1 : -1;
            landingX = Math.Max(minX, Math.Min(maxX, playerX + direction * landingDistance));
            return (landingX - playerX) * direction >= minDistance;
        }
    }
}
