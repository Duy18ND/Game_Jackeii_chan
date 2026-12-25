using System;
using UnityEngine;

namespace HacHo
{
    [Serializable]
    public class CheckpointEntry
    {
        public string id;
        public Transform point;
        [Tooltip("Used when no transform is set.")]
        public Vector2 position;
    }
}
