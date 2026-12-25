using System;
using UnityEngine.InputSystem;

namespace HacHo
{
    /// <summary>Settings and key rebinding screens, used by both menus.</summary>
    public sealed class SettingsPages
    {
        private readonly MenuStack _menu;
        private readonly InputActionAsset _actions;
        private readonly StringTable _table;
        private readonly MenuInput _input;
        private readonly InputRebinder _rebinder = new InputRebinder();
        private string _listeningSlot;
        private bool _rejected;

        public SettingsPages(MenuStack menu, InputActionAsset actions, StringTable table, MenuInput input)
        {
            _menu = menu;
            _actions = actions;
            _table = table;
            _input = input;
        }

        public bool IsListening => _rebinder.IsListening;

        /// <summary>Drops a pending key capture (menu closed or object disabled).</summary>
        public void Cancel()
        {
            _rebinder.Stop();
            _listeningSlot = null;
        }

        public void Open() => _menu.Push(Root);

        private MenuPage Root()
        {
            GameSettings s = SettingsService.Current;
            var page = new MenuPage(T("ui.settings.title"));
            page.Choice(F("ui.settings.master", Percent(s.masterVolume)),
                d => Change(() => s.masterVolume = GameSettings.StepVolume(s.masterVolume, d)));
            page.Choice(F("ui.settings.music", Percent(s.musicVolume)),
                d => Change(() => s.musicVolume = GameSettings.StepVolume(s.musicVolume, d)));
            page.Choice(F("ui.settings.sfx", Percent(s.sfxVolume)),
                d => Change(() => s.sfxVolume = GameSettings.StepVolume(s.sfxVolume, d)));
            page.Choice(F("ui.settings.difficulty", Difficulty.ToVietnameseName()), ChangeDifficulty);
            page.Choice(F("ui.settings.drum_icons", OnOff(s.drumIcons)), _ => Change(() => s.drumIcons = !s.drumIcons));
            page.Choice(F("ui.settings.reduced_flashing", OnOff(s.reducedFlashing)),
                _ => Change(() => s.reducedFlashing = !s.reducedFlashing));
            page.Choice(F("ui.settings.subtitles", OnOff(s.subtitles)), _ => Change(() => s.subtitles = !s.subtitles));
            page.Button(T("ui.settings.keyboard"), () => OpenKeys(RebindableSlot.Keyboard));
            page.Button(T("ui.settings.gamepad"), () => OpenKeys(RebindableSlot.Gamepad));
            page.Button(T("ui.common.back"), () => _menu.Pop());
            return page;
        }

        private void OpenKeys(string device)
        {
            _rejected = false;
            _menu.Push(() => Keys(device));
        }

        private static SaveData Session => SaveService.Active != null ? SaveService.Active.Session : null;

        private static DifficultyLevel Difficulty => M0DebugState.CurrentDifficulty;

        private void ChangeDifficulty(int direction)
        {
            var level = (DifficultyLevel)(((int)Difficulty + Math.Sign(direction) + 3) % 3);
            SettingsService.Current.difficulty = level;
            M0DebugState.SetDifficulty(level);
            if (Session != null) Session.difficulty = level;
            SettingsService.Save();
        }

        private void Change(Action change)
        {
            change();
            SettingsService.Save();
            SettingsService.ApplyAudio();
        }

        private MenuPage Keys(string device)
        {
            bool keyboard = device == RebindableSlot.Keyboard;
            var page = new MenuPage(T(keyboard ? "ui.key.title_keyboard" : "ui.key.title_gamepad"));
            if (_rejected) page.Text(T("ui.key.reserved"));
            foreach (RebindableSlot slot in RebindRules.Slots)
            {
                if (slot.Device != device) continue;
                string id = slot.Id;
                string value = id == _listeningSlot
                    ? T(keyboard ? "ui.key.listening_keyboard" : "ui.key.listening_gamepad")
                    : InputRebinder.DisplayName(PathOf(id));
                page.Button(F("ui.key.row", T(slot.LabelKey), value), () => Listen(id));
            }

            page.Button(T("ui.key.reset"), () =>
            {
                SettingsService.Current.keys.RemoveAll(k => k.slot.StartsWith(device + "/", StringComparison.Ordinal));
                StoreKeys();
            });
            page.Button(T("ui.common.back"), () => _menu.Pop());
            return page;
        }

        private void Listen(string slotId)
        {
            _rejected = false;
            _listeningSlot = slotId;
            _rebinder.Listen(_actions, slotId, path =>
            {
                _listeningSlot = null;
                _input.SuppressUntilReleased();
                if (path != null)
                {
                    _rejected = !RebindRules.TryAssign(SettingsService.Current.keys, slotId, path,
                        id => InputRebinder.DefaultPath(_actions, id));
                    StoreKeys();
                }

                _menu.Refresh();
            });
        }

        private void StoreKeys()
        {
            SettingsService.Save();
            InputRebinder.Apply(_actions, SettingsService.Current.keys);
        }

        /// <summary>Current key of a slot, for the move list.</summary>
        public string PathOf(string slotId) => RebindRules.PathOf(SettingsService.Current.keys, slotId,
            id => InputRebinder.DefaultPath(_actions, id));

        private static int Percent(float volume) => (int)Math.Round(volume * 100f);

        private string OnOff(bool value) => T(value ? "ui.on" : "ui.off");

        private string T(string key) => MenuStrings.Get(_table, key);

        private string F(string key, params object[] args) => MenuStrings.Format(_table, key, args);
    }
}
