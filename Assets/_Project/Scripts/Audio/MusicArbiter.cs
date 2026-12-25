using System.Collections.Generic;

namespace HacHo
{
    /// <summary>Picks the track to play from the base track and the requests of arenas and bosses.</summary>
    public sealed class MusicArbiter
    {
        private readonly Dictionary<object, MusicId> _requests = new Dictionary<object, MusicId>();

        public MusicId Base { get; set; } = MusicId.Festival;

        public MusicId Current
        {
            get
            {
                MusicId best = Base;
                foreach (MusicId id in _requests.Values)
                {
                    if (id > best) best = id;
                }
                return best;
            }
        }

        public void Request(object owner, MusicId id)
        {
            if (owner != null) _requests[owner] = id;
        }

        public void Release(object owner)
        {
            if (owner != null) _requests.Remove(owner);
        }
    }
}
