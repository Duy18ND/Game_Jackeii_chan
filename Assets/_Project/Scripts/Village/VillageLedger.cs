using System;
using System.Collections.Generic;

namespace HacHo
{
    /// <summary>
    /// Finished village quests and the max HP they earned, kept in step with one save slot (GDD v2 §9).
    /// Completions made before a session exists are held here until the next capture.
    /// </summary>
    public sealed class VillageLedger
    {
        private readonly HashSet<string> _completed = new HashSet<string>(StringComparer.Ordinal);

        public bool IsCompleted(string questId) => _completed.Contains(questId);

        /// <summary>True the first time only, so a reward is paid once per save.</summary>
        public bool TryComplete(string questId) => !string.IsNullOrEmpty(questId) && _completed.Add(questId);

        public static int RaiseMaxHealth(int current, int bonus, int cap)
        {
            return Math.Max(current, Math.Min(cap, current + Math.Max(0, bonus)));
        }

        public void Merge(SaveData data)
        {
            if (data?.completedQuestIds == null) return;
            for (int i = 0; i < data.completedQuestIds.Length; i++) TryComplete(data.completedQuestIds[i]);
        }

        /// <summary>maxHealth only ever goes up here: other quests may have raised the saved value.</summary>
        public void CaptureInto(SaveData data, int playerMaxHealth)
        {
            if (data == null) return;
            foreach (string id in _completed) data.AddCompletedQuest(id);
            data.maxHealth = Math.Max(data.maxHealth, playerMaxHealth);
        }

        /// <summary>Forgets everything and takes the state of another save.</summary>
        public void Reset(SaveData data = null)
        {
            _completed.Clear();
            Merge(data);
        }
    }
}
