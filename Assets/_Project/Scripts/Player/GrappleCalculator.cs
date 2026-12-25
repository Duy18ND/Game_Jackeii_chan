using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Screen-space grapple prompt directions per GDD v2 §6.3 ("trái, phải hoặc xuống, tính theo màn hình").
    /// Up is only used as the opposite of Down when escaping an enemy-initiated grab.
    /// </summary>
    public enum GrappleDirection
    {
        None = 0,
        Left = 1,
        Right = 2,
        Down = 3,
        Up = 4
    }

    /// <summary>
    /// Pure grapple rule & timing math helpers matching GDD v2 §6 & §10.
    /// Covered by EditMode tests in M1SystemsTests.cs.
    /// </summary>
    public static class GrappleCalculator
    {
        /// <summary>
        /// Checks whether two fighters are within edge-to-edge grab reach (default 0.8 units).
        /// </summary>
        public static bool IsWithinGrabRange(float centerDistance, float combinedHalfWidths, float grabRange = 0.8f)
        {
            float edgeDistance = Mathf.Max(0f, Mathf.Abs(centerDistance) - Mathf.Max(0f, combinedHalfWidths));
            return edgeDistance <= Mathf.Max(0f, grabRange) + 0.0001f;
        }

        /// <summary>
        /// M1-03: Grappling a staggered enemy enters immediately with +30% starting advantage.
        /// </summary>
        public static float CalculateStartingAdvantage(
            bool enemyIsStaggered,
            float baseAdvantage = 0.5f,
            float staggerBonus = 0.3f,
            float extraBonus = 0f)
        {
            float adv = baseAdvantage + (enemyIsStaggered ? staggerBonus : 0f) + extraBonus;
            return Mathf.Clamp01(adv);
        }

        /// <summary>
        /// Returns the Sắp Ngã input window from difficulty (Easy 0.8s, Normal 0.5s, Hard 0.35s)
        /// plus any optional bonus (e.g. Ngáng chân +0.1s or Nhịp dồn +0.15s).
        /// </summary>
        public static float GetSapNgaWindowSeconds(in DifficultySettings difficulty, float extraBonusSeconds = 0f)
        {
            return Mathf.Max(0.1f, difficulty.sapNgaWindowSeconds + Mathf.Max(0f, extraBonusSeconds));
        }

        /// <summary>
        /// Returns the early drum warning lead time when an enemy attempts to grab Truong
        /// (Easy 0.6s, Normal 0.4s, Hard 0.25s).
        /// </summary>
        public static float GetEnemyGrabWarningSeconds(in DifficultySettings difficulty)
        {
            return Mathf.Max(0.1f, difficulty.grappleWarnSeconds);
        }

        /// <summary>
        /// Offensive grapple requires matching the screen arrow; defensive grapple (enemy grabbed Truong)
        /// requires pressing the OPPOSITE direction to escape (GDD v2 §6.4).
        /// </summary>
        public static GrappleDirection GetRequiredInputDirection(GrappleDirection promptDirection, bool isPlayerInitiator)
        {
            if (isPlayerInitiator) return promptDirection;

            switch (promptDirection)
            {
                case GrappleDirection.Left: return GrappleDirection.Right;
                case GrappleDirection.Right: return GrappleDirection.Left;
                case GrappleDirection.Down: return GrappleDirection.Up;
                case GrappleDirection.Up: return GrappleDirection.Down;
                default: return GrappleDirection.None;
            }
        }

        public static bool IsDirectionMatch(GrappleDirection promptDirection, GrappleDirection inputDirection, bool isPlayerInitiator)
        {
            if (promptDirection == GrappleDirection.None || inputDirection == GrappleDirection.None) return false;
            return inputDirection == GetRequiredInputDirection(promptDirection, isPlayerInitiator);
        }

        /// <summary>
        /// GDD v2 §6.3 failure resolution on offensive Sắp Ngã:
        /// Wrong/timeout reduces advantage. If advantage is already low (below threshold), Truong is thrown
        /// and takes damage; if rounds remain, QuaNguy triggers and allows one more struggle round.
        /// </summary>
        public static void EvaluateOffensiveFailure(
            float currentAdvantage,
            float penalty,
            float lowThreshold,
            int roundsCompleted,
            int maxRounds,
            out float newAdvantage,
            out bool truongTakesThrowDamage,
            out bool continueAnotherRound)
        {
            bool wasAlreadyLow = currentAdvantage < lowThreshold;
            newAdvantage = Mathf.Clamp01(currentAdvantage - Mathf.Max(0f, penalty));
            truongTakesThrowDamage = wasAlreadyLow || newAdvantage < lowThreshold;
            continueAnotherRound = roundsCompleted < Mathf.Max(1, maxRounds);
        }

        /// <summary>Screen direction of a Sắp Ngã prompt for a roll of 0..PromptCount-1. Up needs ngáng chân.</summary>
        public static GrappleDirection PromptFromRoll(int roll)
        {
            switch (roll)
            {
                case 0: return GrappleDirection.Left;
                case 1: return GrappleDirection.Right;
                case 2: return GrappleDirection.Down;
                default: return GrappleDirection.Up;
            }
        }

        /// <summary>The extra direction is only for Truong's own throws.</summary>
        public static int PromptCount(bool isPlayerInitiator, bool extraThrowDirection) =>
            isPlayerInitiator && extraThrowDirection ? 4 : 3;

        public static string ToVietnameseLabel(this GrappleDirection dir)
        {
            switch (dir)
            {
                case GrappleDirection.Left: return "◀ TRÁI (A)";
                case GrappleDirection.Right: return "▶ PHẢI (D)";
                case GrappleDirection.Down: return "▼ XUỐNG (S)";
                case GrappleDirection.Up: return "▲ LÊN (W)";
                default: return string.Empty;
            }
        }
    }
}
