// =======================================================
// File: StitchingImage/Stitch_Tools/PhaseCorrMatcher.cs
// Target: .NET Framework 4.8
// NuGet: OpenCvSharp4, OpenCvSharp4.runtime.win
// =======================================================
using System;
using OpenCvSharp;

namespace StitchingImage.Stitch_Tools
{
    public sealed class PhaseCorrMatcher : PairMatching
    {
        public PhaseCorrMatcher(StitchingConfig cfg) : base(cfg) { }

        public override PairResult MatchPair(string imgAPath, string imgBPath,
            double dxRobot, double dyRobot, double estimateDistX, double estimateDistY, Direction? directionHint = null)
        {
            if (string.IsNullOrWhiteSpace(imgAPath)) throw new ArgumentNullException(nameof(imgAPath));
            if (string.IsNullOrWhiteSpace(imgBPath)) throw new ArgumentNullException(nameof(imgBPath));

            var direction = directionHint ?? DirectionFromRobotDelta(dyRobot, dxRobot);

            double scaleAWork, scaleBWork;

            using (var imgAWork = ReadForWork(imgAPath, _cfg.WorkMegapix, out _, out scaleAWork))
            using (var imgBWork = ReadForWork(imgBPath, _cfg.WorkMegapix, out _, out scaleBWork))
            {
                string aSide, bSide;
                if (direction == Direction.Horizontal)
                {
                    if (dxRobot >= 0) { aSide = "right"; bSide = "left"; }
                    else { aSide = "left"; bSide = "right"; }
                }
                else
                {
                    if (dyRobot >= 0) { aSide = "top"; bSide = "bottom"; }
                    else { aSide = "bottom"; bSide = "top"; }
                }

                int ax, ay, bx, by;
                using (var aRoi = CropBorderRoi2(imgAWork, aSide, _cfg.PhaseCorrFractionW /100d, _cfg.PhaseCorrFractionH / 100d, _cfg.RoiMinPx, out ax, out ay))
                using (var bRoi = CropBorderRoi2(imgBWork, bSide, _cfg.PhaseCorrFractionW / 100d, _cfg.PhaseCorrFractionH / 100d, _cfg.RoiMinPx, out bx, out by))
                using (var aGray = EnsureGray32F(aRoi))
                using (var bGrayBase = EnsureGray32F(bRoi))
                using (var bGray = new Mat())
                using (var hann = new Mat())
                {
                    if (aGray.Empty() || bGrayBase.Empty())
                        return Fail("empty_roi");

                    if (aGray.Size() != bGrayBase.Size())
                        Cv2.Resize(bGrayBase, bGray, aGray.Size(), 0, 0, InterpolationFlags.Linear);
                    else
                        bGrayBase.CopyTo(bGray);

                    Cv2.CreateHanningWindow(hann, aGray.Size(), MatType.CV_32F);
                    double response;
                    var shift = Cv2.PhaseCorrelate(aGray, bGray, hann, out response);

                    if (response < _cfg.PhaseCorrMinResponse)
                        return Fail($"phasecorr_low_response:{response:0.###}");

                    var dx = -shift.X;
                    var dy = -shift.Y;

                    var scaleRatio = scaleAWork / Math.Max(1e-9, scaleBWork);
                    var bxScaled = bx * scaleRatio;
                    var byScaled = by * scaleRatio;

                    var txWork = (ax - bxScaled) + dx;
                    var tyWork = (ay - byScaled) + dy;

                    var tx = txWork / Math.Max(1e-9, scaleAWork);
                    var ty = tyWork / Math.Max(1e-9, scaleAWork);

                    var hFull = Mat.Eye(3, 3, MatType.CV_64F).ToMat();
                    hFull.Set(0, 2, tx);
                    hFull.Set(1, 2, ty);

                    var mRigid = Mat.Eye(2, 3, MatType.CV_64F).ToMat();
                    mRigid.Set(0, 2, tx);
                    mRigid.Set(1, 2, ty);

                    var ev = new PairEval
                    {
                        IsMatch = true,
                        Reason = "ok",
                        NKpA = 0,
                        NKpB = 0,
                        NMatches = 0,
                        NInliers = 0,
                        InlierRatio = 1.0,
                        Rmse = 0.0,
                        OverlapRatio = Math.Max(0.0, Math.Min(1.0, response))
                    };

                    if (_cfg.EnforceRobotDirection && !IsRobotDirectionConsistent(direction, dxRobot, dyRobot, tx, ty))
                    {
                        ev.IsMatch = false;
                        ev.Reason = "robot_direction_mismatch";
                    }

                    return new PairResult
                    {
                        HFullBToA = hFull,
                        MRigidBToA = mRigid,
                        DThetaRad = 0.0,
                        Tx = tx,
                        Ty = ty,
                        Eval = ev
                    };
                }
            }
        }

