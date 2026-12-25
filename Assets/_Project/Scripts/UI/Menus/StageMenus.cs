using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace HacHo
{
    /// <summary>
    /// Pause menu (move list, settings, notebook) and the end-of-stage summary of one stage scene.
    /// Pause is not available while a story sequence plays.
    /// </summary>
    public class StageMenus : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private StringTable stringTable;
        [SerializeField] private string stageId = "man1_ha_de";
        [Tooltip("Optional. Empty = OS font (not available on WebGL).")]
        [SerializeField] private Font font;

        private readonly MenuStack _menu = new MenuStack();
        private readonly MenuInput _input = new MenuInput();
        private readonly MenuRenderer _renderer = new MenuRenderer();
        private SettingsPages _settings;
        private StoryPanelPlayer _story;
        private DrumCueService _drums;
        private PlayerController _player;
        private InputActionMap _map;
        private StageBaseline _baseline;
        private bool _playerWasEnabled;
        private bool _mapWasEnabled;
        private bool _frozen;
        private bool _summary;
        private bool _summaryPending;
        private bool _hadGamepad;
        private int _clicked = -1;

        public bool IsOpen => _menu.IsOpen;

        /// <summary>Raised when the summary is closed. Without a listener the game returns to the main menu.</summary>
        public event Action OnSummaryClosed;

        public void Configure(InputActionAsset actions, StringTable table, string stage)
        {
            inputActions = actions;
            stringTable = table;
            stageId = stage;
        }

        /// <summary>Call once when the stage is finished. Waits for a running story sequence.</summary>
        public void ShowStageSummary() => _summaryPending = true;

        private void Start()
        {
            _input.Enable(inputActions);
            _settings = new SettingsPages(_menu, inputActions, stringTable, _input);
            SettingsService.Apply(inputActions);
            _baseline = StageBaseline.From(Session);
            SubscribeDrums();
            FindStory();
        }

        private void OnEnable() => SubscribeDrums();

        private static void MenuSound(SfxId id)
        {
            SfxPlayer sfx = SfxPlayer.Active;
            if (sfx != null) sfx.Play(id);
        }

        private void OnDisable()
        {
            _settings?.Cancel();
            _menu.Close();
            _summary = false;
            Unfreeze();
            if (_drums != null) _drums.OnDrumCueTriggered -= OnDrumCue;
            _drums = null;
        }

        private void OnDestroy() => _input.Dispose();

        private void OnApplicationPause(bool paused)
        {
            if (paused) Pause();
        }

        private void Update()
        {
            // GDD v2 §18: pause when the pad is unplugged.
            bool hasGamepad = Gamepad.current != null;
            if (_hadGamepad && !hasGamepad) Pause();
            _hadGamepad = hasGamepad;

            if (_settings == null) return;
            if (_summaryPending) FindStory();

            if (StoryPlaying)
            {
                // A sequence started under the pause menu takes over the screen and the Confirm key.
                if (_menu.IsOpen && !_summary) Resume();
                return;
            }

            if (_summaryPending)
            {
                OpenSummary();
                return;
            }

            if (!_menu.IsOpen)
            {
                if (_input.PausePressed) Pause();
                return;
            }

            if (_settings.IsListening) return;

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
            else if (back)
            {
                if (!_menu.Pop() && !_summary) Resume();
            }
            else if (vertical != 0)
            {
                MenuSound(SfxId.UiMove);
                _menu.Step(vertical);
            }
            else if (horizontal != 0) _menu.Adjust(horizontal);
        }

        private void LateUpdate()
        {
            // HitStopService and the debug keys also write timeScale; hold 0 after them every frame.
            if (_frozen) Time.timeScale = 0f;
        }

        private void OnGUI()
        {
            if (!_menu.IsOpen || StoryPlaying) return;
            GUI.depth = -50; // above the HUD, below story panels
            _renderer.Draw(_menu, font, T("ui.hint.nav"), i => _clicked = i);
        }

        public void Pause()
        {
            if (!isActiveAndEnabled || _settings == null || _menu.IsOpen) return;
            FindStory();
            if (StoryPlaying) return;
            Freeze();
            _menu.Open(PauseRoot);
        }

        public void Resume()
        {
            _settings?.Cancel();
            _menu.Close();
            _clicked = -1;
            Unfreeze();
        }

        private bool StoryPlaying => _story != null && _story.IsPlaying;

        // Allocates, so only called on start and when a menu is about to open.
        private void FindStory()
        {
            if (_story != null) return;
            StoryPanelPlayer[] found = Resources.FindObjectsOfTypeAll<StoryPanelPlayer>();
            if (found.Length > 0) _story = found[0];
        }

        private void Freeze()
        {
            if (_frozen) return;
            _frozen = true;

            GameObject found = GameObject.FindWithTag("Player");
            _player = found != null ? found.GetComponent<PlayerController>() : null;
            _map = inputActions != null ? inputActions.FindActionMap("Gameplay", throwIfNotFound: false) : null;
            _mapWasEnabled = _map != null && _map.enabled;
            _playerWasEnabled = _player != null && _player.enabled;

            if (_playerWasEnabled)
            {
                // The release of J is never delivered to a disabled controller: drop a half-held charge.
                ComboRunner combo = _player.GetComponent<ComboRunner>();
                if (combo != null && (!combo.IsAttacking || combo.IsCharging)) combo.CancelCurrentAttack();
                _player.enabled = false;
            }

            _map?.Disable();
            Time.timeScale = 0f;
            AudioListener.pause = true;
            if (SaveService.Active != null) SaveService.Active.PlayTimeStopped = true;
        }

        private void Unfreeze()
        {
            if (!_frozen) return;
            _frozen = false;

            if (_mapWasEnabled) _map.Enable();
            if (_playerWasEnabled && _player != null) _player.enabled = true;
            Time.timeScale = PauseFreeze.ResumeTimeScale(HitStopService.IsFrozen, M0DebugState.SlowMotionActive);
            AudioListener.pause = false;
            if (SaveService.Active != null) SaveService.Active.PlayTimeStopped = false;
        }

        private void SubscribeDrums()
        {
            if (_drums != null || DrumCueService.Active == null) return;
            _drums = DrumCueService.Active;
            _drums.OnDrumCueTriggered += OnDrumCue;
        }

        private static void OnDrumCue(DrumCueType cue, Transform anchor, float seconds)
        {
            if (SettingsService.Current.drumIcons || anchor == null) return;
            DrumCueOverheadIcon icon = anchor.GetComponentInChildren<DrumCueOverheadIcon>(true);
            if (icon != null) icon.Hide();
        }

        private static SaveData Session => SaveService.Active != null ? SaveService.Active.Session : null;

        private MenuPage PauseRoot()
        {
            var page = new MenuPage(T("ui.pause.title"));
            page.Button(T("ui.pause.resume"), Resume);
            page.Button(T("ui.pause.moves"), () => _menu.Push(Moves));
            page.Button(T("ui.pause.notebook"), () => _menu.Push(Notebook));
            page.Button(T("ui.menu.settings"), () => _settings.Open());
            if (Application.CanStreamedLevelBeLoaded(MenuCatalog.MainMenuScene))
                page.Button(T("ui.pause.to_menu"), () => _menu.Push(ConfirmLeave));
            return page;
        }

        private MenuPage ConfirmLeave()
        {
            var page = new MenuPage(T("ui.pause.to_menu"));
            page.Text(T("ui.pause.to_menu_warn"));
            page.Button(T("ui.common.no"), () => _menu.Pop());
            page.Button(T("ui.common.yes"), ToMainMenu);
            return page;
        }

        private void ToMainMenu()
        {
            if (!Application.CanStreamedLevelBeLoaded(MenuCatalog.MainMenuScene)) return;
            Resume();
            if (SaveService.Active != null) SaveService.Active.EndSession();
            Time.timeScale = 1f;
            SceneManager.LoadScene(MenuCatalog.MainMenuScene);
        }

        private MenuPage Moves()
        {
            var page = new MenuPage(T("ui.moves.title"));
            GameObject player = GameObject.FindWithTag("Player");
            SpecialMoveRunner runner = player != null ? player.GetComponent<SpecialMoveRunner>() : null;
            string special = Key("Keyboard/Special");
            string crouch = Key("Keyboard/Crouch");
            string guard = Key("Keyboard/Guard");

            // TODO(thiết kế): the list shows keyboard keys only; per-device button icons come with art.
            for (int i = 0; i < MenuCatalog.MoveIds.Length; i++)
            {
                string id = MenuCatalog.MoveIds[i];
                string pageId = MenuCatalog.PageId(i + 1);
                string name = T("ui.move." + id);
                string howTo = MenuStrings.Format(stringTable, "ui.howto." + id, special, crouch, guard);
                bool owned = (runner != null && runner.HasPage(pageId))
                             || (Session != null && Array.IndexOf(Session.unlockedPageIds, pageId) >= 0);

                // Button (not Text) so keyboard and pad can scroll the list.
                string key = i >= MenuCatalog.FirstReleaseMoves ? "ui.moves.later" : owned ? "ui.moves.ready" : "ui.moves.locked";
                page.Button(MenuStrings.Format(stringTable, key, name, howTo, i + 1), () => { });
            }

            page.Button(T("ui.common.back"), () => _menu.Pop());
            return page;
        }

        private string Key(string slotId) => InputRebinder.DisplayName(_settings.PathOf(slotId));

        private MenuPage Notebook()
        {
            var page = new MenuPage(T("ui.pause.notebook"));
            page.Button(T("ui.note.pages"), () => _menu.Push(NotebookPages));
            page.Button(T("ui.note.grapples"), () => _menu.Push(NotebookGrapples));
            page.Button(T("ui.note.characters"),
                () => _menu.Push(() => NotebookList("ui.note.characters", "ui.char.", Session?.metCharacterIds)));
            page.Button(T("ui.note.stories"),
                () => _menu.Push(() => NotebookList("ui.note.stories", "note.story.", Session?.heardStoryIds)));
            page.Button(T("ui.common.back"), () => _menu.Pop());
            return page;
        }

        private MenuPage NotebookPages()
        {
            var page = new MenuPage(T("ui.note.pages"));
            for (int i = 0; i < MenuCatalog.MoveIds.Length; i++)
            {
                bool found = Session != null && Array.IndexOf(Session.unlockedPageIds, MenuCatalog.PageId(i + 1)) >= 0;
                string label = found
                    ? MenuStrings.Format(stringTable, "ui.note.page_found", i + 1, T("ui.move." + MenuCatalog.MoveIds[i]))
                    : MenuStrings.Format(stringTable, "ui.note.page_missing", i + 1);
                page.Button(label, () => { });
            }

            page.Button(T("ui.common.back"), () => _menu.Pop());
            return page;
        }

        private MenuPage NotebookGrapples()
        {
            var page = new MenuPage(T("ui.note.grapples"));
            foreach (string id in MenuCatalog.GrappleIds)
            {
                bool learned = Session != null && Array.IndexOf(Session.unlockedGrappleIds, id) >= 0;
                string name = T("ui.grapple." + id);
                page.Text(learned
                    ? MenuStrings.Format(stringTable, "ui.note.grapple_learned", name, T("ui.grapple_desc." + id))
                    : MenuStrings.Format(stringTable, "ui.note.grapple_missing", name));
            }

            page.Button(T("ui.common.back"), () => _menu.Pop());
            return page;
        }

        private MenuPage NotebookList(string titleKey, string prefix, string[] ids)
        {
            var page = new MenuPage(T(titleKey));
            if (ids == null || ids.Length == 0) page.Text(T("ui.note.empty"));
            else
            {
                foreach (string id in ids) page.Button(T(prefix + id), () => { });
            }

            page.Button(T("ui.common.back"), () => _menu.Pop());
            return page;
        }

        private void OpenSummary()
        {
            _summaryPending = false;
            _settings.Cancel();
            _summary = true;

            SaveData data = Session;
            if (data != null)
            {
                // Spare count lives in TamService until a save captures it.
                if (TamService.Active != null) data.SetTam(TamService.Active.CaptureSnapshot());
                NotebookLog.Add(ref data.completedStageIds, stageId);
                // Quitting on this screen continues in the rest village, not before the last fight.
                SaveService.Active.Autosave(stageId, RestVillageFlow.VillageCheckpointId);
            }

            StageSummary summary = StageSummary.Build(data, stageId, _baseline);
            Freeze();
            _menu.Open(() =>
            {
                var page = new MenuPage(MenuStrings.Format(stringTable, "ui.summary.title", T("ui.stage." + stageId)));
                page.Text(MenuStrings.Format(stringTable, "ui.summary.time", MenuFormat.PlayTime(summary.Seconds)));
                page.Text(MenuStrings.Format(stringTable, "ui.summary.spared", summary.Spared));
                page.Text(MenuStrings.Format(stringTable, "ui.summary.pages", summary.PagesFound, summary.PagesTotal));
                page.Text(MenuStrings.Format(stringTable, "ui.summary.quests", summary.Quests));
                page.Button(T("ui.summary.close"), CloseSummary);
                return page;
            });
            _input.SuppressUntilReleased(); // the finishing blow's J must not close the screen
        }

        private void CloseSummary()
        {
            _summary = false;
            if (OnSummaryClosed != null)
            {
                Resume();
                OnSummaryClosed.Invoke();
            }
            else if (Application.CanStreamedLevelBeLoaded(MenuCatalog.MainMenuScene)) ToMainMenu();
            else Resume();
        }

        private string T(string key) => MenuStrings.Get(stringTable, key);
    }
}
