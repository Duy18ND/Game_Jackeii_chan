using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M2-03: watches the boss HealthComponent and raises an event when a new phase starts.
    /// Phases only move forward; ResetEncounter() restarts them.
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public class BossPhaseController : MonoBehaviour
    {
        [SerializeField] private BossDef def;

        private HealthComponent _health;

        public BossDef Def => def;
        public HealthComponent Health => _health;
        public int PhaseIndex { get; private set; }

        /// <summary>Args: new phase index, phase data.</summary>
        public event Action<int, BossPhase> OnPhaseChanged;

        public void Configure(BossDef bossDef)
        {
            def = bossDef;
            PhaseIndex = 0;
            ApplyMaxHealth();
        }

        private void Awake()
        {
            _health = GetComponent<HealthComponent>();
            ApplyMaxHealth(); // either Awake order works: HealthComponent.Awake also fills HP from the new max
        }

        private void ApplyMaxHealth()
        {
            if (_health == null) _health = GetComponent<HealthComponent>();
            if (_health != null && def != null && def.maxHealth > 0) _health.SetMaxHealth(def.maxHealth);
        }

        private void OnEnable()
        {
            if (_health != null) _health.OnHealthChanged += HandleHealthChanged;
        }

        private void OnDisable()
        {
            if (_health != null) _health.OnHealthChanged -= HandleHealthChanged;
        }

        /// <summary>Back to phase 0 with full HP. TODO(thiết kế): GDD §9 restarts at the current phase after death.</summary>
        public void ResetEncounter()
        {
            PhaseIndex = 0;
            if (_health != null) _health.HealFull();
            // Listeners still hold the last phase's behaviour: tell them the fight starts over.
            if (def != null && def.phases != null && def.phases.Length > 0) OnPhaseChanged?.Invoke(0, def.phases[0]);
        }

        private void HandleHealthChanged(int current, int max)
        {
            if (def == null || current <= 0) return;

            int index = BossPhaseCalculator.GetPhaseIndex(current, max, def.phases);
            if (index <= PhaseIndex) return;

            PhaseIndex = index;
            M0DebugState.PushFrameLog($"[Trùm] {def.displayName}: {def.phases[index].phaseName}");
            OnPhaseChanged?.Invoke(index, def.phases[index]);
        }
    }
}
