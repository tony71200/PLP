using System;
using StitchingImage.NeighborHarness.Serialization;

namespace StitchingImage.NeighborHarness
{
    /// <summary>
    /// Minimal, dependency-free self-test entry point (no NUnit/xUnit/MSTest, per project convention).
    /// Throws on the first failed assertion; the caller (Program.Main) reports pass/fail.
    /// </summary>
    public static class SelfTests
    {
        public static void RunAll(string casePath)
        {
            var testCase = JsonFile.ReadCase(casePath);
            testCase.Validate();
            AssertNear(4126.9997651962713, testCase.GroundTruthTx, 1e-12, "ground truth tx");
            AssertNear(101.9997651962713, testCase.GroundTruthTx - testCase.ExpectedTx, 1e-12, "manifest correction tx");
            AssertEqual("MovingToReference", testCase.TransformDirection, "direction");
        }

        private static void AssertNear(double expected, double actual, double tolerance, string label)
        {
            var diff = Math.Abs(expected - actual);
            if (diff > tolerance)
            {
                throw new InvalidOperationException(string.Format(
                    "Self-test failed [{0}]: expected {1:R}, got {2:R} (diff {3:R} > tolerance {4:R})",
                    label, expected, actual, diff, tolerance));
            }
        }

        private static void AssertEqual(string expected, string actual, string label)
        {
            if (!string.Equals(expected, actual, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(string.Format(
                    "Self-test failed [{0}]: expected \"{1}\", got \"{2}\"", label, expected, actual));
            }
        }
    }
}
