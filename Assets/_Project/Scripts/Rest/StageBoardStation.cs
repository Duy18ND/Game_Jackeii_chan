using System.Collections.Generic;
using UnityEngine;

namespace HacHo
{
    /// <summary>Go on to the next stage or replay a finished one (GDD v2 §9).</summary>
    public class StageBoardStation : RestMenuStation
    {
        [SerializeField] private RestVillageConfig village;

        private readonly List<RestStageEntry> _entries = new List<RestStageEntry>();
        private RestVillageSettings _fallback;

        private RestVillageSettings Village =>
            village != null ? village.settings : _fallback ??= new RestVillageSettings();

        protected override string EntryPrompt => "L: xem đường đi";
        protected override string Title => "Đường đi";

        public void Configure(RestVillageConfig villageConfig) => village = villageConfig;

        protected override void FillRows(List<string> rows)
        {
            SaveData data = SaveService.Active != null ? SaveService.Active.Session : null;
            _entries.Clear();

            RestStageEntry next = RestVillageRules.NextStage(data, Village);
            if (next != null)
            {
                _entries.Add(next);
                rows.Add("Đi tiếp: " + next.displayName);
            }

            foreach (RestStageEntry stage in RestVillageRules.ReplayableStages(data, Village))
            {
                _entries.Add(stage);
                rows.Add("Chơi lại: " + stage.displayName);
            }
        }

        protected override void Confirm(int index)
        {
            if (index >= _entries.Count) return;

            RestStageEntry stage = _entries[index];
            if (!RestVillageFlow.CanLoad(stage.sceneName))
            {
                Message = "Màn này chưa dựng (tạm)";
                return;
            }

            // Give control back before the scene unloads.
            Leave();
            RestVillageFlow.GoToStage(stage);
        }
    }
}
