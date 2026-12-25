using UnityEngine;

namespace HacHo
{
    /// <summary>Asset holding Chú Kép's tunable numbers.</summary>
    [CreateAssetMenu(fileName = "CompanionConfig", menuName = "HacHo/Config/Companion Config")]
    public class CompanionConfig : ScriptableObject
    {
        public CompanionSettings settings = new CompanionSettings();
    }
}
