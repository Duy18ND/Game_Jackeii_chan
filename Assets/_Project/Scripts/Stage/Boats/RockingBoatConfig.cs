using UnityEngine;

namespace HacHo
{
    /// <summary>M5-01: shared tuning of every rocking boat.</summary>
    [CreateAssetMenu(fileName = "RockingBoatConfig", menuName = "HacHo/Stage/Rocking Boat Config")]
    public class RockingBoatConfig : ScriptableObject
    {
        public RockingBoatSettings settings = new RockingBoatSettings();
    }
}
