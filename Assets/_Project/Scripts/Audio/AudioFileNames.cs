using System.Text;

namespace HacHo
{
    /// <summary>File names (without extension) written by Tools/audio/make_sfx.py.</summary>
    public static class AudioFileNames
    {
        public static bool IsDrum(SfxId id) => id >= SfxId.DrumVaoThe && id <= SfxId.DrumPhanThangBai;

        /// <summary>PunchLight -> sfx_punch_light, DrumVaoThe -> drum_vao_the.</summary>
        public static string For(SfxId id)
        {
            if (id == SfxId.None) return string.Empty;
            return IsDrum(id) ? Snake(id.ToString()) : "sfx_" + Snake(id.ToString());
        }

        public static string For(MusicId id) => id == MusicId.None ? string.Empty : "music_" + Snake(id.ToString());

        public static string For(AmbienceId id) => id == AmbienceId.None ? string.Empty : "amb_" + Snake(id.ToString());

        private static string Snake(string pascal)
        {
            var text = new StringBuilder();
            for (int i = 0; i < pascal.Length; i++)
            {
                if (i > 0 && char.IsUpper(pascal[i])) text.Append('_');
                text.Append(char.ToLowerInvariant(pascal[i]));
            }
            return text.ToString();
        }
    }
}
