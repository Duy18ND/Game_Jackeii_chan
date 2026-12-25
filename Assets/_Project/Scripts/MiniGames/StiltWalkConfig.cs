using UnityEngine;

namespace HacHo
{
    [CreateAssetMenu(fileName = "StiltWalkConfig", menuName = "HacHo/MiniGames/Stilt Walk Config")]
    public class StiltWalkConfig : ScriptableObject
    {
        public StiltWalkSettings settings = new StiltWalkSettings();
    }
}
