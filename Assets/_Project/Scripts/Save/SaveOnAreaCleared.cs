using UnityEngine;

namespace HacHo
{
    /// <summary>Autosaves when a locked combat area is cleared (GDD v2 §9: save at the end of each area).</summary>
    public class SaveOnAreaCleared : MonoBehaviour
    {
        [SerializeField] private CombatArenaSection section;
        [SerializeField] private string stageId = "man1_ha_de";
        [SerializeField] private string checkpointId = "";

        public void Configure(CombatArenaSection arena, string stage, string checkpoint)
        {
            section = arena;
            stageId = stage;
            checkpointId = checkpoint;
        }

        private void OnEnable()
        {
            if (section != null) section.OnCleared += Save;
        }

        private void OnDisable()
        {
            if (section != null) section.OnCleared -= Save;
        }

        private void Save()
        {
            if (SaveService.Active != null) SaveService.Active.Autosave(stageId, checkpointId);
        }
    }
}
