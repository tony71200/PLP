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

        private static string SettingsDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "StitchingOrderViewer48");

        private static string SettingsPath => Path.Combine(SettingsDir, "last_folder.txt");

        public static AppSettings Load()
        {
            var s = new AppSettings();

            try
            {
                if (!File.Exists(SettingsPath))
                    return s;

                var txt = File.ReadAllText(SettingsPath).Trim();
                if (!string.IsNullOrWhiteSpace(txt) && Directory.Exists(txt))
                    s.LastFolderPath = txt;
            }
            catch
            {
                // default
            }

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
        }
    }
}
