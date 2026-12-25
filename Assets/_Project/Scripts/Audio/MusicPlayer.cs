using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Music and ambience loops with crossfade. Ducks while a drum cue or a grapple is active.
    /// Stage code sets the base track; arenas and bosses request higher ones (MusicRequester).
    /// </summary>
    public class MusicPlayer : MonoBehaviour
    {
        [SerializeField] private SfxLibrary library;
        [SerializeField] private MusicId baseMusic = MusicId.Festival;
        [SerializeField] private AmbienceId baseAmbience = AmbienceId.VillageFestival;

        private readonly MusicArbiter _arbiter = new MusicArbiter();
        private CrossfadePair _music;
        private CrossfadePair _ambience;
        private float _duck = 1f;

        public static MusicPlayer Active { get; private set; }
        public MusicId CurrentMusic => _arbiter.Current;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Active = null;

        public void Configure(SfxLibrary sfxLibrary, MusicId music, AmbienceId ambience)
        {
            library = sfxLibrary;
            baseMusic = music;
            baseAmbience = ambience;
            _arbiter.Base = music;
        }

        public void SetBaseMusic(MusicId id)
        {
            baseMusic = id;
            _arbiter.Base = id;
        }

        public void SetAmbience(AmbienceId id) => baseAmbience = id;

        public void Request(object owner, MusicId id) => _arbiter.Request(owner, id);

        public void Release(object owner) => _arbiter.Release(owner);

        private void Awake()
        {
            _music = new CrossfadePair(gameObject);
            _ambience = new CrossfadePair(gameObject);
            _arbiter.Base = baseMusic;
        }

        private void OnEnable() => Active = this;

        private void OnDisable()
        {
            _music?.Stop();
            _ambience?.Stop();
            _duck = 1f;
            if (Active == this) Active = null;
        }

        private void Update()
        {
            if (library == null) return;

            MusicEntry track = library.Find(_arbiter.Current);
            _music.SwitchTo(track?.clip, track != null ? track.volume : 0f);
            AmbienceEntry bed = library.Find(baseAmbience);
            _ambience.SwitchTo(bed?.clip, bed != null ? bed.volume : 0f);

            bool ducked = (DrumCueService.Active != null && DrumCueService.Active.ActiveCue != DrumCueType.None)
                          || (GrappleSystem.Active != null && GrappleSystem.Active.IsGrappling);
            AudioMixSettings mix = library.mix;
            float dt = Time.unscaledDeltaTime;
            _duck = MusicMix.Duck(_duck, ducked, mix.duckGain, mix.duckAttackSeconds, mix.duckReleaseSeconds, dt);
            _music.Tick(dt, mix.crossfadeSeconds, _duck * AudioVolumes.MusicOutput);
            _ambience.Tick(dt, mix.crossfadeSeconds, _duck * AudioVolumes.SfxOutput);
        }
    }
}
