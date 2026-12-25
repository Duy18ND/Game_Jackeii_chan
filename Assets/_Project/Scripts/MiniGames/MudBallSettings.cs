using System;

namespace HacHo
{
    /// <summary>Numbers of the mud ball game (SPEC_M2 section 4). Edited through MudBallConfig.</summary>
    [Serializable]
    public class MudBallSettings
    {
        public float matchSeconds = 120f;
        public float fieldHalfWidth = 12f;
        /// <summary>Truong scores at +holeDistance, the villagers at -holeDistance.</summary>
        public float holeDistance = 10f;
        public float holeRadius = 0.6f;

        public float walkSpeed = 4f;
        public float mudMultiplier = 0.6f;
        public float carryMultiplier = 0.8f;
        public float villagerSpeed = 2.2f;
        public float jumpHeight = 1.5f;
        public float jumpApexSeconds = 0.35f;

        public float ballRespawnSeconds = 1.5f;
        public float pushDistance = 1.5f;
        public float pushStaggerSeconds = 0.6f;
        public float pushCooldownSeconds = 1.5f;

        public float bodyHalfWidth = 0.5f;
        /// <summary>Edge-to-edge reach for pushing and tussling.</summary>
        public float grabRange = 0.8f;
        public float pickupRange = 1.0f;
        public float villagerPickupDelaySeconds = 0.25f;

        public float tussleGripSeconds = 0.8f;
        public float tussleLoseStaggerSeconds = 0.6f;
        public float villagerAttemptCooldownSeconds = 2f;

        public float playerStartX = 3f;
        public float villagerOneStartX = -4f;
        public float villagerTwoStartX = -5f;

        public int rewardPotions = 1;
        public int rewardCoins = 30;
    }
}
