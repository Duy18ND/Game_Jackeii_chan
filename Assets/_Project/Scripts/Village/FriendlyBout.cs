using System;

namespace HacHo
{
    /// <summary>Score of one friendly match: the first side to reach the target number of throws wins.</summary>
    public sealed class FriendlyBout
    {
        public FriendlyBout(int throwsToWin)
        {
            ThrowsToWin = Math.Max(1, throwsToWin);
        }

        public int ThrowsToWin { get; }
        public int PlayerThrows { get; private set; }
        public int OpponentThrows { get; private set; }
        public bool IsOver => PlayerThrows >= ThrowsToWin || OpponentThrows >= ThrowsToWin;
        public bool PlayerWon => PlayerThrows >= ThrowsToWin;

        public void RecordPlayerThrow()
        {
            if (!IsOver) PlayerThrows++;
        }

        public void RecordOpponentThrow()
        {
            if (!IsOver) OpponentThrows++;
        }
    }
}
