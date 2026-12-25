using UnityEngine;

namespace HacHo
{
    [CreateAssetMenu(fileName = "MudBallConfig", menuName = "HacHo/MiniGames/Mud Ball Config")]
    public class MudBallConfig : ScriptableObject
    {
        public MudBallSettings settings = new MudBallSettings();
    }
}
