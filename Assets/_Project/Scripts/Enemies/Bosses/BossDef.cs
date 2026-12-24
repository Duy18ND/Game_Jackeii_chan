using UnityEngine;

namespace HacHo
{
    /// <summary>M2-03: shared boss data. Phases are listed in fight order; the first starts at ratio 1.</summary>
    [CreateAssetMenu(fileName = "BossDef", menuName = "HacHo/Enemies/Boss Definition")]
    public class BossDef : ScriptableObject
    {
        public string bossId = "ga_dau_linh";
        public string displayName = "Gã Đầu Lĩnh";
        [Min(1)] public int maxHealth = 100;
        public BossPhase[] phases = { new BossPhase { phaseName = "Pha 1", startHpRatio = 1f } };
    }
}
