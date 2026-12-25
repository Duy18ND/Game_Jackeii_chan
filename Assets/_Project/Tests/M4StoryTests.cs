using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace HacHo.Tests
{
    /// <summary>
    /// M4-06: the story script and its paintings. The tests assembly cannot reference the editor assembly,
    /// so the sequence table is read from the builder's source.
    /// </summary>
    public class M4StoryTests
    {
        private const int MaxLineLength = 70;
        private const int MaxWidth = 1920;

        private static string Root([CallerFilePath] string file = "") =>
            Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file), "..", "..", ".."));

        private static string Source() => File.ReadAllText(
            Path.Combine(Root(), "Assets/_Project/Scripts/Editor/M3StoryDataBuilder.cs"));

        private static List<Match> Panels(string source) => Regex.Matches(source,
            "new Panel\\((\\d+), (?:null|\"(\\w+)\"), \"((?:[^\"\\\\]|\\\\.)*)\"\\)").Cast<Match>().ToList();

        [Test]
        public void Sequences_CoverTheFirstReleaseInStoryOrder()
        {
            string[] ids = Regex.Matches(Source(), "new Sequence\\(\"(\\w+)\"").Cast<Match>()
                .Select(m => m.Groups[1].Value).ToArray();

            CollectionAssert.AreEqual(new[]
            {
                "man1_mo_dau", "man1_ket", "man2_mo_dau", "man2_ket",
                "hoi_tuong_mo_dau", "hoi_tuong_ket", "man3_mo_dau", "man3_ket"
            }, ids);
        }

        [Test]
        public void Captions_AreAtMostTwoShortLinesAndMarkedTemporary()
        {
            List<Match> panels = Panels(Source());
            Assert.AreEqual(Regex.Matches(Source(), "new Panel\\(").Count, panels.Count, "unparsed panel");
            Assert.AreEqual(28, panels.Count);

            foreach (Match panel in panels)
            {
                string caption = panel.Groups[3].Value.Replace("\\\"", "\"");
                string[] lines = caption.Split(new[] { "\\n" }, StringSplitOptions.None);
                Assert.LessOrEqual(lines.Length, 2, caption);
                Assert.IsTrue(lines.All(l => l.Length <= MaxLineLength), caption);
                StringAssert.EndsWith("(tạm)", caption);
            }
        }

        [Test]
        public void Paintings_ExistAreUnalteredAndSizedForImport()
        {
            string[] used = Panels(Source()).Select(m => m.Groups[2].Value).Where(n => n.Length > 0)
                .Distinct().ToArray();
            Assert.AreEqual(16, used.Length);

            foreach (string name in used)
            {
                string art = Path.Combine(Root(), "Assets/_Project/Art/Story", name + ".png");
                Assert.IsTrue(File.Exists(art), art);

                byte[] png = File.ReadAllBytes(art);
                int width = (png[16] << 24) | (png[17] << 16) | (png[18] << 8) | png[19];
                int height = (png[20] << 24) | (png[21] << 16) | (png[22] << 8) | png[23];
                Assert.LessOrEqual(width, MaxWidth, name);
                Assert.AreEqual(0, width % 4, name);
                Assert.AreEqual(0, height % 4, name);

                string original = Path.Combine(Root(), "Design_v2/art_ref/ke_chuyen", name + ".png");
                if (File.Exists(original)) Assert.IsTrue(File.ReadAllBytes(original).SequenceEqual(png), name);
            }
        }
    }
}
