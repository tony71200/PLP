using System;

namespace StitchingImage.Stitch_Tools
{
    public sealed class BriskMatcher : PairMatching
    {
        private readonly ORBMatcher _inner;

        public BriskMatcher(StitchingConfig cfg) : base(cfg)
        {
            if (cfg == null) throw new ArgumentNullException(nameof(cfg));
            var briskCfg = cfg.Clone();
            briskCfg.Method = Method.Brisk;
            _inner = new ORBMatcher(briskCfg);
        }

        public override PairResult MatchPair(string imgAPath, string imgBPath, double dxRobot, double dyRobot, double estimateDistX, double estimateDistY, Direction? directionHint = null)
            => _inner.MatchPair(imgAPath, imgBPath, dxRobot, dyRobot, estimateDistX, estimateDistY, directionHint);

        public override MatchPairDebugResult MatchPairWithDebug(string imgAPath, string imgBPath, double dxRobot, double dyRobot, double estimateDistX, double estimateDistY, Direction? directionHint = null)
            => _inner.MatchPairWithDebug(imgAPath, imgBPath, dxRobot, dyRobot, estimateDistX, estimateDistY, directionHint);

        public override void Dispose()
        {
            _inner?.Dispose();
            base.Dispose();
        }
    }
}
