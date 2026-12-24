namespace HacHo
{
    /// <summary>
    /// Platform storage for save slots (GDD v2 §18). Keys are plain names without path or extension.
    /// Calls are synchronous; every operation reports success so a console backend can fail cleanly.
    /// Implementations must not throw on I/O problems.
    /// </summary>
    public interface ISaveBackend
    {
        bool Exists(string key);
        bool Read(string key, out string content);
        bool Write(string key, string content);

        /// <summary>True when nothing is stored under the key afterwards.</summary>
        bool Delete(string key);
    }
}
