namespace HacHo
{
    /// <summary>Lookup with a visible fallback: a missing or empty text shows as [key].</summary>
    public static class StringTableLookup
    {
        public static string Get(StringTable table, string key)
        {
            if (table != null && table.TryGet(key, out string text) && !string.IsNullOrEmpty(text)) return text;
            return "[" + key + "]";
        }
    }
}
