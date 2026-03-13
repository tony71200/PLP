using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using StitchingImage.Stitch_Tools.RobotManager;

namespace StitchingImage.Stitch_Tools.Utils
{
    public static class FilenameParser
    {
        private const string DefaultRegex = @"CameraImage(?<id>\d+)_(?<position>\d+)#(?<group>\d+)_(?<y>-?\d+(?:\.\d+)?)_(?<x>-?\d+(?:\.\d+)?)(?:\.\w+)$";
        private static Regex _activeRegex = new Regex(DefaultRegex, RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

        public static string CurrentPattern { get; private set; } = DefaultRegex;

        public static bool ConfigurePattern(string pattern)
        {
            if (string.IsNullOrWhiteSpace(pattern))
            {
                _activeRegex = new Regex(DefaultRegex, RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
                CurrentPattern = DefaultRegex;
                return true;
            }

            var regexPattern = pattern.Contains("<") ? BuildRegexFromTemplate(pattern) : pattern;
            var rx = new Regex(regexPattern, RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
            _activeRegex = rx;
            CurrentPattern = pattern;
            return true;
        }

        private static string BuildRegexFromTemplate(string template)
        {
            var tokens = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["group_id"] = @"(?<group>\d+)",
                ["group"] = @"(?<group>\d+)",
                ["index"] = @"(?<position>\d+)",
                ["position"] = @"(?<position>\d+)",
                ["id"] = @"(?<id>\d+)",
                ["image_id"] = @"(?<id>\d+)",
                ["x"] = @"(?<x>-?\d+(?:\.\d+)?)",
                ["y"] = @"(?<y>-?\d+(?:\.\d+)?)",
            };

            var sb = new StringBuilder("^");
            for (int i = 0; i < template.Length; i++)
            {
                if (template[i] == '<')
                {
                    int close = template.IndexOf('>', i + 1);
                    if (close > i)
                    {
                        var key = template.Substring(i + 1, close - i - 1).Trim();
                        if (tokens.TryGetValue(key, out var tokenRegex))
                        {
                            sb.Append(tokenRegex);
                            i = close;
                            continue;
                        }
                    }
                }

                sb.Append(Regex.Escape(template[i].ToString()));
            }
            sb.Append("$");
            return sb.ToString();
        }

        public static bool TryParse(string filePath, bool invertX, out ImageInfo info)
        {
            info = null;
            var name = Path.GetFileName(filePath);
            var m = _activeRegex.Match(name);
            if (!m.Success) return false;

            int id = 0;
            int group;
            int position;

            if (m.Groups["id"].Success && !int.TryParse(m.Groups["id"].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out id))
                return false;
            if (!TryGetInt(m, "group", out group))
                return false;
            if (!TryGetInt(m, "position", out position))
                return false;

            double x = double.NaN;
            double y = double.NaN;
            if (TryGetDouble(m, "x", out var px)) x = px;
            if (TryGetDouble(m, "y", out var py)) y = py;

            if (!double.IsNaN(x) && invertX) x = -x;

            info = new ImageInfo(filePath, group, id, position, x, y);
            return true;
        }

        private static bool TryGetInt(Match match, string name, out int value)
        {
            value = 0;
            return match.Groups[name].Success && int.TryParse(match.Groups[name].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        private static bool TryGetDouble(Match match, string name, out double value)
        {
            value = 0;
            return match.Groups[name].Success && double.TryParse(match.Groups[name].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }
    }
}
