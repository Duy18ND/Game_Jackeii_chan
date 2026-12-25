using System;

namespace HacHo
{
    /// <summary>Reward for saving the salt workers (GDD v2 §9 and §14.2).</summary>
    [Serializable]
    public class SaltWorkerSettings
    {
        public int maxHealthBonus = 10;
        public int maxHealthCap = 150;
    }
}
