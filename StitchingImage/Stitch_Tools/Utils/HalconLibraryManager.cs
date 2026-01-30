// Tony 30/01/2026: Handle local HALCON DLL discovery for runtime fallback logic.
using System;
using System.IO;

namespace StitchingImage.Stitch_Tools.Utils
{
    public static class HalconLibraryManager
    {
        public const string HalconFolderRelative = "ExternalLibraries\\Halcon";
        private const string HalconDotNetDll = "halcondotnetxl.dll";
        private const string HDevEngineDll = "hdevenginedotnetxl.dll";

        public static bool TryFindHalconFolder(out string folder, out string missing)
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var candidates = new[]
            {
                baseDir,
                Path.Combine(baseDir, HalconFolderRelative)
            };

            foreach (var candidate in candidates)
            {
                var halconPath = Path.Combine(candidate, HalconDotNetDll);
                var hdevPath = Path.Combine(candidate, HDevEngineDll);
                if (File.Exists(halconPath) && File.Exists(hdevPath))
                {
                    folder = candidate;
                    missing = string.Empty;
                    return true;
                }
            }

            folder = Path.Combine(baseDir, HalconFolderRelative);
            missing = BuildMissingMessage(baseDir);
            return false;
        }

        private static string BuildMissingMessage(string baseDir)
        {
            var expectedFolder = Path.Combine(baseDir, HalconFolderRelative);
            return $"Missing HALCON DLLs. Expected in '{expectedFolder}' or app folder: {HalconDotNetDll}, {HDevEngineDll}.";
        }
    }
}
