using System;

namespace HacHo
{
    /// <summary>Records characters met and villagers' stories into the running session.</summary>
    public static class NotebookLog
    {
        public static bool RecordCharacter(string characterId)
        {
            SaveData session = SaveService.Active != null ? SaveService.Active.Session : null;
            return session != null && Add(ref session.metCharacterIds, characterId);
        }

        /// <summary>The story text is the string table row "note.story.&lt;id&gt;".</summary>
        public static bool RecordStory(string storyId)
        {
            SaveData session = SaveService.Active != null ? SaveService.Active.Session : null;
            return session != null && Add(ref session.heardStoryIds, storyId);
        }

        public static bool Add(ref string[] ids, string id)
        {
            if (string.IsNullOrEmpty(id)) return false;
            ids ??= Array.Empty<string>();
            if (Array.IndexOf(ids, id) >= 0) return false;
            Array.Resize(ref ids, ids.Length + 1);
            ids[ids.Length - 1] = id;
            return true;
        }
    }
}
