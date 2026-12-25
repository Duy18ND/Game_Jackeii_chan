namespace HacHo
{
    /// <summary>Time scale rules of the pause menu next to hit-stop and debug slow motion.</summary>
    public static class PauseFreeze
    {
        /// <summary>A hit-stop still running keeps time at 0; HitStopService restores it when it ends.</summary>
        public static float ResumeTimeScale(bool hitStopRunning, bool slowMotion)
        {
            if (hitStopRunning) return 0f;
            return slowMotion ? 0.25f : 1f;
        }
    }
}
