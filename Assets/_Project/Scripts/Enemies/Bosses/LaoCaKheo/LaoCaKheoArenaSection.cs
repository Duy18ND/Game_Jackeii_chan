using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// The locked arena of Lão Cà Kheo (SPEC_M2 §1.4). Locks camera and walls, holds the stage tide still, shows its own
    /// water in phase 2, rolls Tâm back when Truong dies and leaves a gậy tre behind.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class LaoCaKheoArenaSection : MonoBehaviour, ITidePauser, IStageClearSource, ICheckpointSkip
    {
        [SerializeField] private string sectionLabel = "Trùm: Lão Cà Kheo";

        [Header("Bounds & Camera")]
        [SerializeField] private StageCameraController cameraController;
        [SerializeField] private float centerX;
        [SerializeField] private float activationMinX;
        [SerializeField] private Vector2 checkpoint;
        [SerializeField] private BoxCollider2D leftWall;
        [SerializeField] private BoxCollider2D rightWall;

        [Header("Fight")]
        [SerializeField] private PlayerController player;
        [SerializeField] private LaoCaKheoBrain boss;
        [SerializeField] private Vector2 bossSpawn;
        [SerializeField] private BossHealthBarUI healthBar;
        [SerializeField] private TideWater water;
        [Tooltip("Left on the ground after the fight (gay_tre).")]
        [SerializeField] private WeaponDef dropWeapon;
        [SerializeField] private Sprite dropSprite;

        private readonly PlayerControlLock _controlLock = new PlayerControlLock();
        private TamSnapshot _tamAtStart;
        private bool _hasTamSnapshot;
        private bool _needsIdleSetup;
        private bool _clearReportPending;
        private float _clearReportTimer;
        private float _waterLevel;

        public bool IsActive { get; private set; }
        public bool IsCleared { get; private set; }
        /// <summary>After the fight: true when he was thrown and spared, false when knocked out.</summary>
        public bool WasSpared { get; private set; }
        public bool PausesTide => IsActive;

        /// <summary>Raised once after the fight, in the frame Truong's controls are free for a story sequence.</summary>
        public event Action OnCleared;

        public void SkipIfBehind(float checkpointX)
        {
            if (!IsActive && CombatArenaSection.IsBehindCheckpoint(checkpointX, centerX)) IsCleared = true;
        }

        public void Configure(StageCameraController cam, float arenaCenterX, float triggerX, Vector2 respawnPoint,
            BoxCollider2D leftBoundary, BoxCollider2D rightBoundary, PlayerController playerRef, LaoCaKheoBrain bossBrain,
            Vector2 bossSpawnPosition, BossHealthBarUI bar, TideWater arenaWater, WeaponDef weapon, Sprite pickupSprite)
        {
            cameraController = cam;
            centerX = arenaCenterX;
            activationMinX = triggerX;
            checkpoint = respawnPoint;
            leftWall = leftBoundary;
            rightWall = rightBoundary;
            player = playerRef;
            boss = bossBrain;
            bossSpawn = bossSpawnPosition;
            healthBar = bar;
            water = arenaWater;
            dropWeapon = weapon;
            dropSprite = pickupSprite;
        }

        private void Awake()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
            SetUpIdle();
        }

        private void OnEnable()
        {
            if (boss != null) boss.OnDefeated += HandleBossDefeated;
        }

        private void OnDisable()
        {
            if (boss != null) boss.OnDefeated -= HandleBossDefeated;
            _controlLock.Release(); // a pending OnCleared is still raised if the section is enabled again

            if (!IsActive) return;
            // Left mid-fight: the next entry starts it over.
            IsActive = false;
            OpenArena();
            if (boss != null) boss.StopFight();
            _needsIdleSetup = true; // children cannot be deactivated from here
        }

        private void Update()
        {
            if (_needsIdleSetup) SetUpIdle();
            TickWater();
            // Phase 1 never costs him HP, so the "wounded boss" music rule would leave it silent.
            if (IsActive && MusicPlayer.Active != null) MusicPlayer.Active.Request(this, MusicId.Boss);

            if (_clearReportPending)
            {
                _clearReportTimer -= Time.deltaTime;
                if (_clearReportTimer <= 0f) ReportCleared();
                return;
            }

            if (!IsActive && !IsCleared && player != null && player.transform.position.x >= activationMinX) StartFight();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Trigger messages also reach disabled components.
            if (!isActiveAndEnabled || IsActive || IsCleared || player == null) return;
            if (other.gameObject == player.gameObject) StartFight();
        }

        private void SetUpIdle()
        {
            _needsIdleSetup = false;
            SetWalls(false);
            if (healthBar != null) healthBar.enabled = false;
            if (boss != null) boss.gameObject.SetActive(false);
        }

        private void StartFight()
        {
            if (boss == null) return;
            if (_needsIdleSetup) SetUpIdle();

            IsActive = true;
            player.SetRespawnCheckpoint(checkpoint);
            player.OnPlayerRespawned += HandlePlayerRespawned;
            SetWalls(true);
            if (cameraController != null) cameraController.LockBounds(centerX, centerX);
            if (healthBar != null) healthBar.enabled = true;

            _hasTamSnapshot = TamService.Active != null;
            if (_hasTamSnapshot) _tamAtStart = TamService.Active.CaptureSnapshot();

            boss.gameObject.SetActive(true);
            boss.BeginFight(bossSpawn);
            M0DebugState.ArenaStatusText = sectionLabel;
        }

        private void HandlePlayerRespawned()
        {
            if (!IsActive) return;
            if (_hasTamSnapshot && TamService.Active != null) TamService.Active.RestoreSnapshot(_tamAtStart);
            boss.RestartCurrentPhase(bossSpawn);
        }

        private void HandleBossDefeated(bool spared)
        {
            if (!IsActive) return;
            IsActive = false;
            IsCleared = true;
            WasSpared = spared;
            OpenArena();
            if (dropWeapon != null)
            {
                WeaponPickup2D.Spawn(dropWeapon, dropWeapon.maxDurability, boss.transform.position, dropSprite);
            }
            M0DebugState.ArenaStatusText = $"{sectionLabel}: đã thắng, mở đường!";

            if (!spared)
            {
                ReportCleared();
                return;
            }
            _controlLock.Lock(player);
            _clearReportPending = true;
            _clearReportTimer = boss.Config.kneelControlLockSeconds;
        }

        private void ReportCleared()
        {
            _clearReportPending = false;
            _controlLock.Release();
            OnCleared?.Invoke();
        }

        /// <summary>The tide of phase 2: rises with his loss of balance and falls when he stands again or loses.</summary>
        private void TickWater()
        {
            if (water == null || boss == null || boss.Config == null) return;
            float target = IsActive && boss.IsOffBalance ? 1f : 0f;
            _waterLevel = Mathf.MoveTowards(_waterLevel, target, Time.deltaTime / boss.Config.arenaWaterSeconds);
            water.SetSurface(transform.position.y + _waterLevel * boss.Config.arenaWaterDepth);
        }

        /// <summary>Undoes everything the fight locked, except Truong's controls.</summary>
        private void OpenArena()
        {
            SetWalls(false);
            if (cameraController != null) cameraController.UnlockBounds();
            if (healthBar != null) healthBar.enabled = false;
            if (MusicPlayer.Active != null) MusicPlayer.Active.Release(this);
            if (player != null) player.OnPlayerRespawned -= HandlePlayerRespawned;
        }

        private void SetWalls(bool solid)
        {
            // Colliders, not GameObjects: this also runs while the section itself is being deactivated.
            if (leftWall != null) leftWall.enabled = solid;
            if (rightWall != null) rightWall.enabled = solid;
        }
    }
}
