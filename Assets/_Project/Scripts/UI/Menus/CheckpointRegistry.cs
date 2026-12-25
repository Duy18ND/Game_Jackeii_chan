using System.Collections.Generic;
using UnityEngine;

namespace HacHo
{
    /// <summary>checkpointId to world position in one stage scene, for "Chơi tiếp".</summary>
    public class CheckpointRegistry : MonoBehaviour
    {
        [SerializeField] private List<CheckpointEntry> entries = new List<CheckpointEntry>();

        public static CheckpointRegistry Active { get; private set; }

        public void Register(string id, Vector2 position)
        {
            entries.RemoveAll(e => e.id == id);
            entries.Add(new CheckpointEntry { id = id, position = position });
        }

        public bool TryGet(string id, out Vector2 position)
        {
            position = default;
            if (string.IsNullOrEmpty(id)) return false;
            foreach (CheckpointEntry entry in entries)
            {
                if (entry.id != id) continue;
                position = entry.point != null ? (Vector2)entry.point.position : entry.position;
                return true;
            }

            return false;
        }

        private void OnEnable() => Active = this;

        private void OnDisable()
        {
            if (Active == this) Active = null;
        }
    }
}
