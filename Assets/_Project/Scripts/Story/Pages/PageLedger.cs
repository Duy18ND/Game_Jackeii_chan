using System;
using System.Collections.Generic;

namespace HacHo
{
    /// <summary>Pages Truong has really picked up (grey-box grants are not in here, so they are never saved).</summary>
    public sealed class PageLedger
    {
        private readonly HashSet<string> _pages = new HashSet<string>();
        private readonly HashSet<string> _moves = new HashSet<string>();

        public bool Has(string pageId) => _pages.Contains(pageId);

        /// <summary>False if the page is unknown or already held.</summary>
        public bool Collect(string pageId)
        {
            if (!PageCatalog.TryGet(pageId, out PageInfo info) || !_pages.Add(pageId)) return false;
            _moves.Add(info.MoveId);
            return true;
        }

        public void CaptureInto(SaveData data)
        {
            if (data == null) return;
            data.unlockedPageIds = Union(data.unlockedPageIds, _pages);
            data.unlockedMoveIds = Union(data.unlockedMoveIds, _moves);
        }

        /// <summary>Forgets everything and takes the state of a save.</summary>
        public void Reset(SaveData data = null)
        {
            _pages.Clear();
            _moves.Clear();
            if (data == null) return;
            if (data.unlockedPageIds != null) _pages.UnionWith(data.unlockedPageIds);
            if (data.unlockedMoveIds != null) _moves.UnionWith(data.unlockedMoveIds);
        }

        private static string[] Union(string[] saved, HashSet<string> held)
        {
            var result = new List<string>(saved ?? Array.Empty<string>());
            foreach (string id in held)
            {
                if (!result.Contains(id)) result.Add(id);
            }
            return result.ToArray();
        }
    }
}
