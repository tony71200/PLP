using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using StitchingImage.Stitch_Tools.RobotManager;

namespace StitchingImage.Stitch_Tools.Utils
{
    public static class FilenameParser
    {
        // Example: CameraImage10_9#1_51452.03_90913.28.bmp
        //          CameraImage<ID>_<pos>#<group>_<y>_<x>.<ext>
        private static readonly Regex Rx = new Regex(
            //@"CameraImage(?<id>\d+)_.*#(?<group>\d+)_(?<y>-?\d+(?:\.\d+)?)_(?<x>-?\d+(?:\.\d+)?)(?:\.\w+)$",
            @"CameraImage(?<id>\d+)_(?<position>\d+)#(?<group>\d+)_(?<y>-?\d+(?:\.\d+)?)_(?<x>-?\d+(?:\.\d+)?)(?:\.\w+)$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

        public static bool TryParse(string filePath, bool invertX, out ImageInfo info)
        {
            info = null;

            var name = System.IO.Path.GetFileName(filePath);
            var m = Rx.Match(name);
            if (!m.Success) return false;

            int id, group, position;
            double x, y;

            if (!int.TryParse(m.Groups["id"].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out id))
                return false;
            if (!int.TryParse(m.Groups["group"].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out group))
                return false;
            if (!int.TryParse(m.Groups["position"].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out position))
                return false;

            if (!double.TryParse(m.Groups["x"].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out x))
                return false;
            if (!double.TryParse(m.Groups["y"].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out y))
                return false;

            if (invertX) x = -x;

            info = new ImageInfo(filePath, group, id, position, x, y);
            return true;
        }
    }
}
