using UnityEngine;

namespace HacHo
{
    /// <summary>M6-01: numbers of the flashback level.</summary>
    [CreateAssetMenu(fileName = "FlashbackConfig", menuName = "HacHo/Flashback/Flashback Config")]
    public class FlashbackConfig : ScriptableObject
    {
        public StrawTrialSettings strawTrial = new StrawTrialSettings();
        public MockFightSettings mockFight = new MockFightSettings();

        [Tooltip("The children's sticks: 0 damage, a tap that only counts as a touch.")]
        public AttackDef stickTap;

        [Tooltip("Hold L this long to copy trang_3 (adds up over several holds).")]
        [Min(0.1f)] public float copySeconds = 4f;
        [Tooltip("Quiet moment between the last activity and the grandfather's scene.")]
        [Min(0f)] public float caughtDelaySeconds = 1.5f;
        [Tooltip("How long a result line stays on screen.")]
        [Min(0f)] public float resultSeconds = 3f;
    }
}
