using System;
using System.IO;
using StitchingImage.NeighborHarness.Serialization;

namespace StitchingImage.NeighborHarness
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            if (args == null || args.Length == 0)
            {
                Console.Error.WriteLine("Usage: StitchingImage.NeighborHarness.exe <self-test|run> [options]");
                return 1;
            }

            var command = args[0];
            switch (command)
            {
                case "self-test":
                    return RunSelfTest(args);
                case "run":
                    return RunCase(args);
                default:
                    Console.Error.WriteLine("Unknown command: " + command);
                    return 1;
            }
        }

        private static int RunSelfTest(string[] args)
        {
            var casePath = GetOptionValue(args, "--case");
            if (string.IsNullOrEmpty(casePath))
            {
                Console.Error.WriteLine("Missing required option: --case <path>");
                return 1;
            }

            try
            {
                SelfTests.RunAll(casePath);
                Console.WriteLine("Self-test passed.");
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("self-test failed: " + ex.Message);
                return 1;
            }
        }

        private static int RunCase(string[] args)
        {
            var casePath = GetOptionValue(args, "--case");
            var outputDirectory = GetOptionValue(args, "--output");

            if (string.IsNullOrEmpty(casePath))
            {
                Console.Error.WriteLine("Missing required option: --case <path>");
                return 1;
            }
            if (string.IsNullOrEmpty(outputDirectory))
            {
                Console.Error.WriteLine("Missing required option: --output <dir>");
                return 1;
            }

            try
            {
                var testCase = JsonFile.ReadCase(casePath);
                testCase.Validate();

                var result = PlpNativeRunner.Run(testCase);

                Directory.CreateDirectory(outputDirectory);
                var resultPath = Path.Combine(outputDirectory, "result.json");
                JsonFile.WriteResult(resultPath, result);

                Console.WriteLine("CaseId: " + result.CaseId);
                Console.WriteLine("Implementation: " + result.Implementation);
                Console.WriteLine("Profile: " + result.Profile);
                Console.WriteLine("NativeSuccess: " + result.NativeSuccess);
                if (!result.NativeSuccess)
                    Console.WriteLine("NativeFailureReason: " + result.NativeFailureReason);
                Console.WriteLine("PredictedTx=" + result.PredictedTx + " PredictedTy=" + result.PredictedTy);
                Console.WriteLine("Result written to: " + resultPath);
                // Execution infrastructure succeeded (case loaded, native path ran, result recorded)
                // regardless of whether the native match itself succeeded -- verdict policy belongs
                // to a later task, not here.
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("run failed: " + ex.Message);
                return 1;
            }
        }

        private static string GetOptionValue(string[] args, string optionName)
        {
            for (var i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], optionName, StringComparison.Ordinal))
                {
                    return args[i + 1];
                }
            }

            return null;
        }
    }
}
