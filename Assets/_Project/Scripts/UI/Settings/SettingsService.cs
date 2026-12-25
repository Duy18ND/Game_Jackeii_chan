using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HacHo
{
    /// <summary>The loaded options and how they are pushed into the running game.</summary>
    public static class SettingsService
    {
        private static SettingsStore _store;
        private static GameSettings _current;

        public static GameSettings Current => _current ??= Store.Load();

        /// <summary>Raised after volumes, drum icons or subtitles may have changed.</summary>
        public static event Action OnChanged;

        private static SettingsStore Store => _store ??= new SettingsStore(SaveBackendFactory.Create());

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _store = null;
            _current = null;
            OnChanged = null;
        }

        public static void Save()
        {
            if (!Store.Save(Current)) Debug.LogWarning("Settings could not be saved.");
        }

        public static void Apply(InputActionAsset actions)
        {
            ApplyAudio();
            InputRebinder.Apply(actions, Current.keys);
        }

        public static void ApplyAudio()
        {
            AudioListener.volume = Current.masterVolume;
            VfxSettings.ReducedFlashing = Current.reducedFlashing;
            AudioVolumes.Music = Current.musicVolume; // the master volume is on the listener
            AudioVolumes.Sfx = Current.sfxVolume;

            // The drum service is the only sound effect source so far.
            DrumCueService drums = DrumCueService.Active;
            AudioSource source = drums != null ? drums.GetComponent<AudioSource>() : null;
            if (source != null) source.volume = Current.sfxVolume;

            OnChanged?.Invoke();
        }
    }
}
