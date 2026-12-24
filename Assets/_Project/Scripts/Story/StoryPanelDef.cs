using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>One Dong Ho story panel inside a <see cref="StorySequenceDef"/>.</summary>
    [Serializable]
    public class StoryPanelDef
    {
        public string id;

        [Tooltip("Leave empty to show a placeholder colour block.")]
        public Sprite image;

        [Tooltip("Key into the StringTable. At most 2 lines of text per panel.")]
        public string captionKey;

        // TODO(thiết kế): the design gives no minimum reading time; 0.8 s only stops accidental taps.
        [Min(0f)] public float minHoldSeconds = 0.8f;
    }
}
