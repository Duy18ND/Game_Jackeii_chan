using System;

namespace HacHo
{
    /// <summary>Numbers of the stick game with the village children (all Đề xuất).</summary>
    [Serializable]
    public class MockFightSettings
    {
        /// <summary>A child sits down laughing after this many touches.</summary>
        public int touchesPerChild = 2;
        /// <summary>The children win the round after touching Lam this many times.</summary>
        public int lamTouchLimit = 5;

        public float strikeRange = 1.5f;
        public float raiseSeconds = 0.55f;
        public float swingSeconds = 0.1f;
        public float restSeconds = 1f;
        /// <summary>Pause of a child that was just touched or whose stick was parried.</summary>
        public float touchedSeconds = 0.7f;
        /// <summary>The children start one after another.</summary>
        public float startStaggerSeconds = 0.5f;
    }
}
