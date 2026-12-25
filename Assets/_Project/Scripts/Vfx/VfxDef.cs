using UnityEngine;

namespace HacHo
{
    /// <summary>M4-05: playback data of one effect (frames from Art/VFX, timing, placement).</summary>
    [CreateAssetMenu(fileName = "VfxDef", menuName = "HacHo/Vfx/Effect Definition")]
    public class VfxDef : ScriptableObject
    {
        public VfxKind kind;
        [Tooltip("Strip cells in order. MoveName takes its sprite from the library banners instead.")]
        public Sprite[] frames;

        [Header("Timing")]
        [Min(0.01f)] public float frameSeconds = 0.05f;
        [Tooltip("Total life in seconds; 0 = one pass through the frames.")]
        [Min(0f)] public float durationSeconds;
        public bool loop;
        [Tooltip("Fraction of the life after which the effect fades out (1 = no fade).")]
        [Range(0f, 1f)] public float fadeStart = 0.7f;
        [Tooltip("Keeps animating during hit-stop and pause.")]
        public bool unscaledTime;

        [Header("Look")]
        public float startScale = 1f;
        public float endScale = 1f;
        [Range(0f, 1f)] public float alpha = 1f;
        public int sortingOrder = 30;
        [Tooltip("When all slots are busy a new effect replaces the oldest one of lowest priority.")]
        public int priority = 1;

        [Header("Placement (x is mirrored with facing)")]
        public Vector2 offset;
        public Vector2 velocity;

        public float Duration =>
            VfxTimeline.Duration(durationSeconds, frameSeconds, frames != null ? frames.Length : 0);
    }
}
