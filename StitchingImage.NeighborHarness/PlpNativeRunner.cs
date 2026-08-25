using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using OpenCvSharp;
using StitchingImage.NeighborHarness.Contracts;
using StitchingImage.Stitch_Tools.Matcher;
using StitchingImage.Stitch_Tools.Utils;

namespace StitchingImage.NeighborHarness
{
    /// <summary>
    /// Drives PLP's real production Pyramid Phase Correlation matcher (PairMatching.CreateMatcher +
    /// MatchPair) for one AlignmentCase, using the exact config/argument shape that
    /// OffsetPreviewControl's Auto preview path uses. Never adds accept/reject policy of its own --
    /// that belongs to a later task's verdict logic, not here.
    /// </summary>
    public static class PlpNativeRunner
    {
        public static NativeRunResult Run(AlignmentCase testCase)
        {
            if (testCase == null) throw new ArgumentNullException(nameof(testCase));

            var config = new StitchingConfig
            {
                Method = Method.PyramidPhaseMatcher,
                PhaseCorrFractionW = testCase.OverlapFractionX,
                PhaseCorrFractionH = testCase.OverlapFractionY,
                WorkMegapix = 10.0,
                RoiMinPx = 64,
                PhaseCorrMinResponse = 0.1,
                EnforceRobotDirection = true
            };

            var sw = Stopwatch.StartNew();
            using (var matcher = PairMatching.CreateMatcher(config))
            using (var pair = new OwnedPairResult(matcher.MatchPair(
                testCase.ReferenceImagePath,
                testCase.MovingImagePath,
                +1.0, 0.0, 4025.0, 0.0, Direction.Horizontal)))
            {
                sw.Stop();
                return MapResult(testCase, pair.Value, config, sw.Elapsed.TotalMilliseconds);
            }
        }

        private static NativeRunResult MapResult(AlignmentCase testCase, PairResult pair, StitchingConfig config, double processingMilliseconds)
        {
            var nativeSuccess = pair?.Eval != null && pair.Eval.IsMatch;

            return new NativeRunResult
            {
                SchemaVersion = "1.0",
                CaseId = testCase.CaseId,
                Implementation = "PLP",
                Profile = "OffsetPreview",
                TransformDirection = testCase.TransformDirection,
                NativeSuccess = nativeSuccess,
                NativeFailureReason = nativeSuccess ? null : DescribeFailure(pair),
                ManifestExpectedTx = testCase.ExpectedTx,
                ManifestExpectedTy = testCase.ExpectedTy,
                // PLP's OffsetPreview Auto path has no CreateContext-equivalent crop-adjusted
                // expectation; the runner-expected value is the raw manifest expectation, same as
                // GerberViewer's Ablation.DirectBorderRoi profile does when it bypasses CreateContext.
                RunnerExpectedTx = testCase.ExpectedTx,
                RunnerExpectedTy = testCase.ExpectedTy,
                // PairResult only exposes the final full-image-space Tx/Ty, not an intermediate
                // ROI-local value, so there is no PLP-side equivalent to report here.
                RoiLocalTx = double.NaN,
                RoiLocalTy = double.NaN,
                PredictedTx = nativeSuccess ? pair.Tx : double.NaN,
                PredictedTy = nativeSuccess ? pair.Ty : double.NaN,
                GroundTruthTx = testCase.GroundTruthTx,
                GroundTruthTy = testCase.GroundTruthTy,
                ReferenceRoi = null,
                MovingRoi = null,
                EffectiveConfig = BuildEffectiveConfig(config),
                Diagnostics = BuildDiagnostics(pair),
                ProcessingMilliseconds = processingMilliseconds,
            };
        }

        private static Dictionary<string, string> BuildEffectiveConfig(StitchingConfig config)
        {
            return new Dictionary<string, string>
            {
                { "Method", config.Method.ToString() },
                { "PhaseCorrFractionW", config.PhaseCorrFractionW.ToString("R", CultureInfo.InvariantCulture) },
                { "PhaseCorrFractionH", config.PhaseCorrFractionH.ToString("R", CultureInfo.InvariantCulture) },
                { "RoiMinPx", config.RoiMinPx.ToString(CultureInfo.InvariantCulture) },
                { "WorkMegapix", config.WorkMegapix.ToString("R", CultureInfo.InvariantCulture) },
                { "PhaseCorrMinResponse", config.PhaseCorrMinResponse.ToString("R", CultureInfo.InvariantCulture) },
                { "EnforceRobotDirection", config.EnforceRobotDirection ? "true" : "false" },
                { "AssemblyVersion", typeof(PlpNativeRunner).Assembly.GetName().Version.ToString() },
                { "StitchingImageAssemblyVersion", typeof(PairMatching).Assembly.GetName().Version.ToString() },
                { "OpenCvSharpAssemblyVersion", typeof(Mat).Assembly.GetName().Version.ToString() },
            };
        }

        private static Dictionary<string, string> BuildDiagnostics(PairResult pair)
        {
            var copy = new Dictionary<string, string>();
            if (pair?.Diagnostics == null) return copy;
            foreach (var entry in pair.Diagnostics) copy[entry.Key] = entry.Value;
            return copy;
        }

        private static string DescribeFailure(PairResult pair)
        {
            if (pair?.Eval == null) return "no_match_result";
            return pair.Eval.Reason;
        }

        /// <summary>
        /// Owns the native Mats returned by MatchPair (PairResult.HFullBToA / MRigidBToA are
        /// documented "caller disposes") so PlpNativeRunner never leaks OpenCV handles across the
        /// process-isolated harness run.
        /// </summary>
        private sealed class OwnedPairResult : IDisposable
        {
            public OwnedPairResult(PairResult value) { Value = value; }
            public PairResult Value { get; private set; }

            public void Dispose()
            {
                if (Value == null) return;
                Value.HFullBToA?.Dispose();
                Value.MRigidBToA?.Dispose();
                Value = null;
            }
        }
    }
}
