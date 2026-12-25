using System;

namespace HacHo
{
    /// <summary>Numbers of the stage 3 tide (Design/data/man_choi.json "thuy_trieu"; the rest is Đề xuất).</summary>
    [Serializable]
    public class TideSettings
    {
        /// <summary>doi_moi_giay: time between two changes.</summary>
        public float switchSeconds = 40f;
        /// <summary>bao_truoc_giay: the sound of waves comes this long before each change.</summary>
        public float warnSeconds = 5f;
        /// <summary>Time the water takes to rise or fall. Shorter than 3 s makes a raft outrun its rider.</summary>
        public float moveSeconds = 4f;
        /// <summary>Truong can still wade, slowed, while the water is no deeper than this.</summary>
        public float wadeDepth = 0.6f;
        /// <summary>The warning is heard and shown this far outside a tide zone.</summary>
        public float warnRange = 10f;
        public float warnVolume = 0.5f;
    }
}
