using System;

namespace HacHo
{
    /// <summary>Balance numbers of the village content (M3-02, M3-04). Distances in units, times in seconds.</summary>
    [Serializable]
    public class VillageSettings
    {
        // Ring entry and leaving
        public float entryHalfWidth = 1.5f;
        public float abortDistance = 9f;

        // Keo vật thờ (tutorial)
        public float tutorialMoveDistance = 2f;
        public float tutorialCrouchSeconds = 0.5f;
        public float tutorialSkipHoldSeconds = 1.5f;

        // Friendly matches. 2 throws to win = best of 3.
        public int throwsToWin = 2;
        public float villagerGrabDelaySeconds = 4f;
        public float villagerGrabReach = 2.5f;
        public float villagerApproachSpeed = 1.2f;
        public float villagerRingHalfWidth = 5f;
        public float villagerWarnBonusSeconds = 0.3f;
        public float restSeconds = 1.5f;

        // Rewards
        public int sideRingCoins = 30;
        public int rescueMaxHealthBonus = 10;
        public int maxHealthCap = 150;
        public float freedVillagerLeaveSeconds = 3f;
    }
}
