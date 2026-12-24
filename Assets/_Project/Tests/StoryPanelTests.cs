using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace HacHo.Tests
{
    /// <summary>M3-08: translator CSV round-trip, missing-key fallback and story sequence advance/skip.</summary>
    public class StoryPanelTests
    {
        private const float Fade = 0.5f;
        private const float SkipHold = 1f;

        private static List<StoryPanelDef> Panels(int count)
        {
            var panels = new List<StoryPanelDef>();
            for (int i = 0; i < count; i++) panels.Add(new StoryPanelDef { id = "p" + i, minHoldSeconds = 1f });
            return panels;
        }

        private static StorySequenceRunner StartRunner(int count, bool allowSkip = true)
        {
            var runner = new StorySequenceRunner();
            runner.Start(Panels(count), allowSkip, Fade, SkipHold);
            return runner;
        }

        private static void Tap(StorySequenceRunner runner)
        {
            runner.Tick(0.01f, true);
            runner.Tick(0.01f, false);
        }

        [Test]
        public void Csv_RoundTripKeepsCommasQuotesNewlinesAndDiacritics()
        {
            var entries = new List<StringTableEntry>
            {
                new StringTableEntry("a", "Lưng tôi chạm đất rồi, anh đi đi."),
                new StringTableEntry("b", "Ông bảo: \"Xuống!\""),
                new StringTableEntry("c", "Dòng một\nDòng hai; hết"),
                new StringTableEntry("d", " Đỡ! "),
                new StringTableEntry("e", "")
            };

            List<StringTableEntry> read = StringTableCsv.Read("\uFEFF" + StringTableCsv.Write(entries));

            Assert.AreEqual(entries.Count, read.Count);
            for (int i = 0; i < entries.Count; i++)
            {
                Assert.AreEqual(entries[i].key, read[i].key);
                Assert.AreEqual(entries[i].vi, read[i].vi);
            }
        }

        [Test]
        public void Csv_ReadsSemicolonFilesAndCrLfInsideQuotes()
        {
            List<StringTableEntry> read = StringTableCsv.Read("key;vi\r\na;\"Hây, đỡ!\r\nXuống!\"\r\n;\r\n");

            Assert.AreEqual(1, read.Count);
            Assert.AreEqual("Hây, đỡ!\nXuống!", read[0].vi);
        }

        [Test]
        public void Csv_RejectsBrokenFiles()
        {
            Assert.Throws<FormatException>(() => StringTableCsv.Read("id,text\na,b"));
            Assert.Throws<FormatException>(() => StringTableCsv.Read("key,vi\na,\"mở"));
            Assert.Throws<FormatException>(() => StringTableCsv.Read("key,vi\na,1\na,2"));
            Assert.Throws<FormatException>(() => StringTableCsv.Read("key,vi\n,thiếu key"));
        }

        [Test]
        public void Lookup_ShowsKeyInBracketsWhenMissing()
        {
            var table = ScriptableObject.CreateInstance<StringTable>();
            table.SetEntries(new[] { new StringTableEntry("co", "Có chữ"), new StringTableEntry("rong", "") });

            Assert.AreEqual("Có chữ", StringTableLookup.Get(table, "co"));
            Assert.AreEqual("[khong_co]", StringTableLookup.Get(table, "khong_co"));
            Assert.AreEqual("[rong]", StringTableLookup.Get(table, "rong"));
            Assert.AreEqual("[co]", StringTableLookup.Get(null, "co"));
            UnityEngine.Object.DestroyImmediate(table);
        }

        [Test]
        public void Runner_AdvancesOnReleaseOnlyAfterMinimumHold()
        {
            StorySequenceRunner runner = StartRunner(2);
            runner.Tick(Fade, false);
            Assert.AreEqual(StoryPanelPhase.Showing, runner.Phase);

            Tap(runner);
            Assert.AreEqual(StoryPanelPhase.Showing, runner.Phase, "Too early.");

            runner.Tick(1f, false);
            Tap(runner);
            Assert.AreEqual(StoryPanelPhase.FadeOut, runner.Phase);

            runner.Tick(Fade, false);
            Assert.AreEqual(1, runner.PanelIndex);
        }

        [Test]
        public void Runner_FinishesAfterLastPanel()
        {
            StorySequenceRunner runner = StartRunner(1);
            runner.Tick(Fade, false);
            runner.Tick(1f, false);
            Tap(runner);
            runner.Tick(Fade, false);

            Assert.AreEqual(StoryPanelPhase.Finished, runner.Phase);
            Assert.IsFalse(runner.WasSkipped);
        }

        [Test]
        public void Runner_HoldSkipsWholeSequence()
        {
            StorySequenceRunner runner = StartRunner(3);
            runner.Tick(Fade, false);
            for (int i = 0; i < 20; i++) runner.Tick(0.1f, true);

            Assert.AreEqual(StoryPanelPhase.Finished, runner.Phase);
            Assert.IsTrue(runner.WasSkipped);
            Assert.AreEqual(0, runner.PanelIndex);
        }

        [Test]
        public void Runner_HoldDoesNothingWhenSkipIsNotAllowed()
        {
            StorySequenceRunner runner = StartRunner(3, allowSkip: false);
            runner.Tick(Fade, false);
            for (int i = 0; i < 30; i++) runner.Tick(0.1f, true);

            Assert.AreEqual(StoryPanelPhase.Showing, runner.Phase);
            Assert.AreEqual(0f, runner.SkipProgress);
        }

        [Test]
        public void Runner_IgnoresButtonHeldSinceStart()
        {
            StorySequenceRunner runner = StartRunner(2);
            for (int i = 0; i < 30; i++) runner.Tick(0.1f, true);
            runner.Tick(0.1f, false);

            Assert.AreEqual(StoryPanelPhase.Showing, runner.Phase);
            Assert.AreEqual(0, runner.PanelIndex);
        }

        [Test]
        public void Runner_EmptySequenceIsFinishedAtOnce()
        {
            Assert.AreEqual(StoryPanelPhase.Finished, StartRunner(0).Phase);
        }
    }
}
