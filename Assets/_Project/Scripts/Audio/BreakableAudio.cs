using UnityEngine;

namespace HacHo
{
    /// <summary>Jar or basket sound when a Breakable2D breaks.</summary>
    [RequireComponent(typeof(Breakable2D))]
    public class BreakableAudio : MonoBehaviour
    {
        private Breakable2D _breakable;

        private void Awake() => _breakable = GetComponent<Breakable2D>();

        private void OnEnable() => _breakable.OnBroken += HandleBroken;

        private void OnDisable() => _breakable.OnBroken -= HandleBroken;

        private static void HandleBroken(Breakable2D broken)
        {
            if (SfxPlayer.Active == null) return;
            bool jar = broken.Def != null && broken.Def.id == "chum_sanh";
            SfxPlayer.Active.Play(jar ? SfxId.BreakJar : SfxId.BreakBasket);
        }
    }
}
