using UnityEngine;

namespace HacHo
{
    [CreateAssetMenu(fileName = "TideConfig", menuName = "HacHo/Stage/Tide Config")]
    public class TideConfig : ScriptableObject
    {
        public TideSettings settings = new TideSettings();
    }
}
