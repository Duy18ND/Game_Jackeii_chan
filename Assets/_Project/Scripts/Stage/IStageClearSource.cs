using System;

namespace HacHo
{
    /// <summary>A fight that can end a stage.</summary>
    public interface IStageClearSource
    {
        event Action OnCleared;
    }
}
