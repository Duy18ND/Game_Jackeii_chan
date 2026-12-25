using System.Collections.Generic;
using UnityEngine;

namespace HacHo
{
    /// <summary>Choose 1 of 2 wrestling moves, once per finished stage (GDD v2 §7.3).</summary>
    public class MoveTeacherStation : RestMenuStation
    {
        [SerializeField] private RestVillageConfig village;
        [SerializeField] private GrappleMoveCatalog catalog;

        private RestVillageSettings _villageFallback;
        private GrappleMoveSettings _movesFallback;
        private List<GrappleMoveEntry> _offers = new List<GrappleMoveEntry>();

        private RestVillageSettings Village =>
            village != null ? village.settings : _villageFallback ??= new RestVillageSettings();

        private GrappleMoveSettings Moves =>
            catalog != null ? catalog.settings : _movesFallback ??= new GrappleMoveSettings();

        protected override string EntryPrompt => "L: học miếng vật";
        protected override string Title => _offers.Count > 0 ? "Chọn học một miếng vật" : "Chưa có miếng vật mới (tạm)";

        public void Configure(RestVillageConfig villageConfig, GrappleMoveCatalog moveCatalog)
        {
            village = villageConfig;
            catalog = moveCatalog;
        }

        protected override void FillRows(List<string> rows)
        {
            SaveData data = SaveService.Active != null ? SaveService.Active.Session : null;
            _offers = RestVillageRules.CurrentOffers(data, Village, Moves);
            foreach (GrappleMoveEntry move in _offers) rows.Add($"{move.displayName}: {move.description}");
        }

        protected override void Confirm(int index)
        {
            SaveService service = SaveService.Active;
            if (service == null || index >= _offers.Count) return;

            GrappleMoveEntry move = _offers[index];
            if (!RestVillageRules.TryLearn(service.Session, Village, Moves, move.id)) return;

            Message = $"Đã học {move.displayName}";
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null && player.TryGetComponent(out GrappleMoveBinding binding)) binding.Refresh();

            service.Autosave("", RestVillageFlow.VillageCheckpointId);
        }
    }
}
