using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// Pooled one-shot player. Plays through hit-stop (unscaled time). UI code calls
    /// SfxPlayer.Active.Play(SfxId.UiMove / UiConfirm / UiBack).
    /// </summary>
    public class SfxPlayer : MonoBehaviour
    {
        [SerializeField] private SfxLibrary library;

        private readonly SfxThrottle _throttle = new SfxThrottle();
        private AudioSource[] _sources;
        private float[] _baseVolumes;
        private bool[] _isDrum;
        private int _next;

        public static SfxPlayer Active { get; private set; }
        public SfxLibrary Library => library;
        public AudioMixSettings Mix => library != null ? library.mix : null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Active = null;

        public void Configure(SfxLibrary sfxLibrary) => library = sfxLibrary;

        private void Awake()
        {
            int count = library != null ? Mathf.Max(1, library.mix.sfxSources) : 1;
            _sources = new AudioSource[count];
            _baseVolumes = new float[count];
            _isDrum = new bool[count];
            for (int i = 0; i < count; i++)
            {
                _sources[i] = gameObject.AddComponent<AudioSource>();
                _sources[i].playOnAwake = false;
                _sources[i].spatialBlend = 0f;
            }
        }

        private void OnEnable()
        {
            Active = this;
            AudioVolumes.Changed += ApplyVolumes;
        }

        private void OnDisable()
        {
            AudioVolumes.Changed -= ApplyVolumes;
            if (_sources != null)
            {
                for (int i = 0; i < _sources.Length; i++) _sources[i].Stop();
            }
            _throttle.Clear();
            if (Active == this) Active = null;
        }

        public bool Play(SfxId id)
        {
            if (library == null || _sources == null || !isActiveAndEnabled) return false;
            SfxEntry entry = library.Find(id);
            if (entry == null || entry.clip == null) return false;
            if (!_throttle.TryAcquire(id, Time.unscaledTime, entry.clip.length, entry.minInterval, entry.maxVoices)) return false;

            int index = PickSource();
            AudioSource source = _sources[index];
            _baseVolumes[index] = entry.volume;
            _isDrum[index] = AudioFileNames.IsDrum(id);
            source.Stop();
            source.clip = entry.clip;
            source.pitch = 1f + Random.Range(-entry.pitchJitter, entry.pitchJitter);
            source.volume = VolumeOf(index);
            source.Play();
            return true;
        }

        // A free source, else the one started longest ago.
        private int PickSource()
        {
            for (int i = 0; i < _sources.Length; i++)
            {
                int candidate = (_next + i) % _sources.Length;
                if (_sources[candidate].isPlaying) continue;
                _next = (candidate + 1) % _sources.Length;
                return candidate;
            }

            int oldest = _next;
            _next = (_next + 1) % _sources.Length;
            return oldest;
        }

        private float VolumeOf(int index) =>
            _baseVolumes[index] * (_isDrum[index] ? AudioVolumes.DrumOutput : AudioVolumes.SfxOutput);

        private void ApplyVolumes()
        {
            for (int i = 0; i < _sources.Length; i++) _sources[i].volume = VolumeOf(i);
        }
    }
}
