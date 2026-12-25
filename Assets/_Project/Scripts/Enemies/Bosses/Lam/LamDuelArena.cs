using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// The locked arena of the duel. Locks camera and walls and keeps Truong's weapon sheathed. Truong out of HP: same
    /// phase again. Truong thrown: the whole duel again. Lam thrown: OnCleared, the end of the first release.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class LamDuelArena : MonoBehaviour, IStageClearSource, ITidePauser
    {
        [SerializeField] private string sectionLabel = "Đấu với Lam";

        [Header("Bounds & Camera")]
        [SerializeField] private StageCameraController cameraController;
        [SerializeField] private float centerX;
        [SerializeField] private Vector2 checkpoint;
        [SerializeField] private BoxCollider2D leftWall;
        [SerializeField] private BoxCollider2D rightWall;

        [Header("Duel")]
        [SerializeField] private PlayerController player;
        [SerializeField] private LamBossBrain lam;
        [SerializeField] private Vector2 lamSpawn;
        [SerializeField] private LamStanceBarUI stanceBar;

        private readonly PlayerControlLock _controlLock = new PlayerControlLock();
        private float _timer;
        private bool _restartPending;
        private bool _clearReportPending;
        private bool _needsIdleSetup;

        public bool IsActive { get; private set; }
        public bool PausesTide => IsActive;
        public bool IsCleared { get; private set; }

        /// <summary>
        /// Raised once after Truong throws Lam, in the frame his controls come back, so the closing panels
        /// (ke_sau_man3) can take them over with no gap. The first release ends here.
        /// </summary>
        public event Action OnCleared;

        public void Configure(StageCameraController cam, float arenaCenterX, Vector2 respawnPoint, BoxCollider2D leftBoundary,
            BoxCollider2D rightBoundary, PlayerController truong, LamBossBrain lamBrain, Vector2 lamPosition, LamStanceBarUI bar)
        {
            cameraController = cam;
            centerX = arenaCenterX;
            checkpoint = respawnPoint;
            leftWall = leftBoundary;
            rightWall = rightBoundary;
            player = truong;
            lam = lamBrain;
            lamSpawn = lamPosition;
            stanceBar = bar;
        }

        private void Awake()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
            SetUpIdle();
        }

        private void OnEnable()
        {
            if (lam == null) return;
            lam.OnThrown += HandleLamThrown;
            lam.OnTruongThrown += HandleTruongThrown;
        }

        private void OnDisable()
        {
            if (lam != null)
            {
                lam.OnThrown -= HandleLamThrown;
                lam.OnTruongThrown -= HandleTruongThrown;
            }
            _controlLock.Release(); // a pending OnCleared is still raised if the arena is enabled again
            _restartPending = false;

            if (!IsActive) return;
            // Left mid-fight: the next entry starts it over.
            IsActive = false;
            OpenArena();
            if (lam != null) lam.StopFight();
            _needsIdleSetup = true; // children cannot be deactivated from here
        }

        private void Update()
        {
            if (_needsIdleSetup) SetUpIdle();
            // Her HP is refilled after every hit, so the "wounded boss" music rule never applies to her.
            if (IsActive && MusicPlayer.Active != null) MusicPlayer.Active.Request(this, MusicId.Boss);
            if (!_restartPending && !_clearReportPending) return;

            _timer -= Time.deltaTime;
            if (_timer > 0f) return;

            M0DebugState.LastAttackSummary = _restartPending ? "Bị Lam quật ngửa: đấu lại từ đầu" : "Quật ngửa Lam!";
            _controlLock.Release();
            if (_restartPending) player.RestartAtCheckpoint(); // comes back through HandlePlayerRespawned
            else ReportCleared();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Trigger messages also reach disabled components.
            if (!isActiveAndEnabled || IsActive || IsCleared || player == null || lam == null) return;
            if (other.gameObject == player.gameObject) StartDuel();
        }

        private void SetUpIdle()
        {
            _needsIdleSetup = false;
            SetWalls(false);
            if (stanceBar != null) stanceBar.enabled = false;
            if (lam != null) lam.gameObject.SetActive(false);
        }

        private void StartDuel()
        {
            if (_needsIdleSetup) SetUpIdle();
            lam.gameObject.SetActive(true);
            if (!lam.isActiveAndEnabled) return; // she switched herself off over missing data: lock nothing

            IsActive = true;
            player.SetRespawnCheckpoint(checkpoint);
            player.OnPlayerRespawned += HandlePlayerRespawned;
            SetWalls(true);
            SetWeaponLocked(true);
            if (cameraController != null) cameraController.LockBounds(centerX, centerX);
            if (stanceBar != null) stanceBar.enabled = true;

            lam.BeginFight(lamSpawn);
            M0DebugState.ArenaStatusText = sectionLabel;
        }

        private void HandlePlayerRespawned()
        {
            if (!IsActive) return;
            if (_restartPending || lam.TruongDiedInThrow) lam.BeginFight(lamSpawn);
            else lam.RestartCurrentPhase(lamSpawn);
            _restartPending = false;
        }

        private void HandleTruongThrown()
        {
            if (!IsActive) return;
            _restartPending = true;
            _timer = lam.Config.restartDelaySeconds;
            _controlLock.Lock(player);
        }

        private void HandleLamThrown()
        {
            if (!IsActive) return;
            IsActive = false;
            IsCleared = true;
            OpenArena();
            _controlLock.Lock(player);
            _clearReportPending = true;
            _timer = lam.Config.endLockSeconds;
        }

        private void ReportCleared()
        {
            _clearReportPending = false;
            lam.GetUp();
            M0DebugState.ArenaStatusText = $"{sectionLabel}: đã quật ngửa Lam";
            OnCleared?.Invoke();
        }

        /// <summary>Undoes everything the duel locked, except Truong's controls.</summary>
        private void OpenArena()
        {
            SetWalls(false);
            SetWeaponLocked(false);
            if (cameraController != null) cameraController.UnlockBounds();
            if (stanceBar != null) stanceBar.enabled = false;
            if (MusicPlayer.Active != null) MusicPlayer.Active.Release(this);
            if (player != null) player.OnPlayerRespawned -= HandlePlayerRespawned;
        }

        private void SetWeaponLocked(bool locked)
        {
            if (player != null && player.TryGetComponent(out WeaponHolder weapon)) weapon.SetDrawLocked(locked);
        }

        private void SetWalls(bool solid)
        {
            // Colliders, not GameObjects: this also runs while the arena itself is being deactivated.
            if (leftWall != null) leftWall.enabled = solid;
            if (rightWall != null) rightWall.enabled = solid;
        }
    }
}
