using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M6-05: cứu nhóm diêm dân. The workers are saved when the locked section around them is cleared:
    /// +Tâm and +10 max HP, once per save. They have no hurtbox, so no blow can hit them by accident.
    /// </summary>
    public class SaltWorkerRescue : MonoBehaviour
    {
        private const float CoweringScale = 0.6f;

        [SerializeField] private CombatArenaSection arena;
        [SerializeField] private HealthComponent playerHealth;
        [SerializeField] private Transform[] workerVisuals;
        [SerializeField] private SaltWorkerSettings settings = new SaltWorkerSettings();

        private readonly SaltWorkerLedger _ledger = new SaltWorkerLedger();
        private SaveService _service;

        public bool IsRescued => _ledger.IsRescued;

        public void Configure(CombatArenaSection section, HealthComponent health, Transform[] workers)
        {
            arena = section;
            playerHealth = health;
            workerVisuals = workers;
        }

        private void OnEnable()
        {
            if (arena != null) arena.OnCleared += HandleCleared;
            Bind(SaveService.Active);
        }

        private void Start()
        {
            Bind(SaveService.Active);
            // A scene loaded without ApplySession still gets the state of the running session.
            if (_service != null && _service.Session != null) HandleApply(_service.Session);
            else Refresh();
        }

        private void OnDisable()
        {
            if (arena != null) arena.OnCleared -= HandleCleared;
            Bind(null);
        }

        private void Update()
        {
            if (!ReferenceEquals(_service, SaveService.Active)) Bind(SaveService.Active);
        }

        private void HandleCleared()
        {
            if (!_ledger.TryComplete()) return;

            // TODO(thiết kế): the whole group counts as one rescue (+4 Tâm).
            if (TamService.Active != null) TamService.Active.RecordRescueVillager();
            if (playerHealth != null)
            {
                int before = playerHealth.MaxHealth;
                int raised = SaltWorkerLedger.RaiseMaxHealth(before, settings);
                playerHealth.SetMaxHealth(raised, refill: false);
                playerHealth.Heal(raised - before);
            }
            SaveNow();
            Refresh();
        }

        /// <summary>
        /// The arena's own autosave listens to the same event and may run first; without this second write the
        /// rescue would be lost on "Chơi tiếp", which skips the cleared arena.
        /// </summary>
        private void SaveNow()
        {
            SaveData session = _service != null ? _service.Session : null;
            if (session != null) _service.Autosave(session.stageId, session.checkpointId);
        }

        private void Refresh()
        {
            if (workerVisuals != null)
            {
                foreach (Transform worker in workerVisuals)
                {
                    if (worker != null) worker.localScale = new Vector3(1f, IsRescued ? 1f : CoweringScale, 1f);
                }
            }

            // Saved in an earlier visit: no second fight. Never switch off a running section, it holds the camera.
            if (IsRescued && arena != null && !arena.IsActive && !arena.IsCleared) arena.gameObject.SetActive(false);
        }

        private void Bind(SaveService service)
        {
            if (ReferenceEquals(_service, service)) return;
            if (!ReferenceEquals(_service, null))
            {
                _service.OnCapture -= HandleCapture;
                _service.OnApply -= HandleApply;
            }

            _service = service;
            if (ReferenceEquals(_service, null)) return;
            _service.OnCapture += HandleCapture;
            _service.OnApply += HandleApply;
        }

        private void HandleCapture(SaveData data) => _ledger.CaptureInto(data, playerHealth != null ? playerHealth.MaxHealth : 0);

        private void HandleApply(SaveData data)
        {
            _ledger.Reset(data);
            if (playerHealth != null && data.maxHealth > 0 && data.maxHealth != playerHealth.MaxHealth)
            {
                playerHealth.SetMaxHealth(data.maxHealth);
            }
            Refresh();
        }
    }
}
