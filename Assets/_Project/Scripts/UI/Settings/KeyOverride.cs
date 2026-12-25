using System;

namespace HacHo
{
    /// <summary>One changed key: the id of a <see cref="RebindableSlot"/> and the new control path.</summary>
    [Serializable]
    public class KeyOverride
    {
        public string slot;
        public string path;

        public KeyOverride() { }

        public KeyOverride(string slot, string path)
        {
            this.slot = slot;
            this.path = path;
        }
    }
}
