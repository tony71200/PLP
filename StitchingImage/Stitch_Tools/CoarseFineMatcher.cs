// =======================================================
// File: StitchingImage/Stitch_Tools/CoarseFineMatcher.cs
// Target: .NET Framework 4.8
// NuGet: OpenCvSharp4, OpenCvSharp4.runtime.win
// =======================================================
using System;

namespace StitchingImage.Stitch_Tools
{
    public sealed class CoarseFineMatcher : PairMatching
    {
        public CoarseFineMatcher(StitchingConfig cfg) : base(cfg)
        {
        }

        public override PairResult MatchPair(string imgAPath, string imgBPath, double dxRobot, double dyRobot, Direction? directionHint = null)
        {
            var coarseCfg = _cfg.Clone();
            coarseCfg.WorkMegapix = _cfg.CoarseWorkMegapix > 0 ? _cfg.CoarseWorkMegapix : _cfg.WorkMegapix;
            coarseCfg.EnforceRobotDirection = false;
            coarseCfg.PreferPerpOffsetConstraint = false;

            var fineCfg = _cfg.Clone();
            fineCfg.WorkMegapix = _cfg.FineWorkMegapix > 0 ? _cfg.FineWorkMegapix : _cfg.WorkMegapix;
            fineCfg.EnforceRobotDirection = _cfg.EnforceRobotDirection;
            fineCfg.PreferPerpOffsetConstraint = _cfg.PreferPerpOffsetConstraint;

            PairResult coarseResult;
            using (var coarse = new ORBMatcher(coarseCfg))
            {
                coarseResult = coarse.MatchPair(imgAPath, imgBPath, dxRobot, dyRobot, directionHint);
            }

            if (coarseResult?.Eval == null || !coarseResult.Eval.IsMatch)
                return coarseResult;

            PairResult fineResult;
            using (var fine = new ORBMatcher(fineCfg))
            {
                fineResult = fine.MatchPair(imgAPath, imgBPath, dxRobot, dyRobot, directionHint);
            }

            if (fineResult?.Eval != null && fineResult.Eval.IsMatch)
            {
                DisposePairResult(coarseResult);
                return fineResult;
            }

            DisposePairResult(fineResult);
            return coarseResult;
        }

        private static void DisposePairResult(PairResult result)
        {
            if (result == null) return;
            result.HFullBToA?.Dispose();
            result.MRigidBToA?.Dispose();
        }
    }
}
