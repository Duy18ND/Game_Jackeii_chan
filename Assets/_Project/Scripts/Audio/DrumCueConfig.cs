using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// ScriptableObject configuration for the 4 wrestling drum cues (M1-02).
    /// Clips are optional in M1 (procedural placeholder drums synthesize automatically when null)
    /// and can be swapped with CC0 drum recordings in M4 without code changes.
    /// </summary>
    [CreateAssetMenu(fileName = "DrumCueConfig", menuName = "HacHo/Audio/Drum Cue Config")]
    public class DrumCueConfig : ScriptableObject
    {
        [Header("Optional Audio Clips (leave null for M1 procedural drum cues)")]
        public AudioClip vaoTheClip;
        public AudioClip quaNguyClip;
        public AudioClip sapNgaClip;
        public AudioClip phanThangBaiClip;
        public AudioClip parryClackClip;

        [Header("Playback & Accessibility (GDD v2 §6)")]
        [Range(0f, 1f)] public float masterVolume = 0.85f;
        public bool showOverheadIcons = true;

        [Header("Overhead Icon Display Durations (seconds)")]
        [Min(0.1f)] public float vaoTheIconSeconds = 0.85f;
        [Min(0.1f)] public float quaNguyIconSeconds = 0.90f;
        [Min(0.1f)] public float sapNgaIconSeconds = 0.90f;
        [Min(0.1f)] public float phanThangBaiIconSeconds = 1.10f;

        public float GetIconDuration(DrumCueType cue)
        {
            switch (cue)
            {
                case DrumCueType.VaoThe: return vaoTheIconSeconds;
                case DrumCueType.QuaNguy: return quaNguyIconSeconds;
                case DrumCueType.SapNga: return sapNgaIconSeconds;
                case DrumCueType.PhanThangBai: return phanThangBaiIconSeconds;
                default: return 0.5f;
            }
        }

        public AudioClip GetClip(DrumCueType cue)
        {
            switch (cue)
            {
                case DrumCueType.VaoThe: return vaoTheClip;
                case DrumCueType.QuaNguy: return quaNguyClip;
                case DrumCueType.SapNga: return sapNgaClip;
                case DrumCueType.PhanThangBai: return phanThangBaiClip;
                default: return null;
            }
        }
    }
}
