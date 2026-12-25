namespace HacHo
{
    /// <summary>One frame of player input. The *Pressed flags are first-frame presses.</summary>
    public struct MudBallInput
    {
        public float moveX;
        public bool jumpPressed;
        public bool grabPressed;
        public bool pushPressed;
        public bool mashPressed;
        /// <summary>Direction currently held, for the tussle arrow.</summary>
        public GrappleDirection direction;
    }
}
