namespace HacHo
{
    /// <summary>Upgrades the raw JSON of a save from FromVersion to FromVersion + 1.</summary>
    public interface ISaveMigration
    {
        int FromVersion { get; }
        string Upgrade(string json);
    }
}
