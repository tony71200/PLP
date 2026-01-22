// =======================================================
// File: StitchingImage/Stitch_Tools/PairMatching.cs
// Target: .NET Framework 4.8
// NuGet: OpenCvSharp4, OpenCvSharp4.runtime.win
// =======================================================

using System;
using OpenCvSharp;
using OpenCvSharp.Features2D;

namespace StitchingImage.Stitch_Tools
{
    public enum Direction { Horizontal, Vertical }
    public enum Method { Orb, Sift, Brisk, Manual, CoarseFine }

    public sealed class StitchingConfig
    {
        public Method Method {  get; set; } = Method.CoarseFine;
        public int OrbNFeatures { get; set; } = 500;

        public double RatioTest { get; set; } = 0.75;
        public bool AllowCloseSecondBest { get; set; } = true;
        public double CloseDiff { get; set; } = 3.0;
        public int MaxHomoMatches { get; set; } = 45;

        public double WorkMegapix { get; set; } = 10.0;
        public double CoarseWorkMegapix { get; set; } = 2.0;
        public double FineWorkMegapix { get; set; } = 10.0;

        public double RoiMatchFraction { get; set; } = 0.15;
        public int RoiMinPx { get; set; } = 64;

        public double RansacThresh { get; set; } = 5.0;
        public double RansacConf { get; set; } = 0.995;
        public int RansacMaxIters { get; set; } = 4000;

        public int MinInliers { get; set; } = 12;
        public double MinInlierRatio { get; set; } = 0.25;
        public double MaxRmse { get; set; } = 10.0;
        public double MinOverlapRatio { get; set; } = 0.02;
        public double MaxAbsRotationDeg { get; set; } = 8.0;

        public bool EnforceRobotDirection { get; set; } = true;
        public double MinAbsTranslationForRobotCheck { get; set; } = 1.0;
        public double MaxPerpOffsetPx { get; set; } = 10.0;
        public bool PreferPerpOffsetConstraint { get; set; } = true;

        public double ConvertAlpha { get; set; } = 1.0;
        public double ConvertBeta { get; set; } = -15.0;
        public double ManualOffsetHorizontalTx { get; set; }
        public double ManualOffsetHorizontalTy { get; set; }
        public double ManualOffsetVerticalTx { get; set; }
        public double ManualOffsetVerticalTy { get; set; }

        public StitchingConfig Clone() => (StitchingConfig)MemberwiseClone();
    }

    public sealed class PairEval
    {
        public bool IsMatch { get; set; }
        public int NKpA { get; set; }
        public int NKpB { get; set; }
        public int NMatches { get; set; }
        public int NInliers { get; set; }
        public double InlierRatio { get; set; }
        public double Rmse { get; set; }
        public double OverlapRatio { get; set; }
        public string Reason { get; set; } = "ok";
    }

    public sealed class PairResult
    {
        public Mat HFullBToA { get; set; }   // 3x3 CV_64F  (caller disposes)
        public Mat MRigidBToA { get; set; }  // 2x3 CV_64F  (caller disposes)
        public double DThetaRad { get; set; }
        public double Tx { get; set; }
        public double Ty { get; set; }
        public PairEval Eval { get; set; }
    }

    public sealed class MatchDebugInfo : IDisposable
    {
        public Mat RoiA { get; set; }
        public Mat RoiB { get; set; }
        public KeyPoint[] KeypointsA { get; set; }
        public KeyPoint[] KeypointsB { get; set; }
        public DMatch[] RawMatches { get; set; }
        public DMatch[] FilteredMatches { get; set; }
        public DMatch[] SelectedMatches { get; set; }
        public Direction Direction { get; set; }
        public string Stage { get; set; }

        public DMatch[] GetDisplayMatches()
        {
            if (SelectedMatches != null && SelectedMatches.Length > 0)
                return SelectedMatches;
            if (FilteredMatches != null && FilteredMatches.Length > 0)
                return FilteredMatches;
            return RawMatches ?? Array.Empty<DMatch>();
        }

        public void Dispose()
        {
            RoiA?.Dispose();
            RoiB?.Dispose();
        }
    }

    public sealed class MatchPairDebugResult
    {
        public PairResult Result { get; set; }
        public MatchDebugInfo DebugInfo { get; set; }
    }

    public abstract class PairMatching : IDisposable
    {
        protected readonly StitchingConfig _cfg;
        protected Feature2D _detector;

        protected PairMatching(StitchingConfig cfg)
        {
            _cfg = cfg ?? throw new ArgumentNullException(nameof(cfg));
        }

        public abstract PairResult MatchPair(string imgAPath, string  imgBPath, 
            double dxRobot, double dyRobot, double estimateDistance, Direction? directionHint = null);

