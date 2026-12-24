using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace HacHo.Tests
{
    /// <summary>
    /// M1-10 cross-review regression tests: Tâm rollback on arena respawn, Vật grab-lunge reach,
    /// and the attacker cap while Truong is grappling.
    /// </summary>
    public class M1ReviewTests
    {
        private const string VatDefPath = "Assets/_Project/Data/Enemies/Enemy_linh_bong_vat.asset";

        [Test]
        public void TamTracker_RestoreScore_ClampsToRange()
        {
            var tracker = new TamTracker(50, 0, 100, 40, 70);
            tracker.RestoreScore(130);
            Assert.AreEqual(100, tracker.Score);
            tracker.RestoreScore(-7);
            Assert.AreEqual(0, tracker.Score);
            tracker.RestoreScore(72);
            Assert.AreEqual(TamTier.High, tracker.Tier);
        }

        [Test]
        public void TamService_RestoreSnapshot_UndoesSparesMadeAfterCapture()
        {
            var go = new GameObject("TamServiceTest");
            try
            {
                TamService tam = go.AddComponent<TamService>();
                tam.RecordSpareEnemy();
                int scoreAtArenaStart = tam.Score;
                TamSnapshot snapshot = tam.CaptureSnapshot();

                // Spare the wave, die, respawn: the second spare must not stack.
                tam.RecordSpareEnemy();
                tam.RecordLeaveSurrendered();
                Assert.Greater(tam.Score, scoreAtArenaStart);

                tam.RestoreSnapshot(snapshot);
                Assert.AreEqual(scoreAtArenaStart, tam.Score);
                Assert.AreEqual(1, tam.SparedEnemiesCount);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void VatEnemyDef_ConstantSpeedLunge_ClosesEngageGap()
        {
            EnemyDef vat = AssetDatabase.LoadAssetAtPath<EnemyDef>(VatDefPath);
            Assert.IsNotNull(vat, "Missing " + VatDefPath);

            float travel = vat.grabLungeSpeed * vat.grabLungeDuration;
            float gap = vat.grabLungeRange - vat.grabContactRangeX;
            Assert.GreaterOrEqual(travel, gap,
                $"Lunge travels {travel:F2} u but needs {gap:F2} u to reach contact range.");
        }

        [Test]
        public void EnemyDef_NewGrabContactFields_HaveSafeDefaults()
        {
            EnemyDef def = ScriptableObject.CreateInstance<EnemyDef>();
            try
            {
                Assert.AreEqual(1.25f, def.grabContactRangeX, 1e-4f);
                Assert.AreEqual(0.9f, def.grabContactRangeY, 1e-4f);
            }
            finally
            {
                Object.DestroyImmediate(def);
            }
        }

        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        public void EnemyDirector_GrapplingCapsOtherAttackersToOne(int difficultyMax)
        {
            Assert.AreEqual(1, EnemyDirector.GetAllowedAttackers(difficultyMax, isPlayerGrappling: true));
            Assert.AreEqual(difficultyMax, EnemyDirector.GetAllowedAttackers(difficultyMax, isPlayerGrappling: false));
        }
    }
}
