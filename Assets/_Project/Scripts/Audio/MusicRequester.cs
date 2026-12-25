using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Asks MusicPlayer for a track while a locked arena is active, or while a boss is wounded and alive.
    /// Releases on clear, death, respawn refill and disable.
    /// </summary>
    public class MusicRequester : MonoBehaviour
    {
        [SerializeField] private MusicId track = MusicId.Fight;
        [SerializeField] private CombatArenaSection combatArena;
        [SerializeField] private ArenaSection arena;
        [SerializeField] private HealthComponent boss;

        private MusicPlayer _player;
        private Collider2D _bossHurtbox;

        public void Configure(MusicId musicId, CombatArenaSection combatSection, ArenaSection section, HealthComponent bossHealth = null)
        {
            track = musicId;
            combatArena = combatSection;
            arena = section;
            boss = bossHealth;
        }

        private bool Wanted =>
            (combatArena != null && combatArena.IsActive)
            || (arena != null && arena.IsActive)
            || (boss != null && boss.isActiveAndEnabled && !boss.IsDead && boss.CurrentHealth < boss.MaxHealth
                && (_bossHurtbox == null || _bossHurtbox.enabled)); // a spared boss kneels, wounded, untouchable

        private void Start()
        {
            Hurtbox2D hurtbox = boss != null ? boss.GetComponentInChildren<Hurtbox2D>(true) : null;
            if (hurtbox != null) _bossHurtbox = hurtbox.GetComponent<Collider2D>();
        }

        private void Update()
        {
            MusicPlayer player = MusicPlayer.Active;
            if (player == null) return;
            _player = player;
            if (Wanted) player.Request(this, track);
            else player.Release(this);
        }

        private void OnDisable()
        {
            if (_player != null) _player.Release(this);
        }
    }
}
