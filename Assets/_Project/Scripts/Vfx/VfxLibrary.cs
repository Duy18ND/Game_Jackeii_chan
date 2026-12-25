using UnityEngine;

namespace HacHo
{
    /// <summary>M4-05: all effect definitions plus the shared tuning numbers.</summary>
    [CreateAssetMenu(fileName = "VfxLibrary", menuName = "HacHo/Vfx/Library")]
    public class VfxLibrary : ScriptableObject
    {
        public VfxDef[] effects;
        public MoveBannerEntry[] moveBanners;

        [Header("Limits & accessibility")]
        [Range(1, 48)] public int maxLiveEffects = 24;
        [Tooltip("Default of the reduced-flashing switch (VfxSettings.ReducedFlashing overrides it).")]
        public bool reducedFlashingDefault;
        [Range(0f, 1f)] public float reducedAlphaScale = 0.7f;

        [Header("Triggers")]
        [Min(0f)] public float minAirSecondsForDust = 0.15f;
        [Tooltip("Ground speed, as a multiple of walk speed, that counts as a dash or lunge.")]
        [Min(1f)] public float dashSpeedRatio = 1.25f;
        [Tooltip("Ink roll size at the start and end of the charge.")]
        public Vector2 chargeScale = new Vector2(0.85f, 1.15f);
        [Tooltip("Banner position relative to the camera centre (view is 24 x 13.5 units).")]
        public Vector2 bannerCameraOffset = new Vector2(0f, 3.6f);

        [Header("Drum rings")]
        public float drumRingHeight = 1.6f;
        // Literals of the Đông Hồ palette (no ColorUtility call while the asset is being constructed).
        public Color vaoTheColor = new Color32(0xD9, 0xA4, 0x41, 0xFF);
        public Color quaNguyColor = new Color32(0x8C, 0xB3, 0xE6, 0xFF);
        public Color sapNgaColor = new Color32(0xB5, 0x45, 0x2A, 0xFF);
        public Color phanThangBaiColor = new Color32(0xEF, 0xE6, 0xD2, 0xFF);

        public VfxDef Find(VfxKind kind)
        {
            if (effects == null) return null;
            for (int i = 0; i < effects.Length; i++)
            {
                if (effects[i] != null && effects[i].kind == kind) return effects[i];
            }
            return null;
        }

        public Sprite FindBanner(string moveId)
        {
            if (moveBanners == null) return null;
            for (int i = 0; i < moveBanners.Length; i++)
            {
                if (moveBanners[i] != null && moveBanners[i].moveId == moveId) return moveBanners[i].sprite;
            }
            return null;
        }

        public Color DrumColor(DrumCueType cue)
        {
            switch (cue)
            {
                case DrumCueType.VaoThe: return vaoTheColor;
                case DrumCueType.QuaNguy: return quaNguyColor;
                case DrumCueType.SapNga: return sapNgaColor;
                default: return phanThangBaiColor;
            }
        }
    }
}
