using NUnit.Framework;
using UnityEngine;

namespace HacHo.Tests
{
    /// <summary>
    /// M1-09 EditMode tests covering GDD v2 M1 systems:
    /// - Grapple timing windows by difficulty (SapNga 0.8/0.5/0.35s, enemy grab warn 0.6/0.4/0.25s)
    /// - Grab reach (0.8u edge-to-edge), stagger +30% advantage, offensive/defensive direction matching, QuaNguy failure rules
    /// - InnerEnergy (3 segments x 100, Parry +35, Normal Guard +2, Grapple Win +60, Normal Hit +0, Nhịp Lắng +10/s, Thuốc khí +100)
    /// - EnemyDirector simultaneous attacker cap (3/4/5 normally, 1 during grapple)
    /// - Tâm config defaults & GDD v2 §12 anti-unfair-penalty rule (DirectMelee vs AoE/ThrownWeapon)
    /// - 4 Drum Cue IDs & config defaults
    /// </summary>
    public class M1SystemsTests
    {
        [Test]
        public void GrappleWindows_MatchDifficultySettingsPerGddV2()
        {
            var diffCfg = ScriptableObject.CreateInstance<DifficultyConfig>();
            try
            {
                Assert.That(GrappleCalculator.GetSapNgaWindowSeconds(diffCfg.Get(DifficultyLevel.Easy)), Is.EqualTo(0.8f).Within(0.001f));
                Assert.That(GrappleCalculator.GetSapNgaWindowSeconds(diffCfg.Get(DifficultyLevel.Normal)), Is.EqualTo(0.5f).Within(0.001f));
                Assert.That(GrappleCalculator.GetSapNgaWindowSeconds(diffCfg.Get(DifficultyLevel.Hard)), Is.EqualTo(0.35f).Within(0.001f));

                // Optional bonus (e.g. Ngáng chân +0.1s)
                Assert.That(GrappleCalculator.GetSapNgaWindowSeconds(diffCfg.Get(DifficultyLevel.Normal), 0.1f), Is.EqualTo(0.6f).Within(0.001f));

                // Enemy grab early drum warning lead time
                Assert.That(GrappleCalculator.GetEnemyGrabWarningSeconds(diffCfg.Get(DifficultyLevel.Easy)), Is.EqualTo(0.6f).Within(0.001f));
                Assert.That(GrappleCalculator.GetEnemyGrabWarningSeconds(diffCfg.Get(DifficultyLevel.Normal)), Is.EqualTo(0.4f).Within(0.001f));
                Assert.That(GrappleCalculator.GetEnemyGrabWarningSeconds(diffCfg.Get(DifficultyLevel.Hard)), Is.EqualTo(0.25f).Within(0.001f));
            }
            finally
            {
                Object.DestroyImmediate(diffCfg);
            }
        }