        public virtual MatchPairDebugResult MatchPairWithDebug(string imgAPath, string imgBPath,
            double dxRobot, double dyRobot, double estimateDistance, Direction? directionHint = null)
        {
            return new MatchPairDebugResult
            {
                Result = MatchPair(imgAPath, imgBPath, dxRobot, dyRobot, estimateDistance, directionHint),
                DebugInfo = null
            };
        }

        public static PairMatching CreateMatcher(StitchingConfig cfg)
        {
            if (cfg == null) throw new ArgumentNullException(nameof(cfg));

            switch (cfg.Method)
            {
                case Method.Manual:
                    return new ManualMatcher(cfg);
                case Method.Brisk:
                    return new BriskMatcher(cfg);
                case Method.CoarseFine:
                    return new CoarseFineMatcher(cfg);
                case Method.Sift:
                case Method.Orb:
                default:
                    return new ORBMatcher(cfg);
            }
        }

        public virtual void Dispose()
        {
            _detector?.Dispose();
            _detector = null;
        }

        protected bool IsRobotDirectionConsistent(Direction direction, 
            double dxRobot, double dyRobot, double tx, double ty)
        {
            if (direction == Direction.Horizontal)
            {
                if (Math.Abs(tx) < _cfg.MinAbsTranslationForRobotCheck || Math.Abs(dxRobot) < 1e-9)
                    return true;
                return Math.Sign(tx) == -Math.Sign(dxRobot);
            }

            if (Math.Abs(ty) < _cfg.MinAbsTranslationForRobotCheck || Math.Abs(dyRobot) < 1e-9)
                return true;
            return Math.Sign(ty) == -Math.Sign(dyRobot);
        }

        protected double AdjustOverlapFraction(Direction direction, double dxRobot, double dyRobot, double estimateDistance)
        {
            var baseFrac = _cfg.RoiMatchFraction;
            if (estimateDistance <= 0)
                return baseFrac;

            var actual = direction == Direction.Horizontal ? Math.Abs(dxRobot) : Math.Abs(dyRobot);
            if (actual <= 1e-9)
                return baseFrac;

            var scale = estimateDistance / actual;
            scale = Math.Max(0.35, Math.Min(3.0, scale));

            var adjusted = baseFrac * scale;
            return Math.Max(0.05, Math.Min(0.9, adjusted));
        }

        protected PairEval EvaluatePair(
            Direction direction,
            double dxRobot,
            double dyRobot,
            int nKpA,
            int nKpB,
            int nMatches,
            int nInliers,
            double inlierRatio,
            double rmse,
            double overlap,
            double dtheta,
            double tx,
            double ty)
        {
            var ev = new PairEval
            {
                NKpA = nKpA,
                NKpB = nKpB,
                NMatches = nMatches,
                NInliers = nInliers,
                InlierRatio = inlierRatio,
                Rmse = rmse,
                OverlapRatio = overlap,
                IsMatch = true,
                Reason = "ok"
            };

            if (nInliers < _cfg.MinInliers) { ev.IsMatch = false; ev.Reason = "too_few_inliers"; }
            else if (inlierRatio < _cfg.MinInlierRatio) { ev.IsMatch = false; ev.Reason = "low_inlier_ratio"; }
            else if (rmse > _cfg.MaxRmse) { ev.IsMatch = false; ev.Reason = "high_rmse"; }
            else if (overlap < _cfg.MinOverlapRatio) { ev.IsMatch = false; ev.Reason = "low_overlap"; }
            else if (Math.Abs(dtheta) > DegreesToRadians(_cfg.MaxAbsRotationDeg)) { ev.IsMatch = false; ev.Reason = "rotation_too_large"; }
            else if (_cfg.EnforceRobotDirection && !IsRobotDirectionConsistent(direction, dxRobot, dyRobot, tx, ty))
            {
                ev.IsMatch = false;
                ev.Reason = "robot_direction_mismatch";
            }

            return ev;
        }

        protected static double DegreesToRadians(double deg) => deg * Math.PI / 180.0;

        public static string ToHomoString(PairResult result)
        {
            if (result == null)
                return "tx=?\tty=?\ttheta=?";
            return $"tx:{result.Tx:0.###}\tty:{result.Ty:0.###}\ttheta:{result.DThetaRad:0.####}";
        }

        public static string ToEvalString(PairResult result)
        {
            if (result?.Eval == null)
                return "match=unknown";

            var ev = result.Eval;
            return $"match={(ev.IsMatch ? "ok" : "fail")}\treason={ev.Reason}\tinliers={ev.NInliers}/{Math.Max(1, ev.NMatches)}\tratio={ev.InlierRatio:0.###}\trmse={ev.Rmse:0.###}\toverlap={ev.OverlapRatio:0.###}";
        }
    }
}
