using UnityEngine;

namespace HacHo
{
    /// <summary>The reusable minions a boss calls in. One slot per arena edge, so the slot count is also a hard cap.</summary>
    public class BossMinionSquad : MonoBehaviour
    {
        [SerializeField] private EnemyBrain[] minions = new EnemyBrain[0];
        [SerializeField] private Vector2[] spawnPositions = new Vector2[0];

        public void Configure(EnemyBrain[] minionBrains, Vector2[] positions)
        {
            minions = minionBrains;
            spawnPositions = positions;
        }

        /// <summary>
        /// Minions still on screen, including kneeling and fleeing ones; bodies of knocked-out ones do not count.
        /// </summary>
        public int PresentCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < minions.Length; i++)
                {
                    if (minions[i] != null && !IsFree(minions[i])) count++;
                }
                return count;
            }
        }

        public bool AnyAttackActive
        {
            get
            {
                for (int i = 0; i < minions.Length; i++)
                {
                    if (minions[i] != null && minions[i].isActiveAndEnabled && minions[i].IsAttackActive) return true;
                }
                return false;
            }
        }

        public void Spawn(int count)
        {
            for (int i = 0; i < minions.Length && count > 0; i++)
            {
                if (minions[i] == null || !IsFree(minions[i])) continue;
                minions[i].ResetEnemy(i < spawnPositions.Length ? spawnPositions[i] : (Vector2)transform.position);
                count--;
            }
        }

        public void RemoveAll()
        {
            for (int i = 0; i < minions.Length; i++)
            {
                if (minions[i] != null) minions[i].gameObject.SetActive(false);
            }
        }

        /// <summary>Everyone still standing or kneeling runs for the nearest edge, without any Tâm change.</summary>
        public void FleeAll(float centerX)
        {
            for (int i = 0; i < minions.Length; i++)
            {
                if (minions[i] != null) minions[i].FleeFromBattle(minions[i].transform.position.x < centerX ? -1 : 1);
            }
        }

        private static bool IsFree(EnemyBrain minion)
        {
            return !minion.gameObject.activeSelf || minion.State == EnemyBrainState.Dead;
        }
    }
}
