using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// SPEC_M2 §1.4: the locked arena of Gã Đầu Lĩnh. Locks camera and walls, shows the HP bar, rolls Tâm back and
    /// restarts the current phase when Truong dies, and reports the end of the fight through OnCleared.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(BossMinionSquad))]
    public class BossArenaSection : MonoBehaviour, IStageClearSource
    {
        [SerializeField] private string sectionLabel = "Trùm: Gã Đầu Lĩnh";

        [Header("Bounds & Camera")]
        [SerializeField] private StageCameraController cameraController;
        [SerializeField] private float centerX;
        [SerializeField] private float activationMinX;
        [SerializeField] private Vector2 checkpoint;
        [SerializeField] private BoxCollider2D leftWall;
        [SerializeField] private BoxCollider2D rightWall;

        [Header("Fight")]
        [SerializeField] private PlayerController player;
        [SerializeField] private GaDauLinhBrain boss;
        [SerializeField] private Vector2 bossSpawn;
        [SerializeField] private BossHealthBarUI healthBar;
        [Tooltip("Left on the ground after the fight (con).")]
        [SerializeField] private WeaponDef staffWeapon;
        [SerializeField] private Sprite staffSprite;

        private readonly PlayerControlLock _controlLock = new PlayerControlLock();
        private BossMinionSquad _squad;
        private TamSnapshot _tamAtStart;
        private bool _hasTamSnapshot;
        private bool _active;
        private bool _cleared;
        private bool _needsIdleSetup;
        private bool _clearReportPending;
        private float _clearReportTimer;

        public bool IsActive => _active;
        public bool IsCleared => _cleared;
        /// <summary>After the fight: true when he was thrown and spared, false when knocked out.</summary>
        public bool WasSpared { get; private set; }

        /// <summary>
        /// Raised once after the fight: at once on a knock-out, or in the frame Truong's controls come back when the
        /// boss kneels, so a story sequence can take them over with no gap.
        /// </summary>
        public event Action OnCleared;

        public void Configure(StageCameraController cam, float arenaCenterX, float triggerX, Vector2 respawnPoint,
            BoxCollider2D leftBoundary, BoxCollider2D rightBoundary, PlayerController playerRef, GaDauLinhBrain bossBrain,
            Vector2 bossSpawnPosition, BossHealthBarUI bar, WeaponDef staff, Sprite pickupSprite)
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
            staffWeapon = staff;
            staffSprite = pickupSprite;
        }

        private void Awake()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
            _squad = GetComponent<BossMinionSquad>();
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

            if (!_active) return;
            // Left mid-fight: the next entry starts it over.
            _active = false;
            OpenArena();
            if (boss != null) boss.StopFight();
            _needsIdleSetup = true; // children cannot be deactivated from here
        }

        private void Update()
        {
            if (_needsIdleSetup) SetUpIdle();

            if (_clearReportPending)
            {
                _clearReportTimer -= Time.deltaTime;
                if (_clearReportTimer <= 0f) ReportCleared();
                return;
            }

            if (!_active && !_cleared && player != null && player.transform.position.x >= activationMinX) StartFight();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Trigger messages also reach disabled components.
            if (!isActiveAndEnabled || _active || _cleared || player == null) return;
            if (other.gameObject == player.gameObject) StartFight();
        }

        private void SetUpIdle()
        {
            _needsIdleSetup = false;
            SetWalls(false);
            if (healthBar != null) healthBar.enabled = false;
            if (_squad != null) _squad.RemoveAll();
            if (boss != null) boss.gameObject.SetActive(false);
        }

        private void StartFight()
        {
            if (boss == null) return;
            if (_needsIdleSetup) SetUpIdle();

            _active = true;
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
            if (!_active) return;
            if (_hasTamSnapshot && TamService.Active != null) TamService.Active.RestoreSnapshot(_tamAtStart);
            _squad.RemoveAll();
            if (EnemyDirector.Active != null) EnemyDirector.Active.ClearAllSlots();
            boss.RestartCurrentPhase(bossSpawn);
        }

        private void HandleBossDefeated(bool spared)
        {
            if (!_active) return;
            _active = false;
            _cleared = true;
            WasSpared = spared;

            // Knocked out by a thrown weapon while Truong was wrestling a minion.
            if (GrappleSystem.Active != null && GrappleSystem.Active.IsGrappling) GrappleSystem.Active.CancelGrapple(staggerEnemy: false);
            _squad.FleeAll(centerX);
            OpenArena();
            DropStaff();
            M0DebugState.ArenaStatusText = $"{sectionLabel}: đã thắng, mở đường!";

            if (!spared)
            {
                ReportCleared();
                return;
            }

            // TODO(thiết kế): the spec locks the controls until the scene changes; until story 1.4 is hooked to
            // OnCleared they come back after a short time and he stays on his knees, out of reach of every hit.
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

        /// <summary>Undoes everything the fight locked, except Truong's controls.</summary>
        private void OpenArena()
        {
            SetWalls(false);
            if (cameraController != null) cameraController.UnlockBounds();
            if (healthBar != null) healthBar.enabled = false;
            if (player != null) player.OnPlayerRespawned -= HandlePlayerRespawned;
        }

        private void DropStaff()
        {
            if (staffWeapon == null) return;
            WeaponPickup2D.Spawn(staffWeapon, staffWeapon.maxDurability, boss.transform.position, staffSprite);
        }

        private void SetWalls(bool solid)
        {
            // Colliders, not GameObjects: this also runs while the section itself is being deactivated.
            if (leftWall != null) leftWall.enabled = solid;
            if (rightWall != null) rightWall.enabled = solid;
        }
    }
}
