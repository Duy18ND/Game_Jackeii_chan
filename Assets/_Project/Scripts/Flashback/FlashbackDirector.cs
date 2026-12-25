using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Runs the flashback (docs/04 §4): HT-a panels, free play until page, trial and mock fight are done, then the
    /// HT-d panels where the grandfather finds her. OnFlashbackFinished is the hook for the scene change.
    /// </summary>
    public class FlashbackDirector : MonoBehaviour, IStageClearSource
    {
        [SerializeField] private FlashbackConfig config;
        [SerializeField] private PlayerController player;
        [SerializeField] private StoryPanelPlayer storyPlayer;
        [Tooltip("HT-a: Lam asks to be taught, her grandfather shakes his head.")]
        [SerializeField] private StorySequenceDef refusedSequence;
        [Tooltip("HT-d: he finds her at the pond.")]
        [SerializeField] private StorySequenceDef caughtSequence;
        [SerializeField] private FlashbackActivity[] activities;

        private readonly FlashbackProgress _progress = new FlashbackProgress();
        private readonly PlayerControlLock _controlLock = new PlayerControlLock();
        private Action _afterSequence;
        private float _caughtTimer;
        private bool _ending;

        /// <summary>Raised once, in the frame Lam's controls come back after the last panel.</summary>
        public event Action OnFlashbackFinished;

        event Action IStageClearSource.OnCleared
        {
            add => OnFlashbackFinished += value;
            remove => OnFlashbackFinished -= value;
        }

        /// <summary>Replaces the placeholder panels; an empty argument keeps the current one.</summary>
        public void SetSequences(StorySequenceDef refused, StorySequenceDef caught)
        {
            if (refused != null) refusedSequence = refused;
            if (caught != null) caughtSequence = caught;
        }

        public void Configure(FlashbackConfig flashbackConfig, PlayerController lam, StoryPanelPlayer panels,
            StorySequenceDef refused, StorySequenceDef caught, FlashbackActivity[] parts)
        {
            config = flashbackConfig;
            player = lam;
            storyPlayer = panels;
            refusedSequence = refused;
            caughtSequence = caught;
            activities = parts;
        }

        private void OnEnable()
        {
            foreach (FlashbackActivity activity in activities) activity.OnPlayed += HandlePlayed;
            if (storyPlayer != null) storyPlayer.OnFinished += HandleSequenceFinished;
        }

        private void OnDisable()
        {
            foreach (FlashbackActivity activity in activities)
            {
                if (activity != null) activity.OnPlayed -= HandlePlayed;
            }
            if (storyPlayer != null) storyPlayer.OnFinished -= HandleSequenceFinished;
            _controlLock.Release();
        }

        private void Start()
        {
            _caughtTimer = config.caughtDelaySeconds;
            PlaySequence(refusedSequence, ShowObjective);
        }

        private void Update()
        {
            if (_ending || !_progress.IsComplete || AnyActivityRunning()) return;
            _caughtTimer -= Time.deltaTime;
            if (_caughtTimer > 0f) return;

            _ending = true;
            PlaySequence(caughtSequence, () => OnFlashbackFinished?.Invoke());
        }

        private void HandlePlayed(FlashbackStep step)
        {
            _progress.Complete(step);
            ShowObjective();
        }

        private void ShowObjective() => M0DebugState.ArenaStatusText = FlashbackText.Objective(_progress.Next);

        private bool AnyActivityRunning()
        {
            foreach (FlashbackActivity activity in activities)
            {
                if (activity.IsRunning) return true;
            }
            return false;
        }

        private void PlaySequence(StorySequenceDef sequence, Action next)
        {
            _afterSequence = next;
            if (storyPlayer == null)
            {
                HandleSequenceFinished();
                return;
            }

            _controlLock.Lock(player);
            storyPlayer.Play(sequence); // an empty sequence finishes at once
        }

        private void HandleSequenceFinished()
        {
            _controlLock.Release();
            Action next = _afterSequence;
            _afterSequence = null;
            next?.Invoke();
        }
    }
}
