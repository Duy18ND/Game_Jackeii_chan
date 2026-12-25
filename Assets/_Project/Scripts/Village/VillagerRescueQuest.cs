using System;
using System.Collections.Generic;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M3-04: cứu 2 dân làng. The guards belong to a CombatArenaSection; a villager is freed when
    /// their own guards are down, and the max HP bonus comes once when all are saved.
    /// </summary>
    public class VillagerRescueQuest : MonoBehaviour
    {
        [SerializeField] private VillageConfig config;
        [SerializeField] private HostageGroup[] groups;
        [SerializeField] private CombatArenaSection arena;
        [SerializeField] private PlayerController player;
        [SerializeField] private VillageProgress progress;

        private readonly List<KeyValuePair<EnemyBrain, Action<EnemyBrain>>> _subscriptions =
            new List<KeyValuePair<EnemyBrain, Action<EnemyBrain>>>();
        private readonly VillageSettings _defaults = new VillageSettings();
        private RescueState _state;

        private VillageSettings Settings => config != null ? config.settings : _defaults;

        public void Configure(VillageConfig villageConfig, HostageGroup[] hostages, CombatArenaSection section,
            PlayerController playerRef, VillageProgress villageProgress)
        {
            config = villageConfig;
            groups = hostages;
            arena = section;
            player = playerRef;
            progress = villageProgress;
        }

        private void OnEnable()
        {
            var counts = new int[groups.Length];
            for (int i = 0; i < groups.Length; i++) counts[i] = groups[i].guards.Length;
            _state = new RescueState(counts);

            for (int i = 0; i < groups.Length; i++)
            {
                int index = i;
                foreach (EnemyBrain guard in groups[i].guards)
                {
                    Action<EnemyBrain> handler = _ => HandleGuardDefeated(index);
                    guard.OnEnemyDefeated += handler;
                    _subscriptions.Add(new KeyValuePair<EnemyBrain, Action<EnemyBrain>>(guard, handler));
                }
            }

            if (player != null) player.OnPlayerRespawned += HandleRespawn;
            if (progress != null) progress.OnLoaded += Refresh;
        }

        private void Start() => Refresh();

        private void OnDisable()
        {
            foreach (var pair in _subscriptions)
            {
                if (pair.Key != null) pair.Key.OnEnemyDefeated -= pair.Value;
            }

            _subscriptions.Clear();
            if (player != null) player.OnPlayerRespawned -= HandleRespawn;
            if (progress != null) progress.OnLoaded -= Refresh;
        }

        private void Refresh()
        {
            bool done = progress != null && progress.IsCompleted(VillageQuestIds.CuuDanLang);
            // Never pull a running arena away: that would leave the camera locked.
            if (arena != null && !arena.IsActive) arena.gameObject.SetActive(!done);
            if (arena != null && arena.IsActive) return;

            _state.Reset();
            foreach (HostageGroup group in groups)
            {
                if (done) group.villager.Leave();
                else group.villager.Threaten();
            }
        }

        // The arena respawns its wave and restores Tâm, so the villagers are captives again.
        private void HandleRespawn()
        {
            if (arena == null || arena.IsCleared || !arena.IsActive) return;
            _state.Reset();
            foreach (HostageGroup group in groups) group.villager.Threaten();
        }

        private void HandleGuardDefeated(int index)
        {
            if (!_state.GuardDefeated(index)) return;

            if (TamService.Active != null) TamService.Active.RecordRescueVillager();
            groups[index].villager.Free(Settings.freedVillagerLeaveSeconds);
            if (_state.AllFreed && progress != null)
            {
                progress.TryComplete(VillageQuestIds.CuuDanLang,
                    maxHealthBonus: Settings.rescueMaxHealthBonus, maxHealthCap: Settings.maxHealthCap);
            }
        }
    }
}
