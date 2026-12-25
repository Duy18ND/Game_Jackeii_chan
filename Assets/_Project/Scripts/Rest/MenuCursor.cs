namespace HacHo
{
    /// <summary>Selection of a vertical menu; wraps around.</summary>
    public sealed class MenuCursor
    {
        public int Index { get; private set; }

        public void Move(int step, int count)
        {
            if (count <= 0) Index = 0;
            else Index = ((Index + step) % count + count) % count;
        }

        public void Clamp(int count) => Index = count <= 0 || Index < 0 ? 0 : (Index >= count ? count - 1 : Index);

        public void Reset() => Index = 0;
    }
}
