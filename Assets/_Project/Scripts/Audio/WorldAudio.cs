using UnityEngine;

namespace HacHo
{
    /// <summary>Scene-wide events: the mud thud that ends a wrestling bout and the save chime.</summary>
    public class WorldAudio : MonoBehaviour
    {
        private DrumCueService _drums;
        private SaveService _save;

        // Start, not OnEnable: the services set their Active in Awake.
        private void Start()
        {
            _drums = DrumCueService.Active;
            if (_drums != null) _drums.OnDrumCueTriggered += HandleDrumCue;
            _save = SaveService.Active;
            if (_save != null) _save.OnSaved += HandleSaved;
        }

        private void OnDestroy()
        {
            if (_drums != null) _drums.OnDrumCueTriggered -= HandleDrumCue;
            if (_save != null) _save.OnSaved -= HandleSaved;
        }

        private static void HandleDrumCue(DrumCueType cue, Transform anchor, float seconds)
        {
            // Both a won throw and being thrown end on the single final beat.
            if (cue == DrumCueType.PhanThangBai && SfxPlayer.Active != null) SfxPlayer.Active.Play(SfxId.ThrowThudMud);
        }

        private static void HandleSaved(SaveResult result)
        {
            if (result == SaveResult.Ok && SfxPlayer.Active != null) SfxPlayer.Active.Play(SfxId.SaveChime);
        }
    }
}
