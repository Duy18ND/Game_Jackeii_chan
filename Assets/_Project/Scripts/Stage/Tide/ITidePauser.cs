namespace HacHo
{
    /// <summary>A locked section that holds the tide still while it is active.</summary>
    public interface ITidePauser
    {
        bool PausesTide { get; }
    }
}
