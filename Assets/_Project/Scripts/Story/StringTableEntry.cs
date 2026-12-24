using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>One row of a <see cref="StringTable"/>. A later language is one more field (column).</summary>
    [Serializable]
    public class StringTableEntry
    {
        public string key;
        [TextArea(1, 3)] public string vi;

        public StringTableEntry() { }

        public StringTableEntry(string key, string vi)
        {
            this.key = key;
            this.vi = vi;
        }
    }
}
