using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>One phase 2 move: its attack, the distance it starts from and how far she lunges.</summary>
    [Serializable]
    public class LamMoveSettings
    {
        public AttackDef attack;
        [Min(0.5f)] public float startRange = 2f;
        [Min(0f)] public float lungeDistance = 1f;
    }
}
