using UnityEngine;
using UnityEngine.InputSystem;

namespace HacHo
{
    /// <summary>Main menu: continue, new game, 3 save slots, settings, quit.</summary>
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private StringTable stringTable;
        [Tooltip("Optional. Empty = OS font (not available on WebGL).")]
        [SerializeField] private Font font;

        private readonly MenuStack _menu = new MenuStack();
        private readonly MenuInput _input = new MenuInput();
        private readonly MenuRenderer _renderer = new MenuRenderer();
        private SettingsPages _settings;
        private string _notice;
        private int _clicked = -1;

        public void Configure(InputActionAsset actions, StringTable table)
        {
            inputActions = actions;
            stringTable = table;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            // TODO(thiết kế): time spent in the menu is not play time.
            if (SaveService.Active != null) SaveService.Active.EndSession();
            _input.Enable(inputActions);
            _settings = new SettingsPages(_menu, inputActions, stringTable, _input);
            SettingsService.Apply(inputActions);
            M0DebugState.SetDifficulty(SettingsService.Current.difficulty);
            _menu.Open(Root);
        }

        private void OnDestroy()
        {
            _settings?.Cancel();
            _input.Dispose();
        }

        private void Update()
        {
            if (_settings == null || _settings.IsListening || !_menu.IsOpen) return;

            _input.Read(Time.unscaledDeltaTime, out int vertical, out int horizontal, out bool confirm, out bool back);
            if (_clicked >= 0)
            {
                _menu.Select(_clicked);
                _clicked = -1;
                _menu.Submit();
            }
            else if (confirm)
            {
                MenuSound(SfxId.UiConfirm);
                _menu.Submit();
            }
            else if (back) _menu.Pop();
            else if (vertical != 0)
            {
                MenuSound(SfxId.UiMove);
                _menu.Step(vertical);
            }
            else if (horizontal != 0) _menu.Adjust(horizontal);
        }

        private static void MenuSound(SfxId id)
        {
            SfxPlayer sfx = SfxPlayer.Active;
            if (sfx != null) sfx.Play(id);
        }

        private void OnGUI()
        {
            _renderer.Draw(_menu, font, T("ui.hint.nav"), i => _clicked = i);
        }

        private MenuPage Root()
        {
            var page = new MenuPage(T("ui.title"));
            SaveService service = SaveService.Active;
            if (_notice != null) page.Text(_notice);
            if (service != null)
            {
                SaveSlotSummary[] slots = service.Saves.ListSlots();
                int latest = MenuFormat.LatestSlot(slots);
                if (latest >= 0) page.Button(T("ui.menu.continue"), () => Continue(latest));
                page.Button(T("ui.menu.new"), () => _menu.Push(NewGameSlots));
                page.Button(T("ui.menu.load"), () => _menu.Push(LoadSlots));
            }

            page.Button(T("ui.menu.settings"), () => _settings.Open());
            if (MenuFormat.CanQuit(Application.platform)) page.Button(T("ui.menu.quit"), Application.Quit);
            return page;
        }

        private MenuPage NewGameSlots()
        {
            var page = new MenuPage(T("ui.slot.pick_new"));
            foreach (SaveSlotSummary slot in SaveService.Active.Saves.ListSlots())
            {
                SaveSlotSummary s = slot;
                page.Button(MenuFormat.SlotLabel(stringTable, s), () =>
                {
                    if (s.IsEmpty) NewGame(s.SlotIndex);
                    else _menu.Push(() => ConfirmOverwrite(s.SlotIndex));
                });
            }

            page.Button(T("ui.common.back"), () => _menu.Pop());
            return page;
        }

        private MenuPage ConfirmOverwrite(int slot)
        {
            var page = new MenuPage(MenuStrings.Format(stringTable, "ui.slot.overwrite", slot + 1));
            page.Text(T("ui.slot.overwrite_warn"));
            page.Button(T("ui.common.no"), () => _menu.Pop());
            page.Button(T("ui.common.yes"), () => NewGame(slot));
            return page;
        }

        private MenuPage LoadSlots()
        {
            var page = new MenuPage(T("ui.menu.load"));
            foreach (SaveSlotSummary slot in SaveService.Active.Saves.ListSlots())
            {
                SaveSlotSummary s = slot;
                string label = MenuFormat.SlotLabel(stringTable, s);
                if (s.State == SaveResult.Ok) page.Button(label, () => Continue(s.SlotIndex));
                else page.Text(label);
            }

            page.Button(T("ui.common.back"), () => _menu.Pop());
            return page;
        }

        private void NewGame(int slot)
        {
            if (SaveService.Active.NewSession(slot)) LoadStage();
        }

        private void Continue(int slot)
        {
            if (SaveService.Active.LoadSession(slot) == SaveResult.Ok) LoadStage();
        }

        private void LoadStage()
        {
            if (SessionLoader.TryLoadStage(SaveService.Active))
            {
                _menu.Close();
                return;
            }

            SaveService.Active.EndSession();
            _notice = T("ui.stage.unavailable");
            _menu.Open(Root);
        }

        private string T(string key) => MenuStrings.Get(stringTable, key);
    }
}
