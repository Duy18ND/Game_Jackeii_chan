namespace HacHo
{
    /// <summary>Limits how often and how many times at once the same sound may play. Time is passed in.</summary>
    public sealed class SfxThrottle
    {
        private readonly System.Collections.Generic.Dictionary<SfxId, System.Collections.Generic.List<float>> _ends
            = new System.Collections.Generic.Dictionary<SfxId, System.Collections.Generic.List<float>>();
        private readonly System.Collections.Generic.Dictionary<SfxId, float> _lastStart
            = new System.Collections.Generic.Dictionary<SfxId, float>();

        /// <summary>Returns true and records the play when it is allowed.</summary>
        public bool TryAcquire(SfxId id, float now, float duration, float minInterval, int maxVoices)
        {
            if (_lastStart.TryGetValue(id, out float last) && now - last < minInterval) return false;

            if (!_ends.TryGetValue(id, out var ends))
            {
                ends = new System.Collections.Generic.List<float>();
                _ends[id] = ends;
            }
            for (int i = ends.Count - 1; i >= 0; i--)
            {
                if (ends[i] <= now) ends.RemoveAt(i);
            }
            if (ends.Count >= maxVoices) return false;

            ends.Add(now + duration);
            _lastStart[id] = now;
            return true;
        }

        public void Clear()
        {
            _ends.Clear();
            _lastStart.Clear();
        }
    }
}
