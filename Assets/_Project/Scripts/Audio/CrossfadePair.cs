using UnityEngine;

namespace HacHo
{
    /// <summary>Two looping AudioSources that crossfade from one clip to the next.</summary>
    internal sealed class CrossfadePair
    {
        private readonly AudioSource[] _sources = new AudioSource[2];
        private readonly float[] _volumes = new float[2];
        private int _current;
        private float _progress = 1f;
        private float _outgoingGain;

        public CrossfadePair(GameObject host)
        {
            for (int i = 0; i < 2; i++)
            {
                _sources[i] = host.AddComponent<AudioSource>();
                _sources[i].playOnAwake = false;
                _sources[i].loop = true;
                _sources[i].spatialBlend = 0f;
            }
        }

        public void SwitchTo(AudioClip clip, float volume)
        {
            AudioSource current = _sources[_current];
            if (current.clip == clip)
            {
                _volumes[_current] = volume;
                return;
            }

            // Where the old track is right now, so a switch in the middle of a fade does not jump.
            _outgoingGain = MusicMix.FadeIn(_progress);
            _current = 1 - _current;
            AudioSource next = _sources[_current];
            next.Stop();
            next.clip = clip;
            next.volume = 0f;
            _volumes[_current] = volume;
            if (clip != null) next.Play();
            _progress = 0f;
        }

        public void Tick(float deltaSeconds, float crossfadeSeconds, float gain)
        {
            _progress = MusicMix.Advance(_progress, deltaSeconds, crossfadeSeconds);
            int old = 1 - _current;
            _sources[_current].volume = _volumes[_current] * gain * MusicMix.FadeIn(_progress);
            _sources[old].volume = _volumes[old] * gain * _outgoingGain * MusicMix.FadeOut(_progress);
            if (_progress >= 1f && _sources[old].clip != null)
            {
                _sources[old].Stop();
                _sources[old].clip = null;
            }
        }

        public void Stop()
        {
            for (int i = 0; i < 2; i++)
            {
                _sources[i].Stop();
                _sources[i].clip = null;
            }
            _progress = 1f;
        }
    }
}
