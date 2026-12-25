namespace HacHo
{
    /// <summary>A fight that "Chơi tiếp" counts as won when the saved checkpoint lies past it.</summary>
    public interface ICheckpointSkip
    {
        void SkipIfBehind(float checkpointX);
    }
}
