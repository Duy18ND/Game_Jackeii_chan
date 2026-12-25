using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M4-05: player-facing effect switches. The options menu sets <see cref="ReducedFlashing"/>;
    /// until it does, the library default applies. Not persisted here (saving goes through SaveSystem).
    /// </summary>
    public static class VfxSettings
    {
        private static bool? _reducedFlashing;

        public static bool? ReducedFlashingOverride => _reducedFlashing;

        public static bool ReducedFlashing
        {
            get => _reducedFlashing ?? false;
            set => _reducedFlashing = value;
        }

        public static bool Resolve(bool libraryDefault) => _reducedFlashing ?? libraryDefault;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset()
        {
            _reducedFlashing = null;
        }
    }
}
