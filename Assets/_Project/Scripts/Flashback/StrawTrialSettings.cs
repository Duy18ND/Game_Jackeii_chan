using System;

namespace HacHo
{
    /// <summary>"Chém hình nộm (Lam)" (GDD v2 §14.3). Only the 90 seconds are in the GDD, the rest is Đề xuất.</summary>
    [Serializable]
    public class StrawTrialSettings
    {
        public float timeLimitSeconds = 90f;
        /// <summary>Three light cuts, or one light and one crossed cut.</summary>
        public int dummyHealth = 9;
        /// <summary>A dummy cut while no trial runs stands up again after this long.</summary>
        public float practiceStandUpSeconds = 3f;
        /// <summary>Top of the tall posts above the ground; read when the scene is built.</summary>
        public float tallPostHeight = 3.7f;
        /// <summary>Top of the low steps, reachable with one jump.</summary>
        public float lowPostHeight = 2f;

        /// <summary>True when one jump cannot reach the tall posts but two can.</summary>
        public bool TallPostNeedsDoubleJump(float jumpHeight)
        {
            return tallPostHeight > jumpHeight && tallPostHeight < jumpHeight * 2f;
        }
    }
}
