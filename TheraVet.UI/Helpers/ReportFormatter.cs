using System;
using System.Text;
using System.Text.RegularExpressions;

namespace TheraVet.UI.Helpers
{
    internal static class ReportFormatter
    {
        private static readonly Regex Emphasis = new(
            @"\*\*(?<bold>[^*]+?)\*\*|__(?<bold>[^_]+?)__|(?<!\w)\*(?<italic>[^*]+?)\*(?!\w)|(?<!\w)_(?<italic>[^_]+?)_(?!\w)");

        public static string ToRtf(string source, string report)
        {
            var rtf = new StringBuilder(@"{\rtf1\ansi\deff0\uc1{\fonttbl{\f0 Segoe UI;}}{\colortbl;\red31\green41\blue55;\red31\green64\blue87;}");
            foreach (var line in source.ReplaceLineEndings("\n").Split('\n'))
                AppendParagraph(rtf, line, @"\fs20\cf2\sa90");

            foreach (var raw in report.ReplaceLineEndings("\n").Split('\n'))
            {
                var line = raw.Trim();
                if (line.Length == 0 || Regex.IsMatch(line, @"^(?:-{3,}|\*{3,}|_{3,}|[═─]+)$"))
                    continue;

                var heading = Regex.Match(line, @"^#{1,6}\s+(.+)$");
                var bullet = Regex.Match(line, @"^[-*+•]\s+(.+)$");
                if (heading.Success)
                    AppendParagraph(rtf, heading.Groups[1].Value, @"\fs26\b\cf2\sb180\sa90");
                else if (bullet.Success)
                {
                    int level = Math.Min(3, (raw.Length - raw.TrimStart().Length) / 2);
                    AppendParagraph(rtf, "•\t" + bullet.Groups[1].Value,
                        $@"\fs22\li{320 + level * 220}\fi-240\tx{320 + level * 220}\sa75");
                }
                else if (Regex.IsMatch(line, @"^\d+\)\s+\p{Lu}") && line == line.ToUpperInvariant())
                    AppendParagraph(rtf, line, @"\fs25\b\cf2\sb150\sa80");
                else
                    AppendParagraph(rtf, line, @"\fs22\sa100");
            }
            return rtf.Append('}').ToString();
        }

        private static void AppendParagraph(StringBuilder rtf, string text, string style)
        {
            rtf.Append(@"\pard\plain\f0\cf1").Append(style).Append(' ');
            var pos = 0;
            foreach (Match match in Emphasis.Matches(text))
            {
                AppendText(rtf, text[pos..match.Index]);
                var bold = match.Groups["bold"];
                rtf.Append(bold.Success ? @"{\b " : @"{\i ");
                AppendText(rtf, bold.Success ? bold.Value : match.Groups["italic"].Value);
                rtf.Append('}');
                pos = match.Index + match.Length;
            }
            AppendText(rtf, text[pos..]);
            rtf.Append(@"\par ");
        }

        private static void AppendText(StringBuilder rtf, string text)
        {
            foreach (char c in text)
            {
                if (c == '\t') rtf.Append(@"\tab ");
                else if (c is '\\' or '{' or '}') rtf.Append('\\').Append(c);
                else if (c > 127) rtf.Append(@"\u").Append((short)c).Append('?');
                else if (!char.IsControl(c)) rtf.Append(c);
            }
        }
    }
}
