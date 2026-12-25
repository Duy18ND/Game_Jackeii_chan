using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M1-02: Wrestling drum cue audio + visual broadcast service (4 signals from tin_hieu_trong.json).
    /// Synthesizes distinct placeholder festival drum beats once at startup when AudioClips are not assigned,
    /// ensuring zero runtime GC and full support for PC & WebGL.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class DrumCueService : MonoBehaviour
    {
        private const int SampleRate = 22050;

        [SerializeField] private DrumCueConfig config;

        private AudioSource _audioSource;
        private AudioClip _procVaoThe;
        private AudioClip _procQuaNguy;
        private AudioClip _procSapNga;
        private AudioClip _procPhanThangBai;
        private AudioClip _procParryClack;

        public static DrumCueService Active { get; private set; }

        public DrumCueType ActiveCue { get; private set; } = DrumCueType.None;
        public float ActiveCueRemainingSeconds { get; private set; }
        public Transform ActiveCueAnchor { get; private set; }

        public event Action<DrumCueType, Transform, float> OnDrumCueTriggered;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Active = null;
        }

        public void Configure(DrumCueConfig drumConfig)
        {
            config = drumConfig;
        }

        private void Awake()
        {
            Active = this;
            _audioSource = GetComponent<AudioSource>();
            if (_audioSource == null) _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;
            _audioSource.spatialBlend = 0f;

            BuildPlaceholderClips();
        }

        private void OnDestroy()
        {
            if (Active == this) Active = null;
            DestroyClipIfCreated(ref _procVaoThe);
            DestroyClipIfCreated(ref _procQuaNguy);
            DestroyClipIfCreated(ref _procSapNga);
            DestroyClipIfCreated(ref _procPhanThangBai);
            DestroyClipIfCreated(ref _procParryClack);
        }

        private void Update()
        {
            if (ActiveCue == DrumCueType.None) return;

            ActiveCueRemainingSeconds -= Time.unscaledDeltaTime;
            if (ActiveCueRemainingSeconds <= 0f)
            {
                ActiveCue = DrumCueType.None;
                ActiveCueRemainingSeconds = 0f;
                ActiveCueAnchor = null;
            }
        }

        public void TriggerCue(DrumCueType cue, Transform anchor = null, float customDurationSeconds = -1f)
        {
            if (cue == DrumCueType.None) return;

            float duration = customDurationSeconds > 0f
                ? customDurationSeconds
                : (config != null ? config.GetIconDuration(cue) : 0.85f);

            ActiveCue = cue;
            ActiveCueRemainingSeconds = duration;
            ActiveCueAnchor = anchor;

            AudioClip clip = ResolveClip(cue);
            float vol = config != null ? config.masterVolume : 0.85f;
            if (clip != null && _audioSource != null && vol > 0f)
            {
                _audioSource.PlayOneShot(clip, vol);
            }

            if (anchor != null && (config == null || config.showOverheadIcons))
            {
                DrumCueOverheadIcon icon = anchor.GetComponentInChildren<DrumCueOverheadIcon>(includeInactive: true);
                if (icon != null)
                {
                    icon.ShowCue(cue, duration);
                }
            }

            M0DebugState.PushFrameLog($"[Trống] {cue.ToVietnameseName()}");
            OnDrumCueTriggered?.Invoke(cue, anchor, duration);
        }

        /// <summary>Hides a cue announced for <paramref name="anchor"/> whose attack was interrupted.</summary>
        public void CancelCue(Transform anchor)
        {
            if (anchor == null) return;

            DrumCueOverheadIcon icon = anchor.GetComponentInChildren<DrumCueOverheadIcon>(includeInactive: true);
            if (icon != null) icon.Hide();

            if (ActiveCueAnchor != anchor) return;
            ActiveCue = DrumCueType.None;
            ActiveCueRemainingSeconds = 0f;
            ActiveCueAnchor = null;
        }

        public void PlayParryClack()
        {
            AudioClip clip = (config != null && config.parryClackClip != null) ? config.parryClackClip : _procParryClack;
            float vol = config != null ? config.masterVolume * 0.75f : 0.65f;
            if (clip != null && _audioSource != null && vol > 0f)
            {
                _audioSource.PlayOneShot(clip, vol);
            }
        }

        private AudioClip ResolveClip(DrumCueType cue)
        {
            AudioClip configured = config != null ? config.GetClip(cue) : null;
            if (configured != null) return configured;

            switch (cue)
            {
                case DrumCueType.VaoThe: return _procVaoThe;
                case DrumCueType.QuaNguy: return _procQuaNguy;
                case DrumCueType.SapNga: return _procSapNga;
                case DrumCueType.PhanThangBai: return _procPhanThangBai;
                default: return null;
            }
        }

        private void BuildPlaceholderClips()
        {
            // VaoThe: 3 rapid drum strikes (trống nhanh)
            _procVaoThe = SynthesizePattern("Drum_VaoThe", 0.42f, new[] { 0.00f, 0.11f, 0.22f }, baseFreq: 135f, rimMix: 0.35f, decay: 18f);
            // QuaNguy: 2 slow deep strikes (trống chậm)
            _procQuaNguy = SynthesizePattern("Drum_QuaNguy", 0.58f, new[] { 0.00f, 0.28f }, baseFreq: 95f, rimMix: 0.15f, decay: 11f);
            // SapNga: 6 accelerating urgent strikes (trống dồn)
            _procSapNga = SynthesizePattern("Drum_SapNga", 0.48f, new[] { 0.00f, 0.09f, 0.17f, 0.24f, 0.30f, 0.35f }, baseFreq: 165f, rimMix: 0.45f, decay: 22f);
            // PhanThangBai: 1 deep resonant festival boom (một tiếng)
            _procPhanThangBai = SynthesizePattern("Drum_PhanThangBai", 0.52f, new[] { 0.00f }, baseFreq: 82f, rimMix: 0.28f, decay: 6.5f);
            // Parry clack: crisp wood/seal strike
            _procParryClack = SynthesizePattern("Sfx_ParryClack", 0.14f, new[] { 0.00f }, baseFreq: 420f, rimMix: 0.65f, decay: 38f);
        }

        /// <summary>Also used by Chú Kép's temporary drum loops.</summary>
        internal static AudioClip SynthesizePattern(
            string clipName,
            float totalSeconds,
            float[] hitTimes,
            float baseFreq,
            float rimMix,
            float decay)
        {
            int totalSamples = Mathf.Max(256, Mathf.CeilToInt(totalSeconds * SampleRate));
            var data = new float[totalSamples];

            for (int h = 0; h < hitTimes.Length; h++)
            {
                int startSample = Mathf.Clamp(Mathf.RoundToInt(hitTimes[h] * SampleRate), 0, totalSamples - 1);
                float pitchShift = 1f + h * 0.04f;
                for (int i = startSample; i < totalSamples; i++)
                {
                    float t = (i - startSample) / (float)SampleRate;
                    float env = Mathf.Exp(-t * decay);
                    if (env < 0.002f) break;

                    // Membrane pitch drops slightly after strike for authentic festival drum thump
                    float freq = baseFreq * pitchShift * (1f + 0.45f * Mathf.Exp(-t * 32f));
                    float membrane = Mathf.Sin(2f * Mathf.PI * freq * t);
                    float overtone = Mathf.Sin(2f * Mathf.PI * (freq * 2.15f) * t) * rimMix * Mathf.Exp(-t * 28f);
                    data[i] = Mathf.Clamp(data[i] + (membrane + overtone) * env * 0.72f, -1f, 1f);
                }
            }

            AudioClip clip = AudioClip.Create(clipName, totalSamples, 1, SampleRate, stream: false);
            clip.SetData(data, 0);
            return clip;
        }

        private static void DestroyClipIfCreated(ref AudioClip clip)
        {
            if (clip != null)
            {
                Destroy(clip);
                clip = null;
            }
        }
    }
}
