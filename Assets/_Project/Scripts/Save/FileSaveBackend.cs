using System;
using System.IO;
using System.Text;

namespace HacHo
{
    /// <summary>
    /// One file per key under a root folder. A write goes to a temp file first and then replaces the
    /// target, so an interrupted write never leaves a half-written save over a good one.
    /// </summary>
    public class FileSaveBackend : ISaveBackend
    {
        // File format constants, not balance numbers.
        private const string Extension = ".json";
        private const string TempSuffix = ".tmp";

        private static readonly Encoding Utf8NoBom = new UTF8Encoding(false);

        private readonly string _root;

        public FileSaveBackend(string rootDirectory)
        {
            _root = rootDirectory;
        }

        public bool Exists(string key)
        {
            string path = PathFor(key);
            return File.Exists(path) || File.Exists(path + TempSuffix);
        }

        public bool Read(string key, out string content)
        {
            content = null;
            string path = PathFor(key);
            try
            {
                // Only a temp file left: the app stopped between removing the old file and renaming.
                if (!File.Exists(path)) path += TempSuffix;
                if (!File.Exists(path)) return false;
                content = File.ReadAllText(path, Utf8NoBom);
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                return false;
            }
        }

        public bool Write(string key, string content)
        {
            string path = PathFor(key);
            string temp = path + TempSuffix;
            try
            {
                Directory.CreateDirectory(_root);
                // A temp file with no target is the only copy of the last save (interrupted replace):
                // promote it first, so this write does not truncate it.
                if (!File.Exists(path) && File.Exists(temp)) File.Move(temp, path);
                byte[] bytes = Utf8NoBom.GetBytes(content);
                using (var stream = new FileStream(temp, FileMode.Create, FileAccess.Write))
                {
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(true);
                }

                Replace(temp, path);
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                return false;
            }
        }

        public bool Delete(string key)
        {
            string path = PathFor(key);
            try
            {
                // Temp first: otherwise a failure in between would bring an old save back.
                if (File.Exists(path + TempSuffix)) File.Delete(path + TempSuffix);
                if (File.Exists(path)) File.Delete(path);
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                return false;
            }
        }

        private string PathFor(string key) => Path.Combine(_root, key + Extension);

        private static void Replace(string source, string target)
        {
            if (!File.Exists(target))
            {
                File.Move(source, target);
                return;
            }

            try
            {
                File.Replace(source, target, null);
            }
            catch (Exception e) when (e is PlatformNotSupportedException || e is IOException)
            {
                // Some file systems have no atomic replace. Read() recovers from the temp file.
                File.Delete(target);
                File.Move(source, target);
            }
        }
    }
}
