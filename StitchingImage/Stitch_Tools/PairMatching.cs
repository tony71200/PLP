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
    public enum Method { Orb, Sift, Brisk}

    public sealed class StitchingConfig
    {
        public Method Method {  get; set; } = Method.Orb;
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

    public abstract class PairMatching : IDisposable
    {
        protected readonly StitchingConfig _cfg;
        protected Feature2D _detector;

        protected PairMatching(StitchingConfig cfg)
        {
            _cfg = cfg ?? throw new ArgumentNullException(nameof(cfg));
        }

        public abstract PairResult MatchPair(string imgAPath, string  imgBPath, 
            double dxRobot, double dyRobot, Direction? directionHint = null);

        public void Dispose()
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
    }
}