        [Test]
        public void GrappleReachAndStaggerBonus_FollowGddV2()
        {
            // Two 1.0u-wide fighters have combined half-widths = 1.0u; 0.8u edge reach => center distance <= 1.8u
            Assert.IsTrue(GrappleCalculator.IsWithinGrabRange(1.8f, 1.0f, 0.8f));
            Assert.IsTrue(GrappleCalculator.IsWithinGrabRange(1.0f, 1.0f, 0.8f));
            Assert.IsFalse(GrappleCalculator.IsWithinGrabRange(1.85f, 1.0f, 0.8f));

            // M1-03: Staggered enemy starts with +30% advantage (0.5 -> 0.8)
            Assert.That(GrappleCalculator.CalculateStartingAdvantage(false, 0.5f, 0.3f), Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(GrappleCalculator.CalculateStartingAdvantage(true, 0.5f, 0.3f), Is.EqualTo(0.8f).Within(0.001f));
        }

        [Test]
        public void GrappleDirections_MatchForOffenseAndInvertForDefense()
        {
            // Player initiated: must match exact screen-space arrow (Left/Right/Down)
            Assert.IsTrue(GrappleCalculator.IsDirectionMatch(GrappleDirection.Left, GrappleDirection.Left, isPlayerInitiator: true));
            Assert.IsTrue(GrappleCalculator.IsDirectionMatch(GrappleDirection.Right, GrappleDirection.Right, isPlayerInitiator: true));
            Assert.IsTrue(GrappleCalculator.IsDirectionMatch(GrappleDirection.Down, GrappleDirection.Down, isPlayerInitiator: true));
            Assert.IsFalse(GrappleCalculator.IsDirectionMatch(GrappleDirection.Left, GrappleDirection.Right, isPlayerInitiator: true));

            // Enemy initiated: must press OPPOSITE direction to escape
            Assert.IsTrue(GrappleCalculator.IsDirectionMatch(GrappleDirection.Left, GrappleDirection.Right, isPlayerInitiator: false));
            Assert.IsTrue(GrappleCalculator.IsDirectionMatch(GrappleDirection.Right, GrappleDirection.Left, isPlayerInitiator: false));
            Assert.IsTrue(GrappleCalculator.IsDirectionMatch(GrappleDirection.Down, GrappleDirection.Up, isPlayerInitiator: false));
            Assert.IsFalse(GrappleCalculator.IsDirectionMatch(GrappleDirection.Left, GrappleDirection.Left, isPlayerInitiator: false));
        }

        [Test]
        public void GrappleOffensiveFailure_ReducesAdvantageAndTriggersSecondRoundOrThrow()
        {
            // High starting advantage (0.8) -> miss once drops to 0.45 (no throw damage yet), continues round 2
            GrappleCalculator.EvaluateOffensiveFailure(0.8f, 0.35f, 0.35f, roundsCompleted: 1, maxRounds: 2,
                out float adv1, out bool dmg1, out bool cont1);
            Assert.That(adv1, Is.EqualTo(0.45f).Within(0.001f));
            Assert.IsFalse(dmg1);
            Assert.IsTrue(cont1);

            // Low advantage (0.3) -> miss takes throw damage; on round 2 ends grapple
            GrappleCalculator.EvaluateOffensiveFailure(0.3f, 0.35f, 0.35f, roundsCompleted: 2, maxRounds: 2,
                out float adv2, out bool dmg2, out bool cont2);
            Assert.That(adv2, Is.EqualTo(0f).Within(0.001f));
            Assert.IsTrue(dmg2);
            Assert.IsFalse(cont2);
        }

        [Test]
        public void InnerEnergy_GainsMatchGddV2SourcesAndSpendsSegmentsCorrectly()
        {
            var go = new GameObject("TestInnerEnergy");
            var cfg = ScriptableObject.CreateInstance<InnerEnergyConfig>();
            try
            {
                var qi = go.AddComponent<InnerEnergy>();
                qi.Configure(cfg);

                Assert.AreEqual(3, qi.SegmentCount);
                Assert.That(qi.MaxPoints, Is.EqualTo(300f).Within(0.001f));
                Assert.That(qi.CurrentPoints, Is.EqualTo(0f).Within(0.001f));

                // Normal attack grants 0
                qi.AddFromNormalAttack();
                Assert.That(qi.CurrentPoints, Is.EqualTo(0f).Within(0.001f));

                // Parry (+35) + Normal Guard (+2) + Grapple Win (+60) = 97
                qi.AddFromParry();
                qi.AddFromNormalGuard();
                qi.AddFromGrappleWin();
                Assert.That(qi.CurrentPoints, Is.EqualTo(97f).Within(0.001f));
                Assert.AreEqual(0, qi.FullSegments);
                Assert.IsFalse(qi.TrySpendSegments(1));

                // Nhịp Lắng 1s (+10) -> 107 (1 full segment)
                qi.AddFromNhipLang(1f);
                Assert.That(qi.CurrentPoints, Is.EqualTo(107f).Within(0.001f));
                Assert.AreEqual(1, qi.FullSegments);
                Assert.That(qi.GetSegmentFill(0), Is.EqualTo(1f).Within(0.001f));
                Assert.That(qi.GetSegmentFill(1), Is.EqualTo(0.07f).Within(0.001f));

                // Spend 1 segment -> 7 points remain
                Assert.IsTrue(qi.TrySpendSegments(1));
                Assert.That(qi.CurrentPoints, Is.EqualTo(7f).Within(0.001f));

                // Thuốc khí (+100 + 1.5x boost) & clamp at 300
                qi.AddFromQiPotion();
                Assert.That(qi.CurrentPoints, Is.EqualTo(107f).Within(0.001f));
                qi.FillFull();
                Assert.That(qi.CurrentPoints, Is.EqualTo(300f).Within(0.001f));
                Assert.AreEqual(3, qi.FullSegments);
            }
            finally
            {
                Object.DestroyImmediate(cfg);
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void EnemyDirector_LimitsSimultaneousAttackersByDifficultyAndGrappleState()
        {
            var diffCfg = ScriptableObject.CreateInstance<DifficultyConfig>();
            try
            {
                // Normal combat: Easy 3, Normal 4, Hard 5
                Assert.AreEqual(3, EnemyDirector.GetAllowedAttackers(diffCfg.Get(DifficultyLevel.Easy).maxSimultaneousAttackers, isPlayerGrappling: false));
                Assert.AreEqual(4, EnemyDirector.GetAllowedAttackers(diffCfg.Get(DifficultyLevel.Normal).maxSimultaneousAttackers, isPlayerGrappling: false));
                Assert.AreEqual(5, EnemyDirector.GetAllowedAttackers(diffCfg.Get(DifficultyLevel.Hard).maxSimultaneousAttackers, isPlayerGrappling: false));

                // GDD v2 §6.5 (M1-03): While Truong is grappling, at most 1 other enemy may attack regardless of difficulty
                Assert.AreEqual(1, EnemyDirector.GetAllowedAttackers(diffCfg.Get(DifficultyLevel.Easy).maxSimultaneousAttackers, isPlayerGrappling: true));
                Assert.AreEqual(1, EnemyDirector.GetAllowedAttackers(diffCfg.Get(DifficultyLevel.Normal).maxSimultaneousAttackers, isPlayerGrappling: true));
                Assert.AreEqual(1, EnemyDirector.GetAllowedAttackers(diffCfg.Get(DifficultyLevel.Hard).maxSimultaneousAttackers, isPlayerGrappling: true));
            }
            finally
            {
                Object.DestroyImmediate(diffCfg);
            }
        }

        [Test]
        public void TamAntiUnfairPenalty_OnlyDirectMeleeCanHitSurrenderedOrVillager()
        {
            Assert.IsTrue(TamRules.CanHitProtectedTarget(AttackDeliveryKind.DirectMelee));
            Assert.IsFalse(TamRules.CanHitProtectedTarget(AttackDeliveryKind.AreaOfEffect));
            Assert.IsFalse(TamRules.CanHitProtectedTarget(AttackDeliveryKind.ThrownWeapon));

            var go = new GameObject("TestTamService");
            var cfg = ScriptableObject.CreateInstance<TamConfig>();
            try
            {
                var svc = go.AddComponent<TamService>();
                svc.Configure(cfg);
                Assert.AreEqual(50, svc.Score);

                // Spare enemy (+2) and leave surrendered unharmed (+1) => 53
                svc.RecordSpareEnemy();
                svc.RecordLeaveSurrendered();
                Assert.AreEqual(53, svc.Score);
                Assert.AreEqual(1, svc.SparedEnemiesCount);

                // AoE and ThrownWeapon MUST NOT deduct Tâm
                Assert.IsFalse(svc.TryRecordHitSurrendered(AttackDeliveryKind.AreaOfEffect));
                Assert.IsFalse(svc.TryRecordHitSurrendered(AttackDeliveryKind.ThrownWeapon));
                Assert.IsFalse(svc.TryRecordHitVillager(AttackDeliveryKind.AreaOfEffect));
                Assert.AreEqual(53, svc.Score);
                Assert.AreEqual(0, svc.OverkillCount);

                // DirectMelee deducts -5 for surrendered enemy and -3 for villager
                Assert.IsTrue(svc.TryRecordHitSurrendered(AttackDeliveryKind.DirectMelee));
                Assert.AreEqual(48, svc.Score);
                Assert.AreEqual(1, svc.OverkillCount);

                Assert.IsTrue(svc.TryRecordHitVillager(AttackDeliveryKind.DirectMelee));
                Assert.AreEqual(45, svc.Score);
            }
            finally
            {
                Object.DestroyImmediate(cfg);
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void DrumCueIds_MatchCanonicalDesignData()
        {
            Assert.AreEqual("vao_the", DrumCueType.VaoThe.ToCueId());
            Assert.AreEqual("qua_nguy", DrumCueType.QuaNguy.ToCueId());
            Assert.AreEqual("sap_nga", DrumCueType.SapNga.ToCueId());
            Assert.AreEqual("phan_thang_bai", DrumCueType.PhanThangBai.ToCueId());
        }
    }
}
