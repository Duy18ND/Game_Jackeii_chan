using System;

namespace HacHo
{
    /// <summary>Data of one learnable wrestling move; unused effects stay at zero.</summary>
    [Serializable]
    public class GrappleMoveEntry
    {
        public string id;
        public string displayName;
        public string description;
        public bool addsThrowDirection;
        public float sapNgaBonusSeconds;
        public float struggleAdvantageBonus;
        public float escapeBonusSeconds;
        public float guardStaminaBonus;
    }
}
