using NUnit.Framework;
using UnityEngine;

namespace HacHo.Tests
{
    /// <summary>M3-03: Chú Kép quest, follow and rhythms; trang quyền phổ ledger.</summary>
    public class M3CompanionTests
    {
        private readonly CompanionSettings _settings = new CompanionSettings();

        [Test]
        public void Quest_NeedsThreeDifferentSticks_ThenCompletesOnce()
        {
            var quest = new DrumstickQuest();
            Assert.IsTrue(quest.Collect("dui_1"));
            Assert.IsFalse(quest.Collect("dui_1"));
            quest.Collect("dui_2");
            Assert.IsFalse(quest.TryComplete());
            quest.Collect("dui_3");
            Assert.IsFalse(quest.IsCompleted);
            Assert.IsTrue(quest.TryComplete());
            Assert.IsFalse(quest.TryComplete());
        }

        [Test]
        public void Quest_SurvivesSaveRoundTrip_WithoutDuplicates()
        {
            var quest = new DrumstickQuest();
            for (int i = 1; i <= 3; i++) quest.Collect("dui_" + i);
            quest.TryComplete();
            var data = new SaveData();
            quest.CaptureInto(data);
            quest.CaptureInto(data);
            Assert.AreEqual(3, data.collectedItemIds.Length);
            Assert.AreEqual(1, data.completedQuestIds.Length);

            var loaded = new DrumstickQuest();
            loaded.Reset(data);
            Assert.IsTrue(loaded.IsCompleted);
            Assert.IsTrue(loaded.HasStick("dui_2"));
            loaded.Reset(new SaveData());
            Assert.AreEqual(0, loaded.Found);
            Assert.IsFalse(loaded.IsCompleted);
        }

        [Test]
        public void Rhythm_HoiInFight_DonAgainstWrestler_LangOnceAfter()
        {
            var director = new RhythmDirector(_settings);
            Assert.AreEqual(DrumRhythm.None, director.Tick(1f, 0, false));
            Assert.AreEqual(DrumRhythm.Hoi, director.Tick(0.1f, 3, false));
            Assert.AreEqual(1.2f, director.AttackSpeedMultiplier, 1e-4f);
            Assert.AreEqual(DrumRhythm.Hoi, director.Tick(0.1f, 3, true), "minimum switch time");
            Assert.AreEqual(DrumRhythm.Don, director.Tick(_settings.minSwitchSeconds, 3, true));
            Assert.AreEqual(1.3f, director.GrappleAdvantageMultiplier, 1e-4f);
            Assert.AreEqual(0.15f, director.SapNgaBonusSeconds, 1e-4f);
            Assert.AreEqual(1f, director.AttackSpeedMultiplier, 1e-4f);

            Assert.AreEqual(DrumRhythm.Lang, director.Tick(0.1f, 0, false));
            Assert.AreEqual(DrumRhythm.Lang, director.Tick(5f, 0, false));
            Assert.AreEqual(DrumRhythm.None, director.Tick(6f, 0, false));
            Assert.AreEqual(DrumRhythm.None, director.Tick(30f, 0, false));
        }

        [Test]
        public void Rhythm_InterruptSilencesForFiveSeconds()
        {
            var director = new RhythmDirector(_settings);
            director.Tick(0.1f, 1, false);
            director.Interrupt();
            Assert.AreEqual(1f, director.AttackSpeedMultiplier, 1e-4f);
            Assert.AreEqual(DrumRhythm.None, director.Tick(4f, 1, false));
            director.Tick(1.1f, 1, false);
            Assert.AreEqual(DrumRhythm.Hoi, director.Tick(0.1f, 1, false));
        }

        [Test]
        public void Follow_StaysBehind_AndTeleportsOnlyWhenFar()
        {
            Vector2 next = CompanionFollowRules.Step(new Vector2(0f, 0f), new Vector2(5f, 0f), 1, true, 0.1f,
                _settings, out bool teleported);
            Assert.IsFalse(teleported);
            Assert.AreEqual(0.75f, next.x, 1e-4f);

            next = CompanionFollowRules.Step(new Vector2(0f, 0f), new Vector2(50f, 0f), -1, true, 0.1f,
                _settings, out teleported);
            Assert.IsTrue(teleported);
            Assert.AreEqual(50f + _settings.followDistance, next.x, 1e-4f);

            next = CompanionFollowRules.Step(new Vector2(3.2f, 0f), new Vector2(5f, 3f), 1, false, 0.1f,
                _settings, out teleported);
            Assert.IsFalse(teleported);
            Assert.AreEqual(0f, next.y, 1e-4f, "does not jump with Truong");
        }

        [Test]
        public void Pages_CollectSaveAndRestore()
        {
            var ledger = new PageLedger();
            Assert.IsFalse(ledger.Collect("trang_99"));
            Assert.IsTrue(ledger.Collect("trang_2"));
            Assert.IsFalse(ledger.Collect("trang_2"));

            var data = new SaveData { unlockedPageIds = new[] { "trang_1" } };
            ledger.CaptureInto(data);
            CollectionAssert.AreEquivalent(new[] { "trang_1", "trang_2" }, data.unlockedPageIds);
            CollectionAssert.AreEquivalent(new[] { "ho_vi_tao" }, data.unlockedMoveIds);

            var loaded = new PageLedger();
            loaded.Reset(data);
            Assert.IsTrue(loaded.Has("trang_1"));
            loaded.Reset();
            Assert.IsFalse(loaded.Has("trang_1"));
        }

        [Test]
        public void Catalog_CoversTheFiveFirstBuildMoves()
        {
            Assert.AreEqual(5, PageCatalog.Count);
            for (int i = 1; i <= 5; i++)
            {
                Assert.IsTrue(PageCatalog.TryGet("trang_" + i, out PageInfo info));
                Assert.IsNotEmpty(info.HowTo);
            }
        }
    }
}
