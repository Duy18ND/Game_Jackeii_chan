using System;

namespace HacHo
{
    /// <summary>
    /// Persisted state of one save slot (GDD v2 §9). Field names are the JSON schema: renaming or
    /// changing the meaning of one needs a CurrentVersion bump and an ISaveMigration.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public const int CurrentVersion = 1;

        // No initializer on purpose: a file without a version must read as 0 (corrupt).
        public int version;
        public int slotIndex;

        public string stageId = "man1_ha_de";
        public string checkpointId = "";
        public string[] completedStageIds = Array.Empty<string>();

        // TODO(thiết kế): GDD says replayed stages keep the best Tâm per stage; only the running value is stored.
        public int tamScore = 50;
        public int sparedEnemiesCount;
        public int overkillCount;
        public int rescuedVillagersCount;

        public DifficultyLevel difficulty = DifficultyLevel.Normal;
        public int coins;
        public int maxHealth = 100;
        public int potionCount; // thuoc_hoi_mau
        // Missing in older saves, which read as 0 / empty.
        public int qiPotionCount;
        public int reviveCount;

        // M2 mini games: rewards are one-time per slot. Missing in older saves, which read as defaults.
        public bool mudBallRewardClaimed;
        public int bestPotCount;

        // M5: boat race and stilt walk rewards, also one-time per slot.
        public bool boatRaceRewardClaimed;
        public bool stiltWalkRewardClaimed;
        public int qiPotionCount;

        public string[] unlockedPageIds = Array.Empty<string>();
        public string[] unlockedMoveIds = Array.Empty<string>();
        public string[] unlockedGrappleIds = Array.Empty<string>();
        /// <summary>Stages whose wrestling move has already been chosen at the rest village.</summary>
        public string[] moveChoiceStageIds = Array.Empty<string>();
        public string[] completedQuestIds = Array.Empty<string>();
        // Quest items picked up, as "questId:itemId". Missing in older saves, which read as empty.
        public string[] collectedItemIds = Array.Empty<string>();

        // M3 notebook. Missing in older saves, which read as empty.
        public string[] metCharacterIds = Array.Empty<string>();
        public string[] heardStoryIds = Array.Empty<string>();

        public double playTimeSeconds;
        public long savedAtUtcTicks;

        public void SetTam(in TamSnapshot snapshot)
        {
            tamScore = snapshot.Score;
            sparedEnemiesCount = snapshot.SparedEnemiesCount;
            overkillCount = snapshot.OverkillCount;
            rescuedVillagersCount = snapshot.RescuedVillagersCount;
        }

        public TamSnapshot GetTam()
        {
            return new TamSnapshot(tamScore, sparedEnemiesCount, overkillCount, rescuedVillagersCount);
        }

        public bool HasCompletedQuest(string questId)
        {
            return completedQuestIds != null && Array.IndexOf(completedQuestIds, questId) >= 0;
        }

        /// <summary>Records a finished quest once; false when it was already there or the id is empty.</summary>
        public bool AddCompletedQuest(string questId)
        {
            if (string.IsNullOrEmpty(questId) || HasCompletedQuest(questId)) return false;
            completedQuestIds ??= Array.Empty<string>();
            Array.Resize(ref completedQuestIds, completedQuestIds.Length + 1);
            completedQuestIds[completedQuestIds.Length - 1] = questId;
            return true;
        }

        /// <summary>Replaces null strings and arrays so readers never have to null-check.</summary>
        public void Sanitize()
        {
            stageId ??= "";
            checkpointId ??= "";
            completedStageIds ??= Array.Empty<string>();
            unlockedPageIds ??= Array.Empty<string>();
            unlockedMoveIds ??= Array.Empty<string>();
            unlockedGrappleIds ??= Array.Empty<string>();
            completedQuestIds ??= Array.Empty<string>();
            collectedItemIds ??= Array.Empty<string>();
            moveChoiceStageIds ??= Array.Empty<string>();
            potionCount = Math.Max(0, potionCount);
            qiPotionCount = Math.Max(0, qiPotionCount);
            reviveCount = Math.Max(0, reviveCount);
            metCharacterIds ??= Array.Empty<string>();
            heardStoryIds ??= Array.Empty<string>();
            bestPotCount = Math.Max(0, bestPotCount);
        }
    }
}
