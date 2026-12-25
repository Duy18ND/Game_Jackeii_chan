using System;
using System.Collections.Generic;

namespace HacHo
{
    /// <summary>Stage 1 side quest (GDD v2 §14.2): find Chú Kép's 3 stolen drumsticks, then talk to him.</summary>
    public sealed class DrumstickQuest
    {
        public const string QuestId = "man1_dui_trong";
        private const string ItemPrefix = QuestId + ":";

        private readonly HashSet<string> _found = new HashSet<string>();

        public DrumstickQuest(int required = 3) => Required = Math.Max(1, required);

        public int Required { get; }
        public int Found => Math.Min(_found.Count, Required);
        public bool IsCompleted { get; private set; }

        public bool HasStick(string stickId) => _found.Contains(stickId);

        public bool Collect(string stickId) => !string.IsNullOrEmpty(stickId) && _found.Add(stickId);

        /// <summary>Talking to Chú Kép. True only on the talk that completes the quest.</summary>
        public bool TryComplete()
        {
            if (IsCompleted || _found.Count < Required) return false;
            IsCompleted = true;
            return true;
        }

        public void CaptureInto(SaveData data)
        {
            if (data == null) return;
            var items = new List<string>(data.collectedItemIds ?? Array.Empty<string>());
            foreach (string id in _found)
            {
                if (!items.Contains(ItemPrefix + id)) items.Add(ItemPrefix + id);
            }
            data.collectedItemIds = items.ToArray();

            if (IsCompleted && Array.IndexOf(data.completedQuestIds ??= Array.Empty<string>(), QuestId) < 0)
            {
                data.completedQuestIds = new List<string>(data.completedQuestIds) { QuestId }.ToArray();
            }
        }

        /// <summary>Forgets everything and takes the state of a save.</summary>
        public void Reset(SaveData data = null)
        {
            _found.Clear();
            IsCompleted = false;
            if (data == null) return;

            if (data.collectedItemIds != null)
            {
                foreach (string item in data.collectedItemIds)
                {
                    if (item != null && item.StartsWith(ItemPrefix, StringComparison.Ordinal))
                    {
                        _found.Add(item.Substring(ItemPrefix.Length));
                    }
                }
            }

            IsCompleted = data.completedQuestIds != null && Array.IndexOf(data.completedQuestIds, QuestId) >= 0;
        }
    }
}
