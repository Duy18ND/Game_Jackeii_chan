using UnityEngine;

namespace HacHo
{
    [CreateAssetMenu(fileName = "VillageConfig", menuName = "HacHo/Config/Village Config")]
    public class VillageConfig : ScriptableObject
    {
        public VillageSettings settings = new VillageSettings();
    }
}
