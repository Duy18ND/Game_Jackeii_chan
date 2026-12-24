using System;
using UnityEngine;

namespace HacHo
{
    [Serializable]
    public struct DifficultySettings
    {
        public int parryFrames;
        public float guardDrainMultiplier;
        public float grappleWarnSeconds;
        public float sapNgaWindowSeconds;
        public float enemyDamageMultiplier;
        public int maxSimultaneousAttackers;
        public float shopPriceMultiplier;
    }

    /// <summary>
    /// Difficulty parameters matching GDD v2 §10 (Dễ / Thường / Khó).
    /// </summary>
    [CreateAssetMenu(fileName = "DifficultyConfig", menuName = "HacHo/Config/Difficulty Config")]
    public class DifficultyConfig : ScriptableObject
    {
        public DifficultySettings easy = new DifficultySettings
        {
            parryFrames = 10,
            guardDrainMultiplier = 0.7f,
            grappleWarnSeconds = 0.6f,
            sapNgaWindowSeconds = 0.8f,
            enemyDamageMultiplier = 0.6f,
            maxSimultaneousAttackers = 3,
            shopPriceMultiplier = 0.7f
        };

        public DifficultySettings normal = new DifficultySettings
        {
            parryFrames = 6,
            guardDrainMultiplier = 1.0f,
            grappleWarnSeconds = 0.4f,
            sapNgaWindowSeconds = 0.5f,
            enemyDamageMultiplier = 1.0f,
            maxSimultaneousAttackers = 4,
            shopPriceMultiplier = 1.0f
        };

        public DifficultySettings hard = new DifficultySettings
        {
            parryFrames = 4,
            guardDrainMultiplier = 1.3f,
            grappleWarnSeconds = 0.25f,
            sapNgaWindowSeconds = 0.35f,
            enemyDamageMultiplier = 1.3f,
            maxSimultaneousAttackers = 5,
            shopPriceMultiplier = 1.3f
        };

        public DifficultySettings Get(DifficultyLevel level)
        {
            switch (level)
            {
                case DifficultyLevel.Easy: return easy;
                case DifficultyLevel.Hard: return hard;
                default: return normal;
            }
        }
    }
}
