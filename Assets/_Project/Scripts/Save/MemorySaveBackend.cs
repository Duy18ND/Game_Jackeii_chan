using System.Collections.Generic;

namespace HacHo
{
    /// <summary>In-memory storage for tests. Nothing survives the process.</summary>
    public class MemorySaveBackend : ISaveBackend
    {
        private readonly Dictionary<string, string> _entries = new Dictionary<string, string>();

        /// <summary>Makes Write and Delete fail, to exercise error paths.</summary>
        public bool FailWrites { get; set; }

        public bool Exists(string key) => _entries.ContainsKey(key);

        public bool Read(string key, out string content) => _entries.TryGetValue(key, out content);

        public bool Write(string key, string content)
        {
            if (FailWrites) return false;
            _entries[key] = content;
            return true;
        }

        public bool Delete(string key)
        {
            if (FailWrites) return false;
            _entries.Remove(key);
            return true;
        }
    }
}
