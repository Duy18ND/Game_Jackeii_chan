using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M5-03: the fight on two boats in the middle of the river. Same duties as BossArenaSection: locks camera and
    /// walls, shows the HP bar, rolls Tâm back and restarts the phase when Truong dies, drops the rewards afterwards.
    /// </summary>
    public class ThuyXaArenaSection : MonoBehaviour, IStageClearSource
    {
        [SerializeField] private string sectionLabel = "Trùm: Thủy Xà";

        [Header("Bounds & Camera")]
        [SerializeField] private StageCameraController cameraController;
        [SerializeField] private float centerX;
        [SerializeField] private BoxCollider2D leftWall;
        [SerializeField] private BoxCollider2D rightWall;

        [Header("Fight")]
        [SerializeField] private PlayerController player;
        [SerializeField] private ThuyXaBrain boss;
        [SerializeField] private BoatRow2D water;
        [SerializeField] private RockingBoat2D truongBoat;
        [SerializeField] private RockingBoat2D bossBoat;
        [SerializeField] private float bossHomeX;
        [SerializeField] private BossHealthBarUI healthBar;

        [Header("Rewards (only after the fight)")]
        [SerializeField] private PagePickup2D page;
        [SerializeField] private WeaponDef chainWeapon;
        [SerializeField] private Sprite chainSprite;

        private readonly PlayerControlLock _controlLock = new PlayerControlLock();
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
        /// boss kneels.
        /// </summary>
        public event Action OnCleared;

        public void Configure(StageCameraController cam, float arenaCenterX, BoxCollider2D leftBoundary, BoxCollider2D rightBoundary,
            PlayerController playerRef, ThuyXaBrain bossBrain, BoatRow2D boatWater, RockingBoat2D boatOfTruong,
            RockingBoat2D boatOfBoss, float bossStartX, BossHealthBarUI bar, PagePickup2D pageReward, WeaponDef xich, Sprite pickupSprite)
        {
            cameraController = cam;
            centerX = arenaCenterX;
            leftWall = leftBoundary;
            rightWall = rightBoundary;
            player = playerRef;
            boss = bossBrain;
            water = boatWater;
            truongBoat = boatOfTruong;
            bossBoat = boatOfBoss;
            bossHomeX = bossStartX;
            healthBar = bar;
            page = pageReward;
            chainWeapon = xich;
            chainSprite = pickupSprite;
        }

        private void Awake()
        {
            if (player == null || boss == null || water == null || truongBoat == null || bossBoat == null)
            {
                Debug.LogError("[ThuyXaArenaSection] Missing player, boss or boats; run M5BossBuilder again", this);
                enabled = false;
                return;
            }
            if (page != null) page.gameObject.SetActive(false);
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

            if (!_active && !_cleared && IsTruongOnHisBoat()) StartFight();
        }

        private bool IsTruongOnHisBoat()
        {
            Vector3 position = player.transform.position;
            return position.x >= truongBoat.MinX + 1f && position.x <= bossBoat.MaxX && position.y >= truongBoat.DeckY - 0.2f;
        }

        private void SetUpIdle()
        {
            _needsIdleSetup = false;
            SetWalls(false);
            if (healthBar != null) healthBar.enabled = false;
            boss.gameObject.SetActive(false);
        }

        private void StartFight()
        {
            _active = true;
            player.SetRespawnCheckpoint(new Vector2(truongBoat.CenterX, truongBoat.DeckY));
            player.OnPlayerRespawned += HandlePlayerRespawned;
            SetWalls(true);
            if (cameraController != null) cameraController.LockBounds(centerX, centerX);
            if (healthBar != null) healthBar.enabled = true;
            // TODO(thiết kế): during the fight the water always gives Truong back to his own boat, never to the boss's.
            bossBoat.AcceptsSwimmers = false;

            _hasTamSnapshot = TamService.Active != null;
            if (_hasTamSnapshot) _tamAtStart = TamService.Active.CaptureSnapshot();

            boss.gameObject.SetActive(true);
            boss.BeginFight(bossHomeX);
            M0DebugState.ArenaStatusText = sectionLabel;
        }

        private void HandlePlayerRespawned()
        {
            if (!_active) return;
            if (_hasTamSnapshot && TamService.Active != null) TamService.Active.RestoreSnapshot(_tamAtStart);
            water.ResetTilt();
            boss.RestartCurrentPhase(bossHomeX);
        }

        private void HandleBossDefeated(bool spared)
        {
            if (!_active) return;
            _active = false;
            _cleared = true;
            WasSpared = spared;

            if (GrappleSystem.Active != null && GrappleSystem.Active.IsGrappling) GrappleSystem.Active.CancelGrapple(staggerEnemy: false);
            OpenArena();
            DropRewards();
            bossBoat.DriftTo(bossBoat.CenterX - boss.Config.boatDriftDistance, boss.Config.boatDriftSeconds);
            M0DebugState.ArenaStatusText = $"{sectionLabel}: đã thắng, mở đường!";

            if (!spared)
            {
                ReportCleared();
                return;
            }

            // TODO(thiết kế): as for Gã Đầu Lĩnh, controls come back after a short time until a story scene uses OnCleared.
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
            if (bossBoat != null) bossBoat.AcceptsSwimmers = true;
        }

        private void DropRewards()
        {
            if (page != null) page.gameObject.SetActive(true);
            if (chainWeapon == null) return;
            // TODO(thiết kế): as with the côn of Gã Đầu Lĩnh, the xích only lies there once the fight is over (SPEC_M2 Q3).
            float x = Mathf.Clamp(boss.transform.position.x, truongBoat.MinX + 1f, truongBoat.MaxX - 1f);
            WeaponPickup2D.Spawn(chainWeapon, chainWeapon.maxDurability, new Vector2(x, truongBoat.DeckY), chainSprite);
        }

        private void SetWalls(bool solid)
        {
            if (leftWall != null) leftWall.enabled = solid;
            if (rightWall != null) rightWall.enabled = solid;
        }
    }
}