        private PairResult Fail(string reason)
        {
            return new PairResult
            {
                HFullBToA = new Mat(),
                MRigidBToA = new Mat(),
                DThetaRad = 0.0,
                Tx = 0.0,
                Ty = 0.0,
                Eval = new PairEval
                {
                    IsMatch = false,
                    Reason = reason,
                    NKpA = 0,
                    NKpB = 0,
                    NMatches = 0,
                    NInliers = 0,
                    InlierRatio = 0,
                    Rmse = double.PositiveInfinity,
                    OverlapRatio = 0
                }
            };
        }

        private Mat ReadForWork(string path, double targetMegapix, out Size originalSize, out double workScale)
        {
            originalSize = EstimateOriginalSize(path);
            if (originalSize.Width <= 0 || originalSize.Height <= 0)
                throw new InvalidOperationException("Cannot estimate image size.");

            var area = (double)originalSize.Width * originalSize.Height;
            var targetPix = Math.Max(1.0, targetMegapix * 1_000_000.0);
            var desiredScale = Math.Sqrt(targetPix / Math.Max(1.0, area));
            desiredScale = Math.Max(1e-6, Math.Min(1.0, desiredScale));

            var (mode, factor) = SelectReducedMode(desiredScale);

            using (var tmp = Cv2.ImRead(path, mode))
            {
                if (tmp.Empty())
                    throw new System.IO.FileNotFoundException("Cannot read image", path);

                if (factor == 1)
                    originalSize = new Size(tmp.Cols, tmp.Rows);

                using (var adjusted = new Mat())
                {
                    Cv2.ConvertScaleAbs(tmp, adjusted, _cfg.ConvertAlpha, _cfg.ConvertBeta);

                    var effectiveScaleFromOrig = 1.0 / factor;
                    var residualScale = desiredScale / effectiveScaleFromOrig;
                    residualScale = Math.Max(1e-6, Math.Min(1.0, residualScale));

                    Mat work = Math.Abs(residualScale - 1.0) < 1e-9
                        ? adjusted.Clone()
                        : ResizeByScale(adjusted, residualScale);

                    workScale = effectiveScaleFromOrig * residualScale;
                    return work;
                }
            }
        }

        private static Size EstimateOriginalSize(string path)
        {
            using (var m8 = Cv2.ImRead(path, ImreadModes.ReducedGrayscale8))
            {
                if (!m8.Empty()) return new Size(m8.Cols * 8, m8.Rows * 8);
            }
            using (var m4 = Cv2.ImRead(path, ImreadModes.ReducedGrayscale4))
            {
                if (!m4.Empty()) return new Size(m4.Cols * 4, m4.Rows * 4);
            }
            using (var m2 = Cv2.ImRead(path, ImreadModes.ReducedGrayscale2))
            {
                if (!m2.Empty()) return new Size(m2.Cols * 2, m2.Rows * 2);
            }
            using (var g = Cv2.ImRead(path, ImreadModes.Grayscale))
            {
                if (!g.Empty()) return new Size(g.Cols, g.Rows);
            }
            return new Size(0, 0);
        }

