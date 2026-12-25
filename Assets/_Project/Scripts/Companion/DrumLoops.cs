using UnityEngine;

namespace HacHo
{
    /// <summary>Temporary synthesised chèo drum loops, one per rhythm.</summary>
    internal static class DrumLoops
    {
        public static AudioClip Create(DrumRhythm rhythm)
        {
            switch (rhythm)
            {
                case DrumRhythm.Hoi:
                    return DrumCueService.SynthesizePattern("Loop_NhipHoi", 1.6f,
                        new[] { 0f, 0.4f, 0.6f, 0.8f, 1.2f, 1.4f }, baseFreq: 120f, rimMix: 0.3f, decay: 16f);
                case DrumRhythm.Don:
                    return DrumCueService.SynthesizePattern("Loop_NhipDon", 1.2f,
                        new[] { 0f, 0.15f, 0.3f, 0.6f, 0.75f, 0.9f }, baseFreq: 105f, rimMix: 0.2f, decay: 14f);
                case DrumRhythm.Lang:
                    return DrumCueService.SynthesizePattern("Loop_NhipLang", 2.4f,
                        new[] { 0f, 1.2f, 1.8f }, baseFreq: 75f, rimMix: 0.05f, decay: 9f);
                default:
                    return null;
            }
        }
    }
}
