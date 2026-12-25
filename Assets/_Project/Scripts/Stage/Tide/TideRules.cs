using System;

namespace HacHo
{
    /// <summary>Pure rules for what the water does to Truong and to a raft.</summary>
    public static class TideRules
    {
        private const float Tolerance = 0.05f;

        public static float SurfaceY(float level, float lowY, float highY) => lowY + (highY - lowY) * level;

        /// <summary>Too deep to stand: the water carries him back.</summary>
        public static bool IsSweptAway(float feetY, float surfaceY, float wadeDepth) => surfaceY - feetY > wadeDepth;

        /// <summary>Mud at low water and shallow water both slow him; roots and bridges do not.</summary>
        public static bool IsSlowed(float feetY, float surfaceY, float mudTopY, bool muddy)
        {
            return feetY < surfaceY - Tolerance || (muddy && feetY <= mudTopY + Tolerance);
        }

        /// <summary>Stays dry at the highest water, so it is a safe place to be carried back to.</summary>
        public static bool IsAlwaysDry(float feetY, float highY) => feetY >= highY;

        /// <summary>A raft lies on the ground until the water lifts it.</summary>
        public static float RaftTopY(float surfaceY, float restTopY, float freeboard) => Math.Max(restTopY, surfaceY + freeboard);
    }
}
