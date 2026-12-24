using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>One boss phase. It starts when the HP ratio drops to <see cref="startHpRatio"/> or below.</summary>
    [Serializable]
    public struct BossPhase
    {
        public string phaseName;
        [Range(0f, 1f)] public float startHpRatio;
    }
}
