using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace HacHo.Tests
{
    public class SaveSystemTests
    {
        private class RenameGoldToCoins : ISaveMigration
        {
            public int FromVersion => 1;
            public string Upgrade(string json) => json.Replace("\"gold\"", "\"coins\"");
        }

        private MemorySaveBackend _backend;
        private SaveSystem _saves;

        [SetUp]
        public void SetUp()
        {
            _backend = new MemorySaveBackend();
            _saves = new SaveSystem(_backend);
        }

        [Test]
        public void SaveThenLoad_RoundTripsAllFields()
        {
            var data = new SaveData
            {
                stageId = "man2_ben_van",
                checkpointId = "leu_2",
                difficulty = DifficultyLevel.Hard,
                coins = 42,
                unlockedPageIds = new[] { "trang_1", "trang_2" },
                unlockedMoveIds = new[] { "ho_xuat_son" },
                playTimeSeconds = 1234.5
            };
            data.SetTam(new TamSnapshot(63, 4, 1, 2));

            Assert.That(_saves.Save(1, data), Is.EqualTo(SaveResult.Ok));
            Assert.That(_saves.Load(1, out SaveData loaded), Is.EqualTo(SaveResult.Ok));

            Assert.That(loaded.version, Is.EqualTo(SaveData.CurrentVersion));
            Assert.That(loaded.slotIndex, Is.EqualTo(1));
            Assert.That(loaded.stageId, Is.EqualTo("man2_ben_van"));
            Assert.That(loaded.checkpointId, Is.EqualTo("leu_2"));
            Assert.That(loaded.difficulty, Is.EqualTo(DifficultyLevel.Hard));
            Assert.That(loaded.coins, Is.EqualTo(42));
            Assert.That(loaded.unlockedPageIds, Is.EqualTo(new[] { "trang_1", "trang_2" }));
            Assert.That(loaded.unlockedMoveIds, Is.EqualTo(new[] { "ho_xuat_son" }));
            Assert.That(loaded.playTimeSeconds, Is.EqualTo(1234.5));
            Assert.That(loaded.savedAtUtcTicks, Is.GreaterThan(0L));
            Assert.That(loaded.GetTam().Score, Is.EqualTo(63));
            Assert.That(loaded.GetTam().RescuedVillagersCount, Is.EqualTo(2));
        }

        [Test]
        public void ThreeSlots_AreIndependent()
        {
            for (int i = 0; i < 3; i++) _saves.Save(i, new SaveData { coins = i * 10 });
            _saves.Save(1, new SaveData { coins = 99 });

            SaveSlotSummary[] slots = _saves.ListSlots();

            Assert.That(slots.Length, Is.EqualTo(3));
            Assert.That(slots[0].Coins, Is.EqualTo(0));
            Assert.That(slots[1].Coins, Is.EqualTo(99));
            Assert.That(slots[2].Coins, Is.EqualTo(20));
        }

        [Test]
        public void InvalidSlot_IsRejected()
        {
            Assert.That(_saves.Save(3, new SaveData()), Is.EqualTo(SaveResult.InvalidSlot));
            Assert.That(_saves.Load(-1, out _), Is.EqualTo(SaveResult.InvalidSlot));
            Assert.That(_saves.Delete(3), Is.EqualTo(SaveResult.InvalidSlot));
        }

        [TestCase("")]
        [TestCase("not json {{{")]
        [TestCase("{}")]
        [TestCase("{\"version\":1,\"coins\":")]
        public void CorruptFile_ReportsCorruptWithoutThrowing(string content)
        {
            _backend.Write(_saves.KeyFor(0), content);

            Assert.That(_saves.Load(0, out SaveData data), Is.EqualTo(SaveResult.Corrupt));
            Assert.That(data, Is.Null);
            Assert.That(_saves.ListSlots()[0].State, Is.EqualTo(SaveResult.Corrupt));
            Assert.That(_saves.FindEmptySlot(), Is.EqualTo(1));
        }

        [Test]
        public void MissingSlot_IsEmpty()
        {
            Assert.That(_saves.Load(2, out SaveData data), Is.EqualTo(SaveResult.Empty));
            Assert.That(data, Is.Null);
        }

        [Test]
        public void OlderVersion_RunsMigration()
        {
            var newer = new SaveSystem(_backend, 3, SaveConfig.DefaultSlotKeyPattern, 2, new RenameGoldToCoins());
            _backend.Write(newer.KeyFor(0), "{\"version\":1,\"gold\":7}");

            Assert.That(newer.Load(0, out SaveData data), Is.EqualTo(SaveResult.Ok));
            Assert.That(data.version, Is.EqualTo(2));
            Assert.That(data.coins, Is.EqualTo(7));
        }

        [Test]
        public void VersionWithoutMigrationPath_IsUnsupported()
        {
            var newer = new SaveSystem(_backend, 3, SaveConfig.DefaultSlotKeyPattern, 2);
            _backend.Write(newer.KeyFor(0), "{\"version\":1}");
            _backend.Write(newer.KeyFor(1), "{\"version\":3}");

            Assert.That(newer.Load(0, out _), Is.EqualTo(SaveResult.UnsupportedVersion));
            Assert.That(newer.Load(1, out _), Is.EqualTo(SaveResult.UnsupportedVersion));
        }

        [Test]
        public void Delete_EmptiesOnlyThatSlot()
        {
            _saves.Save(0, new SaveData());
            _saves.Save(1, new SaveData());

            Assert.That(_saves.Delete(0), Is.EqualTo(SaveResult.Ok));
            Assert.That(_saves.Load(0, out _), Is.EqualTo(SaveResult.Empty));
            Assert.That(_saves.Load(1, out _), Is.EqualTo(SaveResult.Ok));
        }

        [Test]
        public void FailedWrite_ReportsIoError()
        {
            _backend.FailWrites = true;

            Assert.That(_saves.Save(0, new SaveData()), Is.EqualTo(SaveResult.IoError));
        }

        [Test]
        public void FileBackend_OverwritesRecoversTempAndDeletes()
        {
            string root = Path.Combine(Application.temporaryCachePath, "hacho_save_tests");
            if (Directory.Exists(root)) Directory.Delete(root, true);
            try
            {
                var file = new FileSaveBackend(root);
                Assert.That(file.Write("slot", "one"), Is.True);
                Assert.That(file.Write("slot", "two"), Is.True);
                Assert.That(file.Read("slot", out string content), Is.True);
                Assert.That(content, Is.EqualTo("two"));
                Assert.That(Directory.GetFiles(root).Length, Is.EqualTo(1));

                // Simulate a stop between removing the old file and renaming the temp one.
                string path = Path.Combine(root, "slot.json");
                File.Move(path, path + ".tmp");
                Assert.That(file.Read("slot", out content), Is.True);
                Assert.That(content, Is.EqualTo("two"));

                Assert.That(file.Delete("slot"), Is.True);
                Assert.That(file.Exists("slot"), Is.False);
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }
    }
}
