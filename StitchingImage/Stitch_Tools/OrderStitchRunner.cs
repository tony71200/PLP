// =======================================================
// File: StitchingImage/Stitch_Tools/OrderStitchRunner.cs
// .NET Framework 4.8
// OpenCvSharp4 4.11.0.20250507
// =======================================================
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Controls;
using OpenCvSharp;

namespace StitchingImage.Stitch_Tools
{
    public enum EdgeDir { Horizontal, Vertical }

    public sealed class EdgeTransform : IDisposable
    {
        // Directed edge: A -> B, stored transform maps B -> A
        public int AId { get; set; }
        public int BId { get; set; }
        public EdgeDir Direction { get; set; }

        public bool Ok { get; set; }
        public bool UsedFallback { get; set; }
        public string Reason { get; set; } = "ok";

        public Mat HBToA_Full { get; set; }   // 3x3 CV_64F
        public Mat MRigidBToA { get; set; }   // 2x3 CV_64F

        public double Tx { get; set; }
        public double Ty { get; set; }
        public double ThetaRad { get; set; }

        public double MatchMs { get; set; }

        public void Dispose()
        {
            HBToA_Full?.Dispose();
            MRigidBToA?.Dispose();
            HBToA_Full = null;
            MRigidBToA = null;
        }
    }

    public sealed class StitchRunConfig
    {
        // Matching
        public StitchingConfig MatchCfg { get; set; } = new StitchingConfig();

        // Compose
        public double ComposeMegapix { get; set; } = 10.0;
        public double MaxCanvasMegapix { get; set; } = 250.0;
        public bool UseRigidForGlobal { get; set; } = true; // true => use MRigidBToA if Ok else H

        // Python-like fallback offsets (dy_off, dx_off)
        public (double DyOff, double DxOff) FallbackOffsetHorizontal { get; set; } = (-15.0, -339.0);
        public (double DyOff, double DxOff) FallbackOffsetVertical { get; set; } = (-311.0, -13.0);
    }

    public sealed class OrderRunResult : IDisposable
    {
        public IReadOnlyList<EdgeTransform> EdgeTransforms { get; set; }
        public double MatchingMs { get; set; }
        public double StitchingMs { get; set; }
        public string OutputPath { get; set; }

        public void Dispose()
        {
            if (EdgeTransforms == null) return;
            foreach (var e in EdgeTransforms) e.Dispose();
        }
    }
    public static class OrderStitchRunner
    {
        // ---------------------------
        // 1) TEST 1 ORDER: matching time + stitching time
        // ---------------------------
        public static OrderRunResult TestOneComponentAndStitch(OrderComponent comp, StitchRunConfig cfg, string outputPath)
        {
            if (comp == null) throw new ArgumentNullException(nameof(comp));
            if (cfg == null) throw new ArgumentNullException(nameof(cfg));
            if (comp.Graph == null) throw new ArgumentException("Component.Graph is null.");
            if (comp.Points == null || comp.Points.Length == 0) throw new ArgumentException("Component.Points empty.");
            if (string.IsNullOrWhiteSpace(outputPath)) throw new ArgumentNullException(nameof(outputPath));

            var nodes = comp.Points.ToDictionary(p => p.ImageId);
            var edges = EnumerateEdges(comp.Graph).ToList();
            if (edges.Count == 0) throw new InvalidOperationException("Graph has no edges (HNext/VNext).");

            var edgeResults = new List<EdgeTransform>(edges.Count);

            var swMatchTotal = Stopwatch.StartNew();
            using (var matcher = new PairMatcher(cfg.MatchCfg))
            {
                foreach (var e in edges)
                {
                    var swEdge = Stopwatch.StartNew();

                    var a = nodes[e.AId];
                    var b = nodes[e.BId];

                    var dx = b.XRobot - a.XRobot;
                    var dy = b.YRobot - a.YRobot;

                    try
                    {
                        var pr = matcher.MatchPair(
                            a.FilePath,
                            b.FilePath,
                            dxRobot: dx,
                            dyRobot: dy,
                            directionHint: (e.Direction == EdgeDir.Horizontal ? Direction.Horizontal : Direction.Vertical));

                        swEdge.Stop();

                        var ok = pr?.Eval != null && pr.Eval.IsMatch;

                        if (!ok)
                        {
                            pr?.HFullBToA?.Dispose();
                            pr?.MRigidBToA?.Dispose();
                        }

                        edgeResults.Add(new EdgeTransform
                        {
                            AId = e.AId,
                            BId = e.BId,
                            Direction = e.Direction,
                            Ok = ok,
                            UsedFallback = false,
                            Reason = ok ? "ok" : (pr?.Eval?.Reason ?? "match_fail"),
                            HBToA_Full = ok ? pr.HFullBToA : null,
                            MRigidBToA = ok ? pr.MRigidBToA : null,
                            Tx = pr?.Tx ?? 0,
                            Ty = pr?.Ty ?? 0,
                            ThetaRad = pr?.DThetaRad ?? 0,
                            MatchMs = swEdge.Elapsed.TotalMilliseconds
                        });
                    }
                    catch (Exception ex)
                    {
                        swEdge.Stop();
                        edgeResults.Add(new EdgeTransform
                        {
                            AId = e.AId,
                            BId = e.BId,
                            Direction = e.Direction,
                            Ok = false,
                            UsedFallback = false,
                            Reason = "exception:" + ex.GetType().Name,
                            HBToA_Full = null,
                            MRigidBToA = null,
                            MatchMs = swEdge.Elapsed.TotalMilliseconds
                        });
                    }
                }
            }
            swMatchTotal.Stop();

            var swStitch = Stopwatch.StartNew();
            StitchingImage(comp, edgeResults, cfg, outputPath);
            swStitch.Stop();

            return new OrderRunResult
            {
                EdgeTransforms = edgeResults,
                MatchingMs = swMatchTotal.Elapsed.TotalMilliseconds,
                StitchingMs = swStitch.Elapsed.TotalMilliseconds,
                OutputPath = outputPath
            };
        }

