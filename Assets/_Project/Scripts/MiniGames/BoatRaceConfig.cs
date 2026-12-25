using UnityEngine;

namespace HacHo
{
    [CreateAssetMenu(fileName = "BoatRaceConfig", menuName = "HacHo/MiniGames/Boat Race Config")]
    public class BoatRaceConfig : ScriptableObject
    {
        public BoatRaceSettings settings = new BoatRaceSettings();

        [Range(0f, 1f)] public float drumVolume = 0.6f;
    }
}
