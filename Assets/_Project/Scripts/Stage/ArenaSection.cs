using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M0 Step 9: Locked combat arena section.
    /// Locks camera, raises invisible left/right walls, activates 3 simple enemies, and unlocks when cleared.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class ArenaSection : MonoBehaviour
    {
        [Header("Bounds & Camera")]
        [SerializeField] private StageCameraController cameraController;
        [SerializeField] private float cameraLockX = 46f;
        [SerializeField] private GameObject leftWall;
        [SerializeField] private GameObject rightWall;
        [SerializeField] private Vector2 sectionCheckpoint = new Vector2(36f, 0f);

        [Header("Enemies (3 simple enemies for M0)")]
        [SerializeField] private SimpleEnemy[] enemies;
        [SerializeField] private Vector2[] enemySpawnPositions;
        [SerializeField] private PlayerController playerReference;
        [SerializeField] private float activationMinX = 36f;

        private bool _activated;
        private bool _cleared;
        private int _aliveCount;
        private PlayerController _trackedPlayer;

        public bool IsActive => _activated && !_cleared;
        public bool IsCleared => _cleared;

        public void Configure(
            StageCameraController cam,
            float lockX,
            GameObject leftBoundary,
            GameObject rightBoundary,
            Vector2 checkpoint,
            SimpleEnemy[] sectionEnemies,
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
                    if (enemies[i] != null)
                    {
                        enemies[i].gameObject.SetActive(false);
                    }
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

        private void StartSection()
        {
            _activated = true;
            SetWallsEnabled(true);

            if (cameraController != null)
            {
                cameraController.LockBounds(cameraLockX, cameraLockX);
            }

            SpawnWave();
        }

        private void SpawnWave()
        {
            UnsubscribeEnemies();
            _aliveCount = 0;

            if (enemies == null) return;
            for (int i = 0; i < enemies.Length; i++)
            {
                SimpleEnemy enemy = enemies[i];
                if (enemy == null) continue;

                Vector2 pos = (enemySpawnPositions != null && i < enemySpawnPositions.Length)
                    ? enemySpawnPositions[i]
                    : (Vector2)enemy.transform.position;

                enemy.ResetEnemy(pos);
                enemy.OnEnemyDied += HandleEnemyDied;
                _aliveCount++;
            }

            M0DebugState.ArenaStatusText = $"Đoạn khóa: còn {_aliveCount} địch";
            M0DebugState.PushFrameLog($"[Đoạn khóa] Khóa camera, sinh {_aliveCount} địch!");
        }

        private void HandleEnemyDied(SimpleEnemy enemy)
        {
            enemy.OnEnemyDied -= HandleEnemyDied;
            _aliveCount = Mathf.Max(0, _aliveCount - 1);

            if (_aliveCount <= 0)
            {
                ClearSection();
            }
            else
            {
                M0DebugState.ArenaStatusText = $"Đoạn khóa: còn {_aliveCount} địch";
            }
        }

        private void HandlePlayerRespawned()
        {
            if (_activated && !_cleared)
            {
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

            M0DebugState.ArenaStatusText = "Đoạn khóa: Đã sạch địch — mở đường!";
            M0DebugState.PushFrameLog("[Đoạn khóa] Sạch địch -> Mở tường & mở khóa camera!");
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
                    enemies[i].OnEnemyDied -= HandleEnemyDied;
                }
            }
        }
    }
}
