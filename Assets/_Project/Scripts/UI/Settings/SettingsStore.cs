using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>Settings persistence through <see cref="ISaveBackend"/> under its own key.</summary>
    public sealed class SettingsStore
    {
        public const string Key = "settings";

        private readonly ISaveBackend _backend;

        public SettingsStore(ISaveBackend backend)
        {
            _backend = backend ?? throw new ArgumentNullException(nameof(backend));
        }

        /// <summary>Never null: a missing or broken file reads as defaults.</summary>
        public GameSettings Load()
        {
            GameSettings settings = null;
            if (_backend.Exists(Key) && _backend.Read(Key, out string json) && !string.IsNullOrWhiteSpace(json))
            {
                try
                {
                    settings = JsonUtility.FromJson<GameSettings>(json);
                }
                catch (ArgumentException)
                {
                    settings = null;
                }
            }

            settings ??= new GameSettings();
            settings.Sanitize();
            return settings;
        }

        public bool Save(GameSettings settings)
        {
            if (settings == null) return false;
            settings.Sanitize();
            return _backend.Write(Key, JsonUtility.ToJson(settings));
        }
    }
}
