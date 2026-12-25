using UnityEngine;
using UnityEngine.SceneManagement;

namespace HacHo
{
    /// <summary>
    /// Course of one stage: opening story, play, last fight, closing story, summary, rest village.
    /// </summary>
    public class StageFlow : MonoBehaviour
    {
        [SerializeField] private string stageId = "man1_ha_de";
        [SerializeField] private PlayerController player;
        [SerializeField] private StoryPanelPlayer story;
        [SerializeField] private StageMenus menus;
        [SerializeField] private StorySequenceDef opening;
        [SerializeField] private StorySequenceDef closing;
        [Tooltip("The fight that ends the stage. Must implement IStageClearSource.")]
        [SerializeField] private MonoBehaviour lastFight;
        [Tooltip("Notebook entries earned by finishing the stage.")]
        [SerializeField] private string[] charactersMet = System.Array.Empty<string>();

        [Tooltip("0 = the stage ends with the fight. Otherwise Truong walks on to this x first.")]
        [SerializeField] private float exitX;
        [Tooltip("Page the plot gives here; handed over at the end if its pickup was missed.")]
        [SerializeField] private string plotPageId = "";

        private IStageClearSource _source;
        private bool _waitingForExit;
        private bool _finished;
        private bool _storyFreeze;

        public void Configure(string stage, PlayerController controller, StoryPanelPlayer storyPlayer, StageMenus stageMenus,
            StorySequenceDef openingSequence, StorySequenceDef closingSequence, MonoBehaviour fight, string[] characters)
        {
            stageId = stage;
            player = controller;
            story = storyPlayer;
            menus = stageMenus;
            opening = openingSequence;
            closing = closingSequence;
            lastFight = fight;
            charactersMet = characters ?? System.Array.Empty<string>();
        }

        /// <summary>For a last fight that leaves rewards on the ground.</summary>
        public void EndPastFight(float x, string pageId)
        {
            exitX = x;
            plotPageId = pageId;
        }

        /// <summary>The opening plays only when the stage starts from its beginning.</summary>
        public static bool PlaysOpening(SaveData session) =>
            session == null || string.IsNullOrEmpty(session.checkpointId);

        /// <summary>Ends the stage once.</summary>
        public void Finish()
        {
            if (_finished) return;
            _finished = true;
            _waitingForExit = false;
            if (!string.IsNullOrEmpty(plotPageId) && player != null && player.TryGetComponent(out SpecialMoveRunner moves))
            {
                moves.CollectPage(plotPageId);
            }

            foreach (string id in charactersMet) NotebookLog.RecordCharacter(id);
            PlayStory(closing);
            if (menus != null) menus.ShowStageSummary(); // waits for the story
            else GoOn();
        }

        private void OnEnable()
        {
            _source = lastFight as IStageClearSource;
            if (_source != null) _source.OnCleared += HandleFightWon;
            if (menus != null) menus.OnSummaryClosed += GoOn;
            if (story != null) story.OnFinished += EndStory;
        }

        private void OnDisable()
        {
            if (_source != null) _source.OnCleared -= HandleFightWon;
            if (menus != null) menus.OnSummaryClosed -= GoOn;
            if (story != null) story.OnFinished -= EndStory;
            EndStory();
        }

        // Start runs after the loader applied the session, so the checkpoint is known.
        private void Start()
        {
            SaveService service = SaveService.Active;
            if (PlaysOpening(service != null ? service.Session : null)) PlayStory(opening);
        }

        private void HandleFightWon()
        {
            if (exitX > 0f) _waitingForExit = true;
            else Finish();
        }

        private void Update()
        {
            if (_waitingForExit && player != null && player.transform.position.x >= exitX) Finish();
        }

        private void PlayStory(StorySequenceDef sequence)
        {
            if (story == null || sequence == null) return;

            _storyFreeze = true;
            if (player != null)
            {
                player.enabled = false;
                // The release of J never reaches a disabled controller: drop a half-held charge.
                if (player.TryGetComponent(out ComboRunner combo) && combo.IsCharging) combo.CancelCurrentAttack();
                if (player.TryGetComponent(out FighterMotor motor)) motor.SetHorizontalInput(0f);
            }

            Time.timeScale = 0f;
            story.Play(sequence);
        }

        private void LateUpdate()
        {
            // HitStopService restores the time scale when a hit-stop ends: hold the freeze under the panels.
            if (_storyFreeze) Time.timeScale = 0f;
        }

        private void EndStory()
        {
            if (!_storyFreeze) return;
            _storyFreeze = false;
            Time.timeScale = 1f;
            if (player != null) player.enabled = true;
        }

        private void GoOn()
        {
            if (RestVillageFlow.CompleteStage(stageId)) return;
            if (Application.CanStreamedLevelBeLoaded(MenuCatalog.MainMenuScene)) SceneManager.LoadScene(MenuCatalog.MainMenuScene);
        }
    }
}
