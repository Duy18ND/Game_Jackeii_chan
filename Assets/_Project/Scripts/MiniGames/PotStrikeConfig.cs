using UnityEngine;

namespace HacHo
{
    [CreateAssetMenu(fileName = "PotStrikeConfig", menuName = "HacHo/MiniGames/Pot Strike Config")]
    public class PotStrikeConfig : ScriptableObject
    {
        public PotStrikeSettings settings = new PotStrikeSettings();

        [Range(0f, 1f)] public float beatVolume = 0.8f;
    }
}
