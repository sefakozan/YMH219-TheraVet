using System.IO;
using System.Text;
using DevExpress.Utils.Svg;

namespace TheraVet.UI.Helpers
{
    /// <summary>
    /// Yüksek çözünürlüklü (Retina/High-DPI uyumlu) gömülü vektörel SVG ikon sağlayıcısı.
    /// Harici dosya bağımlılığı olmadan tüm DevExpress Ribbon ve butonlarına modern ikonlar sağlar.
    /// </summary>
    public static class SvgIconProvider
    {
        private static SvgImage FromXml(string innerPaths, string strokeColor = "#0F766E")
        {
            string svg = $@"<svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 24 24"" width=""24"" height=""24"" fill=""none"" stroke=""{strokeColor}"" stroke-width=""2"" stroke-linecap=""round"" stroke-linejoin=""round"">{innerPaths}</svg>";
            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(svg));
            return SvgImage.FromStream(ms);
        }

        public static SvgImage Dashboard => FromXml(
            @"<rect x=""3"" y=""3"" width=""7"" height=""9"" rx=""1.5""/><rect x=""14"" y=""3"" width=""7"" height=""5"" rx=""1.5""/><rect x=""14"" y=""12"" width=""7"" height=""9"" rx=""1.5""/><rect x=""3"" y=""16"" width=""7"" height=""5"" rx=""1.5""/>",
            "#0D9488");

        public static SvgImage Pets => FromXml(
            @"<circle cx=""11"" cy=""4"" r=""2""/><circle cx=""18"" cy=""8"" r=""2""/><circle cx=""20"" cy=""16"" r=""2""/><path d=""M9 10a5 5 0 0 1 5 5v3.5a3.5 3.5 0 0 1-6.84 1.045Q6.52 17.48 4.46 16.84A3.5 3.5 0 0 1 5.5 10Z""/>",
            "#0284C7");

        public static SvgImage Owners => FromXml(
            @"<path d=""M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2""/><circle cx=""9"" cy=""7"" r=""4""/><path d=""M22 21v-2a4 4 0 0 0-3-3.87""/><path d=""M16 3.13a4 4 0 0 1 0 7.75""/>",
            "#4F46E5");

        public static SvgImage Vaccines => VaccinesWithColor("#059669");
        public static SvgImage VaccinesWithColor(string color) => FromXml(
            @"<path d=""m18 2 4 4""/><path d=""m17 7 3-3""/><path d=""M19 9 8.7 19.3c-1 1-2.5 1-3.4 0l-.6-.6c-1-1-1-2.5 0-3.4L15 5""/><path d=""m9 11 4 4""/><path d=""m5 19-3 3""/><path d=""m14 4 6 6""/>",
            color);

        public static SvgImage Appointments => FromXml(
            @"<rect x=""3"" y=""4"" width=""18"" height=""18"" rx=""2""/><line x1=""16"" y1=""2"" x2=""16"" y2=""6""/><line x1=""8"" y1=""2"" x2=""8"" y2=""6""/><line x1=""3"" y1=""10"" x2=""21"" y2=""10""/><path d=""m9 16 2 2 4-4""/>",
            "#D97706");

        public static SvgImage AiAssistant => AiAssistantWithColor("#7C3AED");
        public static SvgImage AiAssistantWithColor(string color) => FromXml(
            @"<path d=""M12 3l1.9 5.8a2 2 0 0 0 1.3 1.3L21 12l-5.8 1.9a2 2 0 0 0-1.3 1.3L12 21l-1.9-5.8a2 2 0 0 0-1.3-1.3L3 12l5.8-1.9a2 2 0 0 0 1.3-1.3L12 3Z""/><path d=""M5 3v4""/><path d=""M3 5h4""/>",
            color);

        public static SvgImage Pdf => FromXml(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><line x1=""16"" y1=""13"" x2=""8"" y2=""13""/><line x1=""16"" y1=""17"" x2=""8"" y2=""17""/>",
            "#DC2626");

        public static SvgImage Excel => FromXml(
            @"<rect x=""3"" y=""3"" width=""18"" height=""18"" rx=""2""/><line x1=""3"" y1=""9"" x2=""21"" y2=""9""/><line x1=""3"" y1=""15"" x2=""21"" y2=""15""/><line x1=""9"" y1=""3"" x2=""9"" y2=""21""/><line x1=""15"" y1=""3"" x2=""15"" y2=""21""/>",
            "#16A34A");

        public static SvgImage Refresh => FromXml(
            @"<path d=""M21 12a9 9 0 1 1-2.64-6.36""/><polyline points=""21 3 21 9 15 9""/>",
            "#475569");

        public static SvgImage Architecture => ArchitectureWithColor("#2563EB");
        public static SvgImage ArchitectureWithColor(string color) => FromXml(
            @"<polygon points=""12 2 2 7 12 12 22 7 12 2""/><polyline points=""2 17 12 22 22 17""/><polyline points=""2 12 12 17 22 12""/>",
            color);

        public static SvgImage Plus(string color = "#FFFFFF") => FromXml(
            @"<line x1=""12"" y1=""5"" x2=""12"" y2=""19""/><line x1=""5"" y1=""12"" x2=""19"" y2=""12""/>",
            color);

        public static SvgImage Edit(string color = "#FFFFFF") => FromXml(
            @"<path d=""M12 20h9""/><path d=""M16.5 3.5a2.12 2.12 0 0 1 3 3L7 19l-4 1 1-4Z""/>",
            color);

        public static SvgImage Trash(string color = "#FFFFFF") => FromXml(
            @"<polyline points=""3 6 5 6 21 6""/><path d=""M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2""/>",
            color);

        public static SvgImage Check(string color = "#FFFFFF") => FromXml(
            @"<polyline points=""20 6 9 17 4 12""/>",
            color);
    }
}
