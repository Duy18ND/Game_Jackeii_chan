using System.IO;
using UnityEngine;

namespace HacHo
{
    /// <summary>The only place allowed to branch on platform for save storage.</summary>
    public static class SaveBackendFactory
    {
        private const string FolderName = "saves";

        public static ISaveBackend Create()
        {
            // PC and WebGL (persistentDataPath is backed by IndexedDB there) share the file backend.
            // TODO(tích hợp): M8 adds the PS5 and Switch system-save backends here behind #if.
            return new FileSaveBackend(Path.Combine(Application.persistentDataPath, FolderName));
        }
    }
}
