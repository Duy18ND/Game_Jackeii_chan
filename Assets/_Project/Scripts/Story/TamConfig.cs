using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// ScriptableObject holding all hidden Tâm score numbers from Design/data/diem_tam.json.
    /// </summary>
    [CreateAssetMenu(fileName = "TamConfig", menuName = "HacHo/Story/Tam Config")]
    public class TamConfig : ScriptableObject
    {
        [Header("Bounds & Thresholds (diem_tam.json)")]
        public int startScore = 50;
        public int minScore = 0;
        public int maxScore = 100;
        public int lowBelow = 40;
        public int highFrom = 70;

        [Header("Rewards & Penalties")]
        public int spareEnemy = 2;
        public int spareBoss = 5;
        public int rescueVillager = 4;
        public int leaveSurrendered = 1;
        public int hitSurrendered = -5;
        public int hitVillager = -3;
        public int spareApprenticeShadow = 1;
    }
}
