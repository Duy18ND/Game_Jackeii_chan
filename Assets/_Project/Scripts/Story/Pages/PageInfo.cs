namespace HacHo
{
    /// <summary>What one trang quyền phổ unlocks and how the move is pressed.</summary>
    public readonly struct PageInfo
    {
        public PageInfo(string pageId, string moveId, string moveName, string howTo)
        {
            PageId = pageId;
            MoveId = moveId;
            MoveName = moveName;
            HowTo = howTo;
        }

        public string PageId { get; }
        public string MoveId { get; }
        public string MoveName { get; }
        public string HowTo { get; }
    }
}
