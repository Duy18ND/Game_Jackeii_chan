using System.Collections.Generic;
using UnityEngine;

namespace HacHo
{
    /// <summary>All clips by id, with their playback tuning. Built by M4AudioBuilder.</summary>
    [CreateAssetMenu(fileName = "SfxLibrary", menuName = "HacHo/Audio/Sfx Library")]
    public class SfxLibrary : ScriptableObject
    {
        public List<SfxEntry> sfx = new List<SfxEntry>();
        public List<MusicEntry> music = new List<MusicEntry>();
        public List<AmbienceEntry> ambience = new List<AmbienceEntry>();
        public AudioMixSettings mix = new AudioMixSettings();

        public SfxEntry Find(SfxId id)
        {
            for (int i = 0; i < sfx.Count; i++)
            {
                if (sfx[i] != null && sfx[i].id == id) return sfx[i];
            }
            return null;
        }

        public MusicEntry Find(MusicId id)
        {
            for (int i = 0; i < music.Count; i++)
            {
                if (music[i] != null && music[i].id == id) return music[i];
            }
            return null;
        }

        public AmbienceEntry Find(AmbienceId id)
        {
            for (int i = 0; i < ambience.Count; i++)
            {
                if (ambience[i] != null && ambience[i].id == id) return ambience[i];
            }
            return null;
        }

        /// <summary>For code that plays a clip itself (DrumCueService).</summary>
        public AudioClip GetClip(SfxId id) => Find(id)?.clip;
    }
}