        // ---------------------------
        // 2) STITCHING IMAGE: input graphOrder + list homography
        // - if edge not ok -> fallback offset (python-like)
        // - matching time NOT included here
        // ---------------------------

        public static void StitchingImage(OrderComponent comp, IReadOnlyList<EdgeTransform> transforms, StitchRunConfig cfg, string outPath)
        {
            if (comp == null) throw new ArgumentNullException(nameof(comp));
            if (transforms == null) throw new ArgumentNullException(nameof(transforms));
            if (cfg == null) throw new ArgumentNullException(nameof(cfg));
            if (string.IsNullOrWhiteSpace(outPath)) throw new ArgumentNullException(nameof(outPath));
            if (comp.Graph == null) throw new ArgumentException("Component.Graph is null.");
            if (comp.Points == null || comp.Points.Length == 0) throw new ArgumentException("Component.Points empty.");

            Directory.CreateDirectory(Path.GetDirectoryName(outPath) ?? ".");

            var nodes = comp.Points.ToDictionary(p => p.ImageId);

            var rootId = GuessRootId(comp.Graph, nodes);
            if (!nodes.ContainsKey(rootId)) rootId = nodes.Keys.Min();

            // adjacency from AId -> list of (BId,dir)
            var adj = EnumerateEdges(comp.Graph)
                .GroupBy(e => e.AId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var tfByEdge = transforms.ToDictionary(t => (t.AId, t.BId), t => t);

            // PoseFull[id] = H_img_to_root (3x3 CV_64F)
            var poseFull = new Dictionary<int, Mat> { [rootId] = Eye3x3() };
            var q = new Queue<int>();
            q.Enqueue(rootId);

            double prevTheta = 0.0;

            while (q.Count > 0)
            {
                var aId = q.Dequeue();
                var aInfo = nodes[aId];

                if (!adj.TryGetValue(aId, out var outs)) continue;

                var Ha = poseFull[aId];
                var thetaA = ThetaFromH(Ha);
                if (Math.Abs(thetaA) > 1e-9) prevTheta = thetaA;

                foreach (var e in outs)
                {
                    var bId = e.BId;
                    if (poseFull.ContainsKey(bId)) continue;

                    var bInfo = nodes[bId];
                    var dx = bInfo.XRobot - aInfo.XRobot;
                    var dy = bInfo.YRobot - aInfo.YRobot;

                    Mat HBToA = null;
                    bool usedFallback = false;

                    if (tfByEdge.TryGetValue((aId, bId), out var t) && t.Ok)
                    {
                        if (cfg.UseRigidForGlobal && t.MRigidBToA != null && !t.MRigidBToA.Empty())
                            HBToA = ToHomography(t.MRigidBToA);
                        else
                            HBToA = t.HBToA_Full.Clone();

                        prevTheta = t.ThetaRad;
                    }
                    else
                    {
                        usedFallback = true;
                        var aSize = EstimateOriginalSize(aInfo.FilePath);
                        HBToA = FallbackBToA(e.Direction, aSize, prevTheta, dx, dy, cfg);
                    }

                    poseFull[bId] = (Ha * HBToA).ToMat();
                    HBToA.Dispose();

                    if (usedFallback && tfByEdge.TryGetValue((aId, bId), out var t2))
                        t2.UsedFallback = true;

                    q.Enqueue(bId);
                }
            }

            // Compose scale
            var rootSize = EstimateOriginalSize(nodes[rootId].FilePath);
            var composeScale = TargetMegapixScale(rootSize, cfg.ComposeMegapix);
            composeScale = Clamp01(composeScale);

            // Scale poses: H' = S * H * S^{-1}
            using (var S = ScaleMat(composeScale))
            using (var SInv = ScaleMat(1.0 / composeScale))
            {
                var pose = new Dictionary<int, Mat>(poseFull.Count);
                foreach (var kv in poseFull)
                {
                    using (var tmp = (S * kv.Value).ToMat())
                        pose[kv.Key] = (tmp * SInv).ToMat();
                }

                // Canvas bounds
                double minx = double.PositiveInfinity, miny = double.PositiveInfinity;
                double maxx = double.NegativeInfinity, maxy = double.NegativeInfinity;

                foreach (var kv in pose)
                {
                    var id = kv.Key;
                    var sizeFull = EstimateOriginalSize(nodes[id].FilePath);

                    var w = sizeFull.Width * composeScale;
                    var h = sizeFull.Height * composeScale;

                    var corners = new[]
                    {
                        new Point2d(0,0),
                        new Point2d(w,0),
                        new Point2d(w,h),
                        new Point2d(0,h),
                    };

                    foreach (var c in corners)
                    {
                        var p = ApplyH(kv.Value, c);
                        if (p.X < minx) minx = p.X;
                        if (p.Y < miny) miny = p.Y;
                        if (p.X > maxx) maxx = p.X;
                        if (p.Y > maxy) maxy = p.Y;
                    }
                }
                var check1 = double.IsInfinity(minx);
                var check2 = double.IsInfinity(maxx);
                var check3 = double.IsInfinity(miny);
                var check4 = double.IsInfinity(maxy);
                //if (!double.IsInfinity(minx) || !double.IsInfinity(miny) || !double.IsInfinity(maxx) || !double.IsInfinity(maxy))
                //    throw new InvalidOperationException("Invalid canvas bounds.");

                var pad = 0;
                minx -= pad; miny -= pad;
                maxx += pad; maxy += pad;

                var canvasW0 = (int)Math.Ceiling(maxx - minx);
                var canvasH0 = (int)Math.Ceiling(maxy - miny);

                var scaleCanvas = TargetMegapixScale(new Size(canvasW0, canvasH0), cfg.MaxCanvasMegapix);
                scaleCanvas = Clamp01(scaleCanvas);

                var canvasW = Math.Max(1, (int)Math.Round(canvasW0 * scaleCanvas));
                var canvasH = Math.Max(1, (int)Math.Round(canvasH0 * scaleCanvas));

                using (var T = Eye3x3())
                using (var canvas = new Mat(canvasH, canvasW, MatType.CV_8UC3, Scalar.All(0)))
                {
                    T.Set<double>(0, 2, -minx * scaleCanvas);
                    T.Set<double>(1, 2, -miny * scaleCanvas);

                    var readScale = composeScale * scaleCanvas;

                    foreach (var kv in pose)
                    {
                        var id = kv.Key;
                        var path = nodes[id].FilePath;

                        using (var img = ReadForScale(path, readScale))
                        using (var H = (T * kv.Value).ToMat())
                        using (var warped = new Mat())
                        using (var mask = new Mat(img.Rows, img.Cols, MatType.CV_8UC1, Scalar.All(255)))
                        using (var maskWarped = new Mat())
                        {
                            Cv2.WarpPerspective(img, warped, H, new Size(canvasW, canvasH),
                                InterpolationFlags.Linear, BorderTypes.Constant, Scalar.All(0));

                            Cv2.WarpPerspective(mask, maskWarped, H, new Size(canvasW, canvasH),
                                InterpolationFlags.Nearest, BorderTypes.Constant, Scalar.All(0));

                            warped.CopyTo(canvas, maskWarped);
                        }
                    }

                    Cv2.ImWrite(outPath, canvas);
                }

                foreach (var m in pose.Values) m.Dispose();
            }

            foreach (var m in poseFull.Values) m.Dispose();
        }

        // -------------------------------------------------------
        // Internal: enumerate edges from LinksById (NO new graph types)
        // -------------------------------------------------------
        private static IEnumerable<(int AId, int BId, EdgeDir Direction)> EnumerateEdges(OrderGraph graph)
        {
            if (graph?.LinksById == null) yield break;

            foreach (var kv in graph.LinksById)
            {
                var a = kv.Key;
                var link = kv.Value;

                if (link?.HNext.HasValue == true)
                    yield return (a, link.HNext.Value, EdgeDir.Horizontal);

                if (link?.VNext.HasValue == true)
                    yield return (a, link.VNext.Value, EdgeDir.Vertical);
            }
        }

        private static int GuessRootId(OrderGraph graph, Dictionary<int, ImageInfo> nodes)
        {
            var head = graph?.Rows?.FirstOrDefault()?.Head;
            if (head != null) return head.ImageId;
            return nodes.Keys.Min();
        }

        // ---------------------------
        // Fallback transform B->A (3x3 full)
        // - matches python idea: use (dy_off, dx_off) + image width/height
        // ---------------------------

        private static Mat FallbackBToA(EdgeDir dir, Size aSize, double prevTheta, double dx, double dy, StitchRunConfig cfg)
        {
            var w = (double)aSize.Width;
            var h = (double)aSize.Height;

            double tx, ty;

            if (dir == EdgeDir.Horizontal)
            {
                var (dyOff, dxOff) = cfg.FallbackOffsetHorizontal;
                var stepX = w + dxOff;
                var stepY = dyOff;

                tx = (dx > 0) ? stepX : -stepX;
                ty = stepY;
            }
            else
            {
                var (dyOff, dxOff) = cfg.FallbackOffsetVertical;
                var stepX = dxOff;
                var stepY = h + dyOff;

                ty = (dy < 0) ? -stepY : stepY;
                tx = stepX;
            }

            using (var M = RigidFromThetaTxTy(prevTheta, tx, ty))
                return ToHomography(M);
        }

        // -------------------------------------------------------
        // Low-RAM IO: read reduced + residual resize to scale
        // -------------------------------------------------------
        private static Mat ReadForScale(string path, double desiredScale)
        {
            desiredScale = Clamp01(desiredScale);
            var (mode, factor) = SelectReducedMode(desiredScale);

            using (var tmp = Cv2.ImRead(path, mode))
            {
                if (tmp.Empty()) throw new FileNotFoundException("Cannot read image", path);

                var eff = 1.0 / factor;
                var residual = Clamp01(desiredScale / eff);

                if (Math.Abs(residual - 1.0) < 1e-9)
                    return tmp.Clone();

                var dst = new Mat();
                Cv2.Resize(tmp, dst,
                    new Size(Math.Max(1, (int)Math.Round(tmp.Cols * residual)),
                             Math.Max(1, (int)Math.Round(tmp.Rows * residual))),
                    0, 0, InterpolationFlags.Area);
                return dst;
            }
        }

        private static (ImreadModes mode, int reductionFactor) SelectReducedMode(double desiredScale)
        {
            if (desiredScale <= 0.18) return (ImreadModes.ReducedColor8, 8);
            if (desiredScale <= 0.35) return (ImreadModes.ReducedColor4, 4);
            if (desiredScale <= 0.70) return (ImreadModes.ReducedColor2, 2);
            return (ImreadModes.Color, 1);
        }

        private static Size EstimateOriginalSize(string path)
        {
            using (var m8 = Cv2.ImRead(path, ImreadModes.ReducedGrayscale8))
                if (!m8.Empty()) return new Size(m8.Cols * 8, m8.Rows * 8);
            using (var m4 = Cv2.ImRead(path, ImreadModes.ReducedGrayscale4))
                if (!m4.Empty()) return new Size(m4.Cols * 4, m4.Rows * 4);
            using (var m2 = Cv2.ImRead(path, ImreadModes.ReducedGrayscale2))
                if (!m2.Empty()) return new Size(m2.Cols * 2, m2.Rows * 2);
            using (var g = Cv2.ImRead(path, ImreadModes.Grayscale))
                if (!g.Empty()) return new Size(g.Cols, g.Rows);
            return new Size(0, 0);
        }

        private static double TargetMegapixScale(Size size, double targetMp)
        {
            var area = (double)size.Width * size.Height;
            var targetPix = Math.Max(1.0, targetMp * 1_000_000.0);
            var s = Math.Sqrt(targetPix / Math.Max(1.0, area));
            return Clamp01(s);
        }

        private static double Clamp01(double v) => Math.Max(1e-6, Math.Min(1.0, v));

        // -------------------------------------------------------
        // Math helpers (OpenCvSharp4.11 safe)
        // -------------------------------------------------------
        private static Mat Eye3x3()
        {
            var m = new Mat(3, 3, MatType.CV_64FC1);
            m.Set<double>(0, 0, 1); m.Set<double>(0, 1, 0); m.Set<double>(0, 2, 0);
            m.Set<double>(1, 0, 0); m.Set<double>(1, 1, 1); m.Set<double>(1, 2, 0);
            m.Set<double>(2, 0, 0); m.Set<double>(2, 1, 0); m.Set<double>(2, 2, 1);
            return m;
        }

        private static Mat ScaleMat(double s)
        {
            var m = Eye3x3();
            m.Set<double>(0, 0, s);
            m.Set<double>(1, 1, s);
            return m;
        }

        private static Point2d ApplyH(Mat H, Point2d p)
        {
            var x = p.X; var y = p.Y;
            var X = H.At<double>(0, 0) * x + H.At<double>(0, 1) * y + H.At<double>(0, 2);
            var Y = H.At<double>(1, 0) * x + H.At<double>(1, 1) * y + H.At<double>(1, 2);
            var Z = H.At<double>(2, 0) * x + H.At<double>(2, 1) * y + H.At<double>(2, 2);
            Z = Math.Max(1e-12, Z);
            return new Point2d(X / Z, Y / Z);
        }

        private static double ThetaFromH(Mat H)
        {
            var r10 = H.At<double>(1, 0);
            var r00 = H.At<double>(0, 0);
            return Math.Atan2(r10, r00);
        }

        private static Mat RigidFromThetaTxTy(double theta, double tx, double ty)
        {
            var c = Math.Cos(theta);
            var s = Math.Sin(theta);

            var M = new Mat(2, 3, MatType.CV_64FC1);
            M.Set<double>(0, 0, c); M.Set<double>(0, 1, -s); M.Set<double>(0, 2, tx);
            M.Set<double>(1, 0, s); M.Set<double>(1, 1, c); M.Set<double>(1, 2, ty);
            return M;
        }

        private static Mat ToHomography(Mat M2x3)
        {
            var H = Eye3x3();
            H.Set<double>(0, 0, M2x3.At<double>(0, 0));
            H.Set<double>(0, 1, M2x3.At<double>(0, 1));
            H.Set<double>(0, 2, M2x3.At<double>(0, 2));
            H.Set<double>(1, 0, M2x3.At<double>(1, 0));
            H.Set<double>(1, 1, M2x3.At<double>(1, 1));
            H.Set<double>(1, 2, M2x3.At<double>(1, 2));
            return H;
        }
    }
}
