using System.Collections.Generic;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M1-06 & M1-03: Enforces the simultaneous enemy attacker cap:
    /// - Normal combat: Easy 3, Normal 4, Hard 5 (GDD v2 §10)
    /// - While Truong is in a grapple: cap drops to 1 other enemy (GDD v2 §6.5)
    /// </summary>
    public class EnemyDirector : MonoBehaviour
    {
        private readonly HashSet<EnemyBrain> _activeAttackers = new HashSet<EnemyBrain>();
        private readonly List<EnemyBrain> _scratch = new List<EnemyBrain>(8);

        public static EnemyDirector Active { get; private set; }

        public int ActiveAttackerCount => _activeAttackers.Count;

        public int CurrentAllowedAttackers
        {
            get
            {
                DifficultySettings diff = M0DebugState.CurrentDifficultySettings;
                bool playerGrappling = GrappleSystem.Active != null && GrappleSystem.Active.IsGrappling;
                return GetAllowedAttackers(diff.maxSimultaneousAttackers, playerGrappling);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Active = null;
        }

        private void Awake()
        {
            Active = this;
        }

        private void OnDestroy()
        {
            if (Active == this) Active = null;
        }

        /// <summary>
        /// Pure calculation of how many enemies may attack simultaneously.
        /// While Truong is grappling, at most 1 OTHER enemy may attack (GDD v2 §6.5).
        /// </summary>
        public static int GetAllowedAttackers(int difficultyMaxAttackers, bool isPlayerGrappling)
        {
            int normalMax = Mathf.Max(1, difficultyMaxAttackers);
            return isPlayerGrappling ? 1 : normalMax;
        }

        public bool TryAcquireAttackSlot(EnemyBrain enemy)
        {
            if (enemy == null) return false;
            PruneInvalid();

            if (_activeAttackers.Contains(enemy)) return true;
            if (_activeAttackers.Count >= CurrentAllowedAttackers) return false;

            _activeAttackers.Add(enemy);
            return true;
        }

        public void ReleaseAttackSlot(EnemyBrain enemy)
        {
            if (enemy == null) return;
            _activeAttackers.Remove(enemy);
        }

        /// <summary>
        /// Drops attackers above the current cap (GDD v2 §6.5: 1 other enemy while grappling).
        /// Attackers already in active frames are kept first so a swing in progress still lands.
        /// </summary>
        public void EnforceAttackerCap()
        {
            PruneInvalid();
            int allowed = CurrentAllowedAttackers;
            if (_activeAttackers.Count <= allowed) return;

            _scratch.Clear();
            foreach (EnemyBrain e in _activeAttackers) _scratch.Add(e);
            _scratch.Sort(CompareKeepPriority);

            for (int i = allowed; i < _scratch.Count; i++)
            {
                EnemyBrain extra = _scratch[i];
                _activeAttackers.Remove(extra);
                extra.AbortAttackForDirector();
            }
            _scratch.Clear();
        }

        private static int CompareKeepPriority(EnemyBrain a, EnemyBrain b)
        {
            int pa = a.IsAttackActive ? 0 : 1;
            int pb = b.IsAttackActive ? 0 : 1;
            return pa.CompareTo(pb);
        }

        public void ClearAllSlots()
        {
            _activeAttackers.Clear();
        }

        private void PruneInvalid()
        {
            _activeAttackers.RemoveWhere(e => e == null || !e.isActiveAndEnabled || !e.IsCombatActive);
        }
    }
}
