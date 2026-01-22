using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StitchingImage.Stitch_Tools
{
    public sealed class CoarseFineMatcher: PairMatching
    {
        public CoarseFineMatcher(StitchingConfig cfg) : base(cfg) { }

        public override PairResult MatchPair(string imgAPath, string imgBPath, double dxRobot, double dyRobot, double estimateDistance, Direction? directionHint = null)
        {
            var coarsecfg = _cfg.Clone();
            coarsecfg.Method = Method.Orb;
            coarsecfg.WorkMegapix = _cfg.CoarseWorkMegapix > 0 ? _cfg.CoarseWorkMegapix : _cfg.WorkMegapix;
            coarsecfg.EnforceRobotDirection = false;
            coarsecfg.PreferPerpOffsetConstraint = false;

            var finecfg = _cfg.Clone();
            finecfg.Method = Method.Orb;
            finecfg.WorkMegapix = _cfg.FineWorkMegapix > 0 ? _cfg.FineWorkMegapix : _cfg.WorkMegapix;
            finecfg.EnforceRobotDirection = true;
            finecfg.PreferPerpOffsetConstraint = true;

            PairResult coarseRst;
            using (var coarse = new ORBMatcher(coarsecfg))
            {
                coarseRst = coarse.MatchPair(imgAPath, imgBPath, dxRobot, dyRobot, estimateDistance, directionHint);
            }
            if (coarseRst?.Eval == null || coarseRst.Eval.IsMatch) return coarseRst;

            PairResult fineRst;
            using (var fine = new ORBMatcher(finecfg))
            {
                fineRst = fine.MatchPair(imgAPath,imgBPath, dxRobot, dyRobot, estimateDistance, directionHint);
            }
            if (fineRst?.Eval == null || !fineRst.Eval.IsMatch)
            {
                DisposePairResult(coarseRst);
                return fineRst;
            }
            DisposePairResult(fineRst);
            return coarseRst;
        }

        private static void DisposePairResult(PairResult result)
        {
            if (result == null) return;
            result.HFullBToA?.Dispose();
            result.MRigidBToA?.Dispose();
        }
    }
}
