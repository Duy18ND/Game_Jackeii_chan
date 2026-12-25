using System;
using System.Collections.Generic;

namespace HacHo
{
    /// <summary>Remembers that the salt workers were saved, so the reward is paid once per save slot.</summary>
    public sealed class SaltWorkerLedger
    {
        public const string QuestId = "man3_cuu_diem_dan";

        public bool IsRescued { get; private set; }

        /// <summary>True the first time only.</summary>
        public bool TryComplete()
        {
            if (IsRescued) return false;
            IsRescued = true;
            return true;
        }

        public static int RaiseMaxHealth(int current, SaltWorkerSettings settings)
        {
            return Math.Max(current, Math.Min(settings.maxHealthCap, current + settings.maxHealthBonus));
        }

        public void CaptureInto(SaveData data, int playerMaxHealth)
        {
            if (data == null || !IsRescued) return;
            data.completedQuestIds ??= Array.Empty<string>();
            if (Array.IndexOf(data.completedQuestIds, QuestId) < 0)
            {
                data.completedQuestIds = new List<string>(data.completedQuestIds) { QuestId }.ToArray();
            }
            data.maxHealth = Math.Max(data.maxHealth, playerMaxHealth);
        }

        /// <summary>Takes the state of a save.</summary>
        public void Reset(SaveData data)
        {
            IsRescued = data?.completedQuestIds != null && Array.IndexOf(data.completedQuestIds, QuestId) >= 0;
        }
    }
}
