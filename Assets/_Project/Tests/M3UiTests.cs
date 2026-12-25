using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace HacHo.Tests
{
    public class M3UiTests
    {
        private static string Default(string slotId) => slotId == "Keyboard/Attack" ? "<Keyboard>/j"
            : slotId == "Keyboard/Guard" ? "<Keyboard>/l"
            : slotId == "Gamepad/Attack" ? "<Gamepad>/buttonWest" : "<" + slotId.Split('/')[0] + ">/none_" + slotId;

        [Test]
        public void Rebind_UsedKey_IsSwapped_AndResetToDefaultDropsOverride()
        {
            var keys = new List<KeyOverride>();
            Assert.IsTrue(RebindRules.TryAssign(keys, "Keyboard/Attack", "<Keyboard>/l", Default));
            Assert.AreEqual("<Keyboard>/l", RebindRules.PathOf(keys, "Keyboard/Attack", Default));
            Assert.AreEqual("<Keyboard>/j", RebindRules.PathOf(keys, "Keyboard/Guard", Default));

            Assert.IsTrue(RebindRules.TryAssign(keys, "Keyboard/Attack", "<Keyboard>/j", Default));
            Assert.AreEqual(0, keys.Count);
        }

        [Test]
        public void Rebind_ReservedOrWrongDevice_IsRejected()
        {
            var keys = new List<KeyOverride>();
            Assert.IsFalse(RebindRules.TryAssign(keys, "Keyboard/Attack", "<Keyboard>/escape", Default));
            Assert.IsFalse(RebindRules.TryAssign(keys, "Keyboard/Attack", "<Gamepad>/buttonWest", Default));
            Assert.IsFalse(RebindRules.TryAssign(keys, "Gamepad/Attack", "<Gamepad>/leftStick/up", Default));
            Assert.IsFalse(RebindRules.TryAssign(keys, "Gamepad/Attack", "<Gamepad>/start", Default));
            Assert.IsTrue(RebindRules.TryAssign(keys, "Gamepad/Attack", "<Gamepad>/leftStickPress", Default));
            Assert.AreEqual(1, keys.Count);
        }

        [Test]
        public void Settings_SanitizeAndVolumeSteps()
        {
            var s = new GameSettings { masterVolume = 3f, sfxVolume = -1f, difficulty = (DifficultyLevel)9, keys = null };
            s.Sanitize();
            Assert.AreEqual(1f, s.masterVolume);
            Assert.AreEqual(0f, s.sfxVolume);
            Assert.AreEqual(DifficultyLevel.Normal, s.difficulty);
            Assert.IsNotNull(s.keys);

            float v = 1f;
            for (int i = 0; i < 10; i++) v = GameSettings.StepVolume(v, -1);
            Assert.AreEqual(0f, v);
        }

        [Test]
        public void SettingsStore_RoundTripsThroughBackend()
        {
            var backend = new MemorySaveBackend();
            var store = new SettingsStore(backend);
            var s = new GameSettings { drumIcons = false, musicVolume = 0.3f };
            s.keys.Add(new KeyOverride("Keyboard/Attack", "<Keyboard>/u"));
            Assert.IsTrue(store.Save(s));

            GameSettings loaded = store.Load();
            Assert.IsTrue(backend.Exists(SettingsStore.Key));
            Assert.IsFalse(loaded.drumIcons);
            Assert.AreEqual(0.3f, loaded.musicVolume, 0.001f);
            Assert.AreEqual("<Keyboard>/u", loaded.keys[0].path);
        }

        [Test]
        public void Strings_MergeKeepsEditedRows_AndListedIdsHaveText()
        {
            var existing = new List<StringTableEntry> { new StringTableEntry("ui.menu.new", "Đã sửa") };
            List<StringTableEntry> merged = MenuStrings.MergeMissing(existing);
            Assert.AreEqual("Đã sửa", merged[0].vi);
            Assert.AreEqual(MenuStrings.Defaults.Count, merged.Count);
            Assert.AreEqual(merged.Count, MenuStrings.MergeMissing(merged).Count);

            var keys = new List<string>();
            foreach (string id in MenuCatalog.MoveIds) { keys.Add("ui.move." + id); keys.Add("ui.howto." + id); }
            foreach (string id in MenuCatalog.GrappleIds) { keys.Add("ui.grapple." + id); keys.Add("ui.grapple_desc." + id); }
            foreach (string id in MenuCatalog.CharacterIds) keys.Add("ui.char." + id);
            foreach (RebindableSlot slot in RebindRules.Slots) keys.Add(slot.LabelKey);
            foreach (string key in keys) Assert.IsTrue(MenuStrings.Defaults.ContainsKey(key), key);
        }

        [Test]
        public void MenuStack_SkipsTextRows_WrapsAndPops()
        {
            var menu = new MenuStack();
            int pressed = 0;
            menu.Open(() => new MenuPage("a").Text("t").Button("1", () => pressed++).Text("t").Button("2", () => { }));
            Assert.AreEqual(1, menu.Selected);
            menu.Step(1);
            Assert.AreEqual(3, menu.Selected);
            menu.Step(1);
            Assert.AreEqual(1, menu.Selected);
            menu.Submit();
            Assert.AreEqual(1, pressed);
            menu.Push(() => new MenuPage("b").Text("only text"));
            menu.Submit();
            Assert.IsTrue(menu.Pop());
            Assert.IsFalse(menu.Pop());
            Assert.AreEqual("a", menu.Page.Title);
        }

        [Test]
        public void NavRepeater_StepsOnceThenRepeats()
        {
            var nav = new NavRepeater();
            Assert.AreEqual(1, nav.Step(1f, 0f));
            Assert.AreEqual(0, nav.Step(1f, 0.1f));
            Assert.AreEqual(1, nav.Step(1f, 0.5f));
            Assert.AreEqual(0, nav.Step(0f, 0.1f));
            Assert.AreEqual(-1, nav.Step(-1f, 0.1f));
        }

        [Test]
        public void Slots_LatestAndDetails()
        {
            var slots = new[]
            {
                new SaveSlotSummary(0, SaveResult.Ok, new SaveData { savedAtUtcTicks = 10, playTimeSeconds = 3725, coins = 7 }),
                new SaveSlotSummary(1, SaveResult.Ok, new SaveData { savedAtUtcTicks = 20 }),
                new SaveSlotSummary(2, SaveResult.Corrupt)
            };
            Assert.AreEqual(1, MenuFormat.LatestSlot(slots));
            string label = MenuFormat.SlotLabel(null, slots[0]);
            StringAssert.Contains("Màn 1: Hạ Đê", label);
            StringAssert.Contains("1:02:05", label);
            StringAssert.Contains("7 tiền", label);
            StringAssert.Contains("hỏng", MenuFormat.SlotLabel(null, slots[2]));
        }

        [Test]
        public void Quit_HiddenOnWebGl()
        {
            Assert.IsFalse(MenuFormat.CanQuit(RuntimePlatform.WebGLPlayer));
            Assert.IsTrue(MenuFormat.CanQuit(RuntimePlatform.WindowsPlayer));
        }

        [Test]
        public void Summary_CountsStageOnly()
        {
            var data = new SaveData
            {
                playTimeSeconds = 500,
                sparedEnemiesCount = 9,
                completedStageIds = new[] { "man1_ha_de" },
                completedQuestIds = new[] { "q1" },
                unlockedPageIds = new[] { "trang_1", "trang_4" }
            };
            StageBaseline start = StageBaseline.From(data);
            data.playTimeSeconds = 800;
            data.sparedEnemiesCount = 12;

            StageSummary s = StageSummary.Build(data, "man2_ben_van", start);
            Assert.AreEqual(300d, s.Seconds, 0.001);
            Assert.AreEqual(3, s.Spared);
            Assert.AreEqual(1, s.PagesFound);
            Assert.AreEqual(2, s.PagesTotal);
            Assert.AreEqual(0, s.Quests);
        }

        [Test]
        public void Notebook_AddsOnce_AndOldSaveFieldsAreSanitized()
        {
            var data = new SaveData { metCharacterIds = null, heardStoryIds = null };
            data.Sanitize();
            Assert.IsTrue(NotebookLog.Add(ref data.metCharacterIds, "ba_lang"));
            Assert.IsFalse(NotebookLog.Add(ref data.metCharacterIds, "ba_lang"));
            Assert.AreEqual(1, data.metCharacterIds.Length);
            Assert.AreEqual(0, data.heardStoryIds.Length);
        }

        [Test]
        public void Resume_DoesNotBreakHitStopOrSlowMotion()
        {
            Assert.AreEqual(0f, PauseFreeze.ResumeTimeScale(true, false));
            Assert.AreEqual(0.25f, PauseFreeze.ResumeTimeScale(false, true));
            Assert.AreEqual(1f, PauseFreeze.ResumeTimeScale(false, false));
        }
    }
}
