using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Slot-based save/load over an ISaveBackend with JsonUtility. Plain class so it is testable.
    /// Bad or missing files are reported as SaveResult values, never as exceptions.
    /// </summary>
    public class SaveSystem
    {
        private readonly ISaveBackend _backend;
        private readonly string _keyPattern;
        private readonly int _currentVersion;
        private readonly ISaveMigration[] _migrations;

        public int SlotCount { get; }

        public SaveSystem(ISaveBackend backend,
            int slotCount = SaveConfig.DefaultSlotCount,
            string slotKeyPattern = SaveConfig.DefaultSlotKeyPattern,
            int currentVersion = SaveData.CurrentVersion,
            params ISaveMigration[] migrations)
        {
            _backend = backend ?? throw new ArgumentNullException(nameof(backend));
            SlotCount = Mathf.Max(1, slotCount);
            // A pattern without {0} would make every slot share one file.
            _keyPattern = slotKeyPattern != null && slotKeyPattern.Contains("{0}")
                ? slotKeyPattern
                : SaveConfig.DefaultSlotKeyPattern;
            _currentVersion = currentVersion;
            _migrations = migrations ?? Array.Empty<ISaveMigration>();
        }

        public bool IsValidSlot(int slot) => slot >= 0 && slot < SlotCount;

        public string KeyFor(int slot) => string.Format(_keyPattern, slot);

        /// <summary>Writes the data to the slot, stamping slot index, version and timestamp on it.</summary>
        public SaveResult Save(int slot, SaveData data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (!IsValidSlot(slot)) return SaveResult.InvalidSlot;

            data.slotIndex = slot;
            data.version = _currentVersion;
            data.savedAtUtcTicks = DateTime.UtcNow.Ticks;
            data.Sanitize();
            return _backend.Write(KeyFor(slot), JsonUtility.ToJson(data)) ? SaveResult.Ok : SaveResult.IoError;
        }

        /// <summary>
        /// data is non-null only for Ok. A migrated save stays in the old format on disk until the next Save.
        /// </summary>
        public SaveResult Load(int slot, out SaveData data)
        {
            data = null;
            if (!IsValidSlot(slot)) return SaveResult.InvalidSlot;

            string key = KeyFor(slot);
            if (!_backend.Exists(key)) return SaveResult.Empty;
            if (!_backend.Read(key, out string json)) return SaveResult.IoError;

            SaveData parsed = Parse(json);
            if (parsed == null || parsed.version <= 0) return SaveResult.Corrupt;
            if (parsed.version > _currentVersion) return SaveResult.UnsupportedVersion;

            if (parsed.version < _currentVersion)
            {
                SaveResult migrated = Migrate(json, parsed.version, out parsed);
                if (migrated != SaveResult.Ok) return migrated;
            }

            parsed.slotIndex = slot;
            parsed.Sanitize();
            data = parsed;
            return SaveResult.Ok;
        }

        public SaveResult Delete(int slot)
        {
            if (!IsValidSlot(slot)) return SaveResult.InvalidSlot;
            return _backend.Delete(KeyFor(slot)) ? SaveResult.Ok : SaveResult.IoError;
        }

        public SaveSlotSummary[] ListSlots()
        {
            var summaries = new SaveSlotSummary[SlotCount];
            for (int i = 0; i < SlotCount; i++)
            {
                SaveResult state = Load(i, out SaveData data);
                summaries[i] = new SaveSlotSummary(i, state, data);
            }

            return summaries;
        }

        /// <summary>Lowest slot with nothing stored, or -1. Corrupt slots do not count as empty.</summary>
        public int FindEmptySlot()
        {
            for (int i = 0; i < SlotCount; i++)
            {
                if (!_backend.Exists(KeyFor(i))) return i;
            }

            return -1;
        }

        private SaveResult Migrate(string json, int fromVersion, out SaveData data)
        {
            data = null;
            for (int version = fromVersion; version < _currentVersion; version++)
            {
                ISaveMigration step = FindMigration(version);
                if (step == null) return SaveResult.UnsupportedVersion;

                try
                {
                    json = step.Upgrade(json);
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"Save migration from version {version} failed: {e.Message}");
                    return SaveResult.Corrupt;
                }
            }

            data = Parse(json);
            if (data == null) return SaveResult.Corrupt;
            data.version = _currentVersion;
            return SaveResult.Ok;
        }

        private ISaveMigration FindMigration(int fromVersion)
        {
            for (int i = 0; i < _migrations.Length; i++)
            {
                if (_migrations[i] != null && _migrations[i].FromVersion == fromVersion) return _migrations[i];
            }

            return null;
        }

        private static SaveData Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            try
            {
                return JsonUtility.FromJson<SaveData>(json);
            }
            catch (ArgumentException)
            {
                return null;
            }
        }
    }
}
