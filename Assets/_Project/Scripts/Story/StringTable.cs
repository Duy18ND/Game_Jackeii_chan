using System;
using System.Collections.Generic;
using UnityEngine;

namespace HacHo
{
    /// <summary>Player-facing text by key. Vietnamese only for now.</summary>
    [CreateAssetMenu(menuName = "HacHo/Story/String Table", fileName = "StringTable")]
    public class StringTable : ScriptableObject
    {
        [SerializeField] private List<StringTableEntry> entries = new List<StringTableEntry>();

        private Dictionary<string, string> _lookup;

        public IReadOnlyList<StringTableEntry> Entries => entries;

        public void SetEntries(IEnumerable<StringTableEntry> newEntries)
        {
            entries = new List<StringTableEntry>(newEntries);
            _lookup = null;
        }

        public bool TryGet(string key, out string text)
        {
            if (_lookup == null) BuildLookup();
            text = null;
            return !string.IsNullOrEmpty(key) && _lookup.TryGetValue(key, out text);
        }

        private void BuildLookup()
        {
            _lookup = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (StringTableEntry entry in entries)
            {
                if (entry != null && !string.IsNullOrEmpty(entry.key)) _lookup[entry.key] = entry.vi;
            }
        }

        private void OnValidate()
        {
            _lookup = null;
        }
    }
}
