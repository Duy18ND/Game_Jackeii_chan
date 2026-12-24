using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M1-08: Runtime hidden Tâm service wrapping TamTracker with ScriptableObject TamConfig.
    /// Never displayed as a HUD meter to the player (GDD v2 §15.2: "Không có thanh Tâm");
    /// only tracked for endings and end-of-stage spare counters.
    /// </summary>
    public class TamService : MonoBehaviour
    {
        [SerializeField] private TamConfig config;

        private TamTracker _tracker;

        public static TamService Active { get; private set; }

        public TamTracker Tracker => _tracker ??= CreateTracker();
        public int Score => Tracker.Score;
        public TamTier Tier => Tracker.Tier;
        public int SparedEnemiesCount { get; private set; }
        public int OverkillCount { get; private set; }
        public int RescuedVillagersCount { get; private set; }

        public event Action<int, TamTier> OnTamChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Active = null;
        }

        public void Configure(TamConfig tamConfig)
        {
            config = tamConfig;
            _tracker = CreateTracker();
        }

        private void Awake()
        {
            Active = this;
            _tracker = CreateTracker();
        }

        private void OnDestroy()
        {
            if (Active == this) Active = null;
        }

        public void RecordSpareEnemy()
        {
            int delta = config != null ? config.spareEnemy : 2;
            Tracker.SpareEnemy(delta);
            SparedEnemiesCount++;
            Notify($"Quật ngửa tha lính (+{delta})");
        }

        public void RecordSpareBoss()
        {
            int delta = config != null ? config.spareBoss : 5;
            Tracker.SpareBoss(delta);
            SparedEnemiesCount++;
            Notify($"Quật ngửa tha trùm (+{delta})");
        }

        public void RecordLeaveSurrendered()
        {
            int delta = config != null ? config.leaveSurrendered : 1;
            Tracker.LeaveSurrendered(delta);
            Notify($"Để yên kẻ chịu thua (+{delta})");
        }

        public void RecordRescueVillager()
        {
            int delta = config != null ? config.rescueVillager : 4;
            Tracker.RescueVillager(delta);
            RescuedVillagersCount++;
            Notify($"Cứu dân làng (+{delta})");
        }

        public bool TryRecordHitSurrendered(AttackDeliveryKind deliveryKind)
        {
            if (!TamRules.CanHitProtectedTarget(deliveryKind)) return false;

            int penalty = config != null ? config.hitSurrendered : -5;
            Tracker.HitSurrendered(penalty);
            OverkillCount++;
            Notify($"Đánh kẻ đang quỳ ({penalty})");
            return true;
        }

        public bool TryRecordHitVillager(AttackDeliveryKind deliveryKind)
        {
            if (!TamRules.CanHitProtectedTarget(deliveryKind)) return false;

            int penalty = config != null ? config.hitVillager : -3;
            Tracker.HitVillager(penalty);
            Notify($"Đánh trúng dân làng ({penalty})");
            return true;
        }

        public TamSnapshot CaptureSnapshot()
        {
            return new TamSnapshot(Tracker.Score, SparedEnemiesCount, OverkillCount, RescuedVillagersCount);
        }

        public void RestoreSnapshot(in TamSnapshot snapshot)
        {
            Tracker.RestoreScore(snapshot.Score);
            SparedEnemiesCount = snapshot.SparedEnemiesCount;
            OverkillCount = snapshot.OverkillCount;
            RescuedVillagersCount = snapshot.RescuedVillagersCount;
            M0DebugState.PushFrameLog($"[Tâm ẩn] Hồi sinh -> trả về {Tracker.Score} ({Tracker.Tier})");
            OnTamChanged?.Invoke(Tracker.Score, Tracker.Tier);
        }

        public void ResetSession()
        {
            _tracker = CreateTracker();
            SparedEnemiesCount = 0;
            OverkillCount = 0;
            RescuedVillagersCount = 0;
            OnTamChanged?.Invoke(_tracker.Score, _tracker.Tier);
        }

        private TamTracker CreateTracker()
        {
            if (config == null) return new TamTracker();
            return new TamTracker(config.startScore, config.minScore, config.maxScore, config.lowBelow, config.highFrom);
        }

        private void Notify(string reason)
        {
            M0DebugState.PushFrameLog($"[Tâm ẩn] {reason} -> {Tracker.Score} ({Tracker.Tier})");
            OnTamChanged?.Invoke(Tracker.Score, Tracker.Tier);
        }
    }
}
