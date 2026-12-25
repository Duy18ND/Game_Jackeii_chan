namespace HacHo
{
    /// <summary>Which parts of the flashback were played; the order is free.</summary>
    public sealed class FlashbackProgress
    {
        private readonly bool[] _done = new bool[(int)FlashbackStep.Done];

        /// <summary>First step still open, or Done.</summary>
        public FlashbackStep Next
        {
            get
            {
                for (int i = 0; i < _done.Length; i++)
                {
                    if (!_done[i]) return (FlashbackStep)i;
                }
                return FlashbackStep.Done;
            }
        }

        public bool IsComplete => Next == FlashbackStep.Done;

        public void Complete(FlashbackStep step)
        {
            if (step != FlashbackStep.Done) _done[(int)step] = true;
        }
    }
}
