using System;
using System.Collections.Generic;

namespace HacHo
{
    /// <summary>Stage 2 side quest (GDD v2 §14.2): bring Bà Lang 5 herbs for +10 max HP, once per save.</summary>
    public sealed class HerbQuest
    {
        public const string QuestId = "man2_thuoc_nam";
        private const string ItemPrefix = QuestId + ":";

        private readonly HashSet<string> _found = new HashSet<string>();

        public HerbQuest(int required = 5, int maxHealthBonus = 10)
        {
            Required = Math.Max(1, required);
            MaxHealthBonus = Math.Max(0, maxHealthBonus);
        }

        public int Required { get; }
        public int MaxHealthBonus { get; }
        public int Found => Math.Min(_found.Count, Required);
        public bool IsCompleted { get; private set; }

        public bool HasHerb(string herbId) => _found.Contains(herbId);

        public bool Collect(string herbId) => !IsCompleted && !string.IsNullOrEmpty(herbId) && _found.Add(herbId);

        /// <summary>Talking to Bà Lang. True only on the talk that completes the quest.</summary>
        public bool TryComplete()
        {
            if (IsCompleted || _found.Count < Required) return false;
            IsCompleted = true;
            return true;
        }

        /// <summary>The bonus is added to the save only when the quest id is first written into it.</summary>
        public void CaptureInto(SaveData data)
        {
            if (data == null) return;
            var items = new List<string>(data.collectedItemIds ?? Array.Empty<string>());
            foreach (string id in _found)
            {
                if (!items.Contains(ItemPrefix + id)) items.Add(ItemPrefix + id);
            }
            data.collectedItemIds = items.ToArray();

            string[] quests = data.completedQuestIds ?? Array.Empty<string>();
            if (!IsCompleted || Array.IndexOf(quests, QuestId) >= 0) return;
            data.completedQuestIds = new List<string>(quests) { QuestId }.ToArray();
            data.maxHealth += MaxHealthBonus;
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
