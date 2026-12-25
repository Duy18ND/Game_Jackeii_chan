using System;

namespace HacHo
{
    /// <summary>Numbers of Bà Lang's herb quest (GDD v2 §14.2).</summary>
    [Serializable]
    public class HerbQuestSettings
    {
        public int requiredHerbs = 5;
        public int maxHealthBonus = 10;
        public float talkRadius = 1.6f;
        public float dialogueSeconds = 5f;
    }
}
