using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StitchingImage.Stitch_Tools
{
    public sealed class AppSettings
    {
        public string LastFolderPath { get; set; } = string.Empty;
        public StitchingConfig MatchConfig { get; set; } = new StitchingConfig();

        private static string SettingsDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "StitchingOrderViewer48");

        private static string SettingsPath => Path.Combine(SettingsDir, "last_folder.txt");
        private static string MatchConfigPath => Path.Combine(SettingsDir, "match_config.txt");

        public static AppSettings Load()
        {
            var s = new AppSettings();

            try
            {
                if (File.Exists(SettingsPath))
                {
                    var txt = File.ReadAllText(SettingsPath).Trim();
                    if (!string.IsNullOrWhiteSpace(txt) && Directory.Exists(txt))
                        s.LastFolderPath = txt;
                }
            }
            catch
            {
                // default
            }

            s.MatchConfig = LoadMatchConfig();

            return s;
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(SettingsDir);
                File.WriteAllText(SettingsPath, LastFolderPath ?? string.Empty);
            }
            catch
            {
                // ignore
            }

            SaveMatchConfig(MatchConfig);
        }

        private static StitchingConfig LoadMatchConfig()
        {
            var cfg = new StitchingConfig();
            if (!File.Exists(MatchConfigPath))
                return cfg;

            try
            {
                var lines = File.ReadAllLines(MatchConfigPath);
                foreach (var raw in lines)
                {
                    var line = raw.Trim();
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                        continue;

                    var parts = line.Split(new[] { '=' }, 2);
                    if (parts.Length != 2)
                        continue;

                    var key = parts[0].Trim();
                    var val = parts[1].Trim();

                    switch (key)
                    {
                        case "Method":
                            if (Enum.TryParse(val, out Method method))
                                cfg.Method = method;
                            break;
                        case "ConvertAlpha":
                            if (double.TryParse(val, out var alpha))
                                cfg.ConvertAlpha = alpha;
                            break;
                        case "ConvertBeta":
                            if (double.TryParse(val, out var beta))
                                cfg.ConvertBeta = beta;
                            break;
                        case "ManualOffsetHorizontalTx":
                            if (double.TryParse(val, out var htx))
                                cfg.ManualOffsetHorizontalTx = htx;
                            break;
                        case "ManualOffsetHorizontalTy":
                            if (double.TryParse(val, out var hty))
                                cfg.ManualOffsetHorizontalTy = hty;
                            break;
                        case "ManualOffsetVerticalTx":
                            if (double.TryParse(val, out var vtx))
                                cfg.ManualOffsetVerticalTx = vtx;
                            break;
                        case "ManualOffsetVerticalTy":
                            if (double.TryParse(val, out var vty))
                                cfg.ManualOffsetVerticalTy = vty;
                            break;
                    }
                }
            }
            catch
            {
                return cfg;
            }

            return cfg;
        }

        private static void SaveMatchConfig(StitchingConfig cfg)
        {
            if (cfg == null)
                return;

            try
            {
                Directory.CreateDirectory(SettingsDir);
                var lines = new[]
                {
                    $"Method={cfg.Method}",
                    $"ConvertAlpha={cfg.ConvertAlpha}",
                    $"ConvertBeta={cfg.ConvertBeta}",
                    $"ManualOffsetHorizontalTx={cfg.ManualOffsetHorizontalTx}",
                    $"ManualOffsetHorizontalTy={cfg.ManualOffsetHorizontalTy}",
                    $"ManualOffsetVerticalTx={cfg.ManualOffsetVerticalTx}",
                    $"ManualOffsetVerticalTy={cfg.ManualOffsetVerticalTy}"
                };
                File.WriteAllLines(MatchConfigPath, lines);
            }
            catch
            {
                // ignore
            }
        }
    }
}
