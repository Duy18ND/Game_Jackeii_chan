using UnityEngine;

namespace HacHo
{
    /// <summary>M6-02: runs the one tide of a stage and holds it still while a listed section is locked.</summary>
    [DefaultExecutionOrder(-60)]
    public class TideDirector : MonoBehaviour
    {
        [SerializeField] private TideConfig config;
        [Tooltip("CombatArenaSection, BossArenaSection, ArenaSection or any ITidePauser.")]
        [SerializeField] private MonoBehaviour[] lockSections;

        private readonly TideSettings _defaults = new TideSettings();
        private TideClock _clock;

        public TideSettings Settings => config != null ? config.settings : _defaults;
        public TideClock Clock => _clock ??= new TideClock(Settings);
        public bool IsPaused { get; private set; }

        /// <summary>For anything that cannot be listed above.</summary>
        public bool ExternalPause { get; set; }

        public void Configure(TideConfig tideConfig, MonoBehaviour[] sections)
        {
            config = tideConfig;
            lockSections = sections;
        }

        // Fixed step: rafts carry Truong, whose motor also moves in FixedUpdate.
        private void FixedUpdate()
        {
            IsPaused = ExternalPause || AnySectionLocked();
            Clock.Tick(Time.fixedDeltaTime, IsPaused);
        }

        private bool AnySectionLocked()
        {
            if (lockSections == null) return false;
            for (int i = 0; i < lockSections.Length; i++)
            {
                MonoBehaviour section = lockSections[i];
                if (section == null || !section.isActiveAndEnabled) continue;
                switch (section)
                {
                    case ITidePauser pauser when pauser.PausesTide:
                    case CombatArenaSection combat when combat.IsActive:
                    case BossArenaSection boss when boss.IsActive:
                    case ArenaSection arena when arena.IsActive:
                        return true;
                }
            }
            return false;
        }
    }
}
