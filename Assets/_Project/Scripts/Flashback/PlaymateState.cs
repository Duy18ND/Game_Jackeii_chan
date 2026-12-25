namespace HacHo
{
    public enum PlaymateState
    {
        /// <summary>No game running: stands around.</summary>
        Idle = 0,
        Approach = 1,
        /// <summary>Stick up: the warning before a tap.</summary>
        Raise = 2,
        Swing = 3,
        Rest = 4,
        Touched = 5,
        /// <summary>Out of this round, sitting and laughing.</summary>
        SatDown = 6
    }
}