        private static (ImreadModes mode, int reductionFactor) SelectReducedMode(double desiredScale)
        {
            if (desiredScale <= 0.18) return (ImreadModes.ReducedColor8, 8);
            if (desiredScale <= 0.35) return (ImreadModes.ReducedColor4, 4);
            if (desiredScale <= 0.70) return (ImreadModes.ReducedColor2, 2);
            return (ImreadModes.Color, 1);
        }

        private static Mat CropBorderRoi2(Mat img, string side, double fractionWPercent, double fractionHPercent, int minPx, out int ox, out int oy)
        {
            fractionWPercent = Math.Max(0.01, fractionWPercent);
            fractionHPercent = Math.Max(0.01, fractionHPercent);
            minPx = Math.Max(1, minPx);

            var h = img.Rows;
            var w = img.Cols;
            var cropW = Math.Max(minPx, (int)(w * fractionWPercent));
            var cropH = Math.Max(minPx, (int)(h * fractionHPercent));
            cropW = (int)Math.Min(w, cropW);
            cropH = (int)Math.Min(h, cropH);

            int x = 0;
            int y = 0;

            switch (side)
            {
                case "left":
                    x = 0;
                    y = 0;
                    cropH = h;
                    break;
                case "right":
                    x = (int)(w - cropW);
                    y = 0;
                    cropH = h;
                    break;
                case "top":
                    x = 0;
                    y = 0;
                    cropW = w;
                    break;
                case "bottom":
                    x = 0;
                    y = (int)(h - cropH);
                    cropW = w;
                    break;
                default:
                    throw new ArgumentException("side must be left/right/top/bottom", nameof(side));
            }

            ox = x;
            oy = y;
            
            return new Mat(img, new Rect(x, y, cropW, cropH));
        }

        private static Mat CropBorderRoi(Mat img, string side, int fractionW, int fractionH, int minPx, out int ox, out int oy)
        {
            fractionW = Math.Max(1, fractionW);
            fractionH = Math.Max(1, fractionH);
            minPx = Math.Max(1, minPx);

            var h = img.Rows;
            var w = img.Cols;
            var cropW = Math.Max(minPx, w / fractionW);
            var cropH = Math.Max(minPx, h / fractionH);
            cropW = Math.Min(w, cropW);
            cropH = Math.Min(h, cropH);

            int x = 0;
            int y = 0;

            switch (side)
            {
                case "left":
                    x = 0;
                    y = 0;
                    break;
                case "right":
                    x = w - cropW;
                    y = 0;
                    break;
                case "top":
                    x = 0;
                    y = 0;
                    break;
                case "bottom":
                    x = 0;
                    y = h - cropH;
                    break;
                default:
                    throw new ArgumentException("side must be left/right/top/bottom", nameof(side));
            }

            ox = x;
            oy = y;
            return new Mat(img, new Rect(x, y, cropW, cropH));
        }

        private static Direction DirectionFromRobotDelta(double dy, double dx)
            => (Math.Abs(dx) >= Math.Abs(dy)) ? Direction.Horizontal : Direction.Vertical;

        private static Mat ResizeByScale(Mat img, double scale)
        {
            var nh = Math.Max(1, (int)Math.Round(img.Rows * scale));
            var nw = Math.Max(1, (int)Math.Round(img.Cols * scale));
            var dst = new Mat();
            Cv2.Resize(img, dst, new Size(nw, nh), 0, 0, InterpolationFlags.Area);
            return dst;
        }

        private static Mat EnsureGray32F(Mat src)
        {
            var gray = new Mat();
            if (src.Channels() == 1)
                gray = src.Clone();
            else
                Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);
            if (gray.Type() != MatType.CV_32F)
            {
                var tmp = new Mat();
                gray.ConvertTo(tmp, MatType.CV_32F, 1.0 / 255.0);
                gray.Dispose();
                gray = tmp;
            }
            return gray;
        }
    }
}
