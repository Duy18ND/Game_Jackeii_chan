using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M1 Locked combat arena supporting EnemyBrain waves (all 5 Lính Bóng variants).
    /// Counts both KOs and Wrestling Surrenders as cleared; resets cleanly on player respawn.
    /// Kept inside Scripts/Enemies/ to stay strictly outside Claude Code's Stage/ lock.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class CombatArenaSection : MonoBehaviour, IStageClearSource, ICheckpointSkip
    {
        [SerializeField] private string sectionLabel = "Đoạn khóa M1 (5 Lính Bóng)";

        [Header("Bounds & Camera")]
        [SerializeField] private StageCameraController cameraController;
        [SerializeField] private float cameraLockX = 46f;
        [SerializeField] private GameObject leftWall;
        [SerializeField] private GameObject rightWall;
        [SerializeField] private Vector2 sectionCheckpoint = new Vector2(36.5f, 0f);

        [Header("M1 Wave (5 Lính Bóng variants)")]
        [SerializeField] private EnemyBrain[] enemies;
        [SerializeField] private Vector2[] enemySpawnPositions;
        [SerializeField] private PlayerController playerReference;
        [SerializeField] private float activationMinX = 36f;

        private bool _activated;
        private bool _cleared;
        private int _remainingCount;
        private PlayerController _trackedPlayer;

        public bool IsActive => _activated && !_cleared;
        public bool IsCleared => _cleared;

        /// <summary>Raised once when the last enemy is down. Save points and story hook in here.</summary>
        public event System.Action OnCleared;

        /// <summary>A checkpoint past the middle of an arena is only saved once its fight is over.</summary>
        public static bool IsBehindCheckpoint(float checkpointX, float arenaCenterX) => checkpointX > arenaCenterX;

        /// <summary>
        /// "Chơi tiếp": an arena behind the checkpoint counts as cleared. Without this every one of them would
        /// start at once, because activation only asks whether Truong is past the trigger.
        /// </summary>
        public void SkipIfBehind(float checkpointX)
        {
            if (!_activated && IsBehindCheckpoint(checkpointX, cameraLockX)) _cleared = true;
        }

        /// <summary>Name shown in the debug status line.</summary>
        public void SetLabel(string label) => sectionLabel = label;

        public void Configure(
            StageCameraController cam,
            float lockX,
            GameObject leftBoundary,
            GameObject rightBoundary,
            Vector2 checkpoint,
            EnemyBrain[] sectionEnemies,
            Vector2[] spawnPositions,
            PlayerController player = null,
            float triggerX = 36f)
        {
            cameraController = cam;
            cameraLockX = lockX;
            leftWall = leftBoundary;
            rightWall = rightBoundary;
            sectionCheckpoint = checkpoint;
            enemies = sectionEnemies;
            enemySpawnPositions = spawnPositions;
            playerReference = player;
            activationMinX = triggerX;
        }

        private void Awake()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
            SetWallsEnabled(false);
            if (enemies != null)
            {
                for (int i = 0; i < enemies.Length; i++)
                {
                    if (enemies[i] != null) enemies[i].gameObject.SetActive(false);
                }
            }
        }

        private void Update()
        {
            if (_activated || _cleared || playerReference == null) return;
            if (playerReference.transform.position.x >= activationMinX)
            {
                ActivateForPlayer(playerReference);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_activated || _cleared) return;
            if (!other.CompareTag("Player")) return;
            ActivateForPlayer(other.GetComponent<PlayerController>());
        }

        private void ActivateForPlayer(PlayerController player)
        {
            _trackedPlayer = player;
            if (_trackedPlayer != null)
            {
                _trackedPlayer.SetRespawnCheckpoint(sectionCheckpoint);
                _trackedPlayer.OnPlayerRespawned += HandlePlayerRespawned;
            }

            StartSection();
        }

        private void OnDestroy()
        {
            if (_trackedPlayer != null)
            {
                _trackedPlayer.OnPlayerRespawned -= HandlePlayerRespawned;
            }
            UnsubscribeEnemies();
        }

        private TamSnapshot _tamAtSectionStart;
        private bool _hasTamSnapshot;

        private void StartSection()
        {
            _activated = true;
            SetWallsEnabled(true);

            if (cameraController != null)
            {
                cameraController.LockBounds(cameraLockX, cameraLockX);
            }

            if (TamService.Active != null)
            {
                _tamAtSectionStart = TamService.Active.CaptureSnapshot();
                _hasTamSnapshot = true;
            }

            SpawnWave();
        }

        private void SpawnWave()
        {
            UnsubscribeEnemies();
            if (EnemyDirector.Active != null) EnemyDirector.Active.ClearAllSlots();
            _remainingCount = 0;

            if (enemies == null) return;
            for (int i = 0; i < enemies.Length; i++)
            {
                EnemyBrain enemy = enemies[i];
                if (enemy == null) continue;

                Vector2 pos = (enemySpawnPositions != null && i < enemySpawnPositions.Length)
                    ? enemySpawnPositions[i]
                    : (Vector2)enemy.transform.position;

                enemy.ResetEnemy(pos);
                enemy.OnEnemyDefeated += HandleEnemyDefeated;
                _remainingCount++;
            }

            M0DebugState.ArenaStatusText = $"{sectionLabel}: còn {_remainingCount} địch";
            M0DebugState.PushFrameLog($"[{sectionLabel}] Khóa camera, sinh {_remainingCount} địch!");
        }

        private void HandleEnemyDefeated(EnemyBrain enemy)
        {
            enemy.OnEnemyDefeated -= HandleEnemyDefeated;
            _remainingCount = Mathf.Max(0, _remainingCount - 1);

            if (_remainingCount <= 0)
            {
                ClearSection();
            }
            else
            {
                M0DebugState.ArenaStatusText = $"{sectionLabel}: còn {_remainingCount} địch";
            }
        }

        private void HandlePlayerRespawned()
        {
            if (_activated && !_cleared)
            {
                // Respawned wave must not grant spare Tâm a second time.
                if (_hasTamSnapshot && TamService.Active != null)
                {
                    TamService.Active.RestoreSnapshot(_tamAtSectionStart);
                }
                SpawnWave();
            }
        }

        private void ClearSection()
        {
            _cleared = true;
            SetWallsEnabled(false);

            if (cameraController != null)
            {
                cameraController.UnlockBounds();
            }

            if (_trackedPlayer != null)
            {
                _trackedPlayer.OnPlayerRespawned -= HandlePlayerRespawned;
            }

            M0DebugState.ArenaStatusText = $"{sectionLabel}: đã sạch địch, mở đường!";
            M0DebugState.PushFrameLog($"[{sectionLabel}] Sạch địch -> Mở tường & mở khóa camera!");
            OnCleared?.Invoke();
        }

        private void SetWallsEnabled(bool enabledState)
        {
            if (leftWall != null) leftWall.SetActive(enabledState);
            if (rightWall != null) rightWall.SetActive(enabledState);
        }

        private void UnsubscribeEnemies()
        {
            if (enemies == null) return;
            for (int i = 0; i < enemies.Length; i++)
            {
                if (enemies[i] != null)
                {
                    enemies[i].OnEnemyDefeated -= HandleEnemyDefeated;
                }
            }
        }
    }
}
