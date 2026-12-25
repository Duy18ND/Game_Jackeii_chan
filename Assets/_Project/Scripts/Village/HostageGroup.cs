using System;

namespace HacHo
{
    /// <summary>One villager and the Lính Bóng around them.</summary>
    [Serializable]
    public struct HostageGroup
    {
        public VillagerHostage villager;
        public EnemyBrain[] guards;
    }
}
