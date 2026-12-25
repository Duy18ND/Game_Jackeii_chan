using System;
using System.Collections.Generic;

namespace HacHo
{
    /// <summary>Pure rest village progress rules over SaveData (GDD v2 §7.3, §9, §14.1).</summary>
    public static class RestVillageRules
    {
        public static bool IsCompleted(SaveData data, string stageId) =>
            data?.completedStageIds != null && Array.IndexOf(data.completedStageIds, stageId) >= 0;

        public static void MarkCompleted(SaveData data, string stageId)
        {
            if (data == null || string.IsNullOrEmpty(stageId) || IsCompleted(data, stageId)) return;
            data.completedStageIds = Append(data.completedStageIds, stageId);
        }

        /// <summary>First finished stage whose move has not been chosen, or null.</summary>
        public static RestStageEntry PendingMoveStage(SaveData data, RestVillageSettings settings)
        {
            if (data == null) return null;
            foreach (RestStageEntry stage in settings.stages)
            {
                if (!stage.grantsMove || !IsCompleted(data, stage.stageId)) continue;
                if (data.moveChoiceStageIds != null
                    && Array.IndexOf(data.moveChoiceStageIds, stage.stageId) >= 0) continue;
                return stage;
            }

            return null;
        }

        /// <summary>Moves offered now; empty when there is nothing to choose.</summary>
        public static List<GrappleMoveEntry> CurrentOffers(SaveData data, RestVillageSettings settings,
            GrappleMoveSettings moves)
        {
            return PendingMoveStage(data, settings) == null
                ? new List<GrappleMoveEntry>()
                : GrappleMoveRules.Offer(moves, data.unlockedGrappleIds, settings.offersPerStage);
        }

        /// <summary>Learns one of the offered moves and uses up that stage's choice.</summary>
        public static bool TryLearn(SaveData data, RestVillageSettings settings, GrappleMoveSettings moves,
            string moveId)
        {
            RestStageEntry stage = PendingMoveStage(data, settings);
            if (stage == null) return false;
            if (!CurrentOffers(data, settings, moves).Exists(m => m.id == moveId)) return false;

            data.unlockedGrappleIds = Append(data.unlockedGrappleIds, moveId);
            data.moveChoiceStageIds = Append(data.moveChoiceStageIds, stage.stageId);
            return true;
        }

        public static List<RestStageEntry> ReplayableStages(SaveData data, RestVillageSettings settings)
        {
            var stages = new List<RestStageEntry>();
            foreach (RestStageEntry stage in settings.stages)
            {
                if (IsCompleted(data, stage.stageId)) stages.Add(stage);
            }

            return stages;
        }

        /// <summary>First stage in order not finished yet; null after the last one.</summary>
        public static RestStageEntry NextStage(SaveData data, RestVillageSettings settings)
        {
            foreach (RestStageEntry stage in settings.stages)
            {
                if (!IsCompleted(data, stage.stageId)) return stage;
            }

            return null;
        }

        private static string[] Append(string[] values, string value)
        {
            int length = values != null ? values.Length : 0;
            var result = new string[length + 1];
            if (length > 0) Array.Copy(values, result, length);
            result[length] = value;
            return result;
        }
    }
}
