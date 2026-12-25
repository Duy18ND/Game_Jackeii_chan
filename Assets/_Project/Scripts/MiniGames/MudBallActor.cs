namespace HacHo
{
    /// <summary>Position and state of one player in the mud ball field (field-local units).</summary>
    public sealed class MudBallActor
    {
        public float X;
        public float Height;
        public float VelocityY;
        public float StaggerSeconds;
        public float PickupSeconds;
        public int Facing = 1;

        public bool IsStaggered => StaggerSeconds > 0f;
        public bool IsGrounded => Height <= 0f;
    }
}
