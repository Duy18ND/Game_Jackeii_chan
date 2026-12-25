using UnityEngine;

namespace HacHo
{
    /// <summary>Schedules the village wood-block (mo) beats on the audio clock. Clip is generated in code.</summary>
    public class MoBeatPlayer : MonoBehaviour
    {
        private const int SampleRate = 22050;

        private AudioSource[] _sources;
        private AudioClip _clip;

        public void Schedule(PotStrikeRound round, float volume)
        {
            Prepare(round.HeardBeats);
            for (int i = 0; i < round.HeardBeats; i++)
            {
                _sources[i].volume = volume;
                _sources[i].PlayScheduled(round.BeatTime(i));
            }
        }

        public void StopAll()
        {
            if (_sources == null) return;
            foreach (AudioSource source in _sources)
            {
                if (source != null) source.Stop();
            }
        }

        private void OnDestroy()
        {
            if (_clip != null) Destroy(_clip);
        }

        // One source per beat: a source can only hold one scheduled clip.
        private void Prepare(int count)
        {
            if (_clip == null) _clip = Synthesize();
            if (_sources != null && _sources.Length >= count) return;

            StopAll();
            var sources = new AudioSource[count];
            for (int i = 0; i < count; i++)
            {
                if (_sources != null && i < _sources.Length) sources[i] = _sources[i];
                else sources[i] = gameObject.AddComponent<AudioSource>();
                sources[i].playOnAwake = false;
                sources[i].spatialBlend = 0f;
                sources[i].clip = _clip;
            }

            _sources = sources;
        }

        private static AudioClip Synthesize()
        {
            var data = new float[Mathf.CeilToInt(0.14f * SampleRate)];
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)SampleRate;
                float body = Mathf.Sin(2f * Mathf.PI * 620f * t);
                float knock = Mathf.Sin(2f * Mathf.PI * 1480f * t) * 0.5f * Mathf.Exp(-t * 60f);
                data[i] = Mathf.Clamp((body + knock) * Mathf.Exp(-t * 34f) * 0.8f, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create("Sfx_Mo", data.Length, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
