using UnityEngine;

namespace HacHo
{
    /// <summary>M4-05: drum-cue ring pulses and the mud splash of a wrestling throw.</summary>
    public class VfxWorldFx : MonoBehaviour
    {
        private DrumCueService _drum;

        private void Update()
        {
            // DrumCueService may wake after this component; re-subscribe whenever the instance changes.
            if (_drum == DrumCueService.Active) return;
            Unsubscribe();
            _drum = DrumCueService.Active;
            if (_drum != null) _drum.OnDrumCueTriggered += HandleCue;
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Unsubscribe()
        {
            if ((object)_drum != null) _drum.OnDrumCueTriggered -= HandleCue;
            _drum = null;
        }

        private void HandleCue(DrumCueType cue, Transform anchor, float duration)
        {
            VfxPlayer player = VfxPlayer.Active;
            if (player == null || player.Library == null) return;
            if (cue == DrumCueType.PhanThangBai) SplashMud(player, anchor);
            if (anchor == null) return;

            float[] times = DrumPulsePattern.Times(cue, player.ReducedFlashing);
            var offset = new Vector3(0f, player.Library.drumRingHeight, 0f);
            Color color = player.Library.DrumColor(cue);
            for (int i = 0; i < times.Length; i++)
            {
                int handle = player.Play(VfxKind.DrumRing, offset, 1, anchor, DrumPulsePattern.Scale(cue), times[i]);
                player.SetTint(handle, color);
            }
        }

        /// <summary>The cue fires while the grapple is still set, before the loser moves.</summary>
        private static void SplashMud(VfxPlayer player, Transform anchor)
        {
            GrappleSystem grapple = GrappleSystem.Active;
            if (grapple == null || anchor != grapple.transform) return;

            Transform loser = grapple.transform;
            if (grapple.IsPlayerInitiator && grapple.ActiveTarget != null) loser = grapple.ActiveTarget.Transform;
            player.Play(VfxKind.MudSplash, loser.position);
        }
    }
}
