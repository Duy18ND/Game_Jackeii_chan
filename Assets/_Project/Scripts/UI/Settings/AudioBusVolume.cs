using UnityEngine;

namespace HacHo
{
    /// <summary>Put on a music or effect AudioSource so it follows the volume sliders.</summary>
    [RequireComponent(typeof(AudioSource))]
    public class AudioBusVolume : MonoBehaviour
    {
        [SerializeField] private bool isMusic;

        private AudioSource _source;
        private float _baseVolume;

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            _baseVolume = _source.volume;
        }

        private void OnEnable()
        {
            SettingsService.OnChanged += Refresh;
            Refresh();
        }

        private void OnDisable() => SettingsService.OnChanged -= Refresh;

        private void Refresh()
        {
            GameSettings s = SettingsService.Current;
            _source.volume = _baseVolume * (isMusic ? s.musicVolume : s.sfxVolume);
        }
    }
}
