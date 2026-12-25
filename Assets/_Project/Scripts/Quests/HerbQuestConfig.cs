using UnityEngine;

namespace HacHo
{
    [CreateAssetMenu(fileName = "HerbQuestConfig", menuName = "HacHo/Quests/Herb Quest Config")]
    public class HerbQuestConfig : ScriptableObject
    {
        public HerbQuestSettings settings = new HerbQuestSettings();
    }
}
