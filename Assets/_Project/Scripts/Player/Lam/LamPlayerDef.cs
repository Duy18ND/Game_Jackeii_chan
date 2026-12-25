using UnityEngine;

namespace HacHo
{
    /// <summary>M6-01: what makes the playable fighter Lam (GDD v2 §3, §8, §9). Controls are Truong's.</summary>
    [CreateAssetMenu(fileName = "LamPlayerDef", menuName = "HacHo/Config/Lam Player")]
    public class LamPlayerDef : ScriptableObject
    {
        [Min(1)] public int maxHealth = 70;
        [Tooltip("4.8 units/s, two jumps.")]
        public MovementConfig movement;
        [Tooltip("song_kiem: 3 / 8, never breaks.")]
        public WeaponDef twinSwords;
    }
}
