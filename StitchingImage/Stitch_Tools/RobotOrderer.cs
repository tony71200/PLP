using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StitchingImage.Stitch_Tools
{
    // (Connected-components + cluster rows by Y + new snake law)
    // =======================================================
    public static class RobotOrderer
    {
        public static OrderedGroupResult BuildOrdersForGroup(int groupId, ImageInfo[] images, OrderOptions opt)
        {
            if (images == null) throw new ArgumentNullException(nameof(images));
            if (images.Length == 0)
            {
                return new OrderedGroupResult
                {
                    GroupId = groupId,
                    Components = new OrderComponent[0],
                    EstimateDistance = 0.0,
                };
            }

            var (dX, dY) = EstimateTypicalStep(images);
            if (dX <= 0) dX = 1.0;
            if (dY <= 0) dY = 1.0;

            bool horizontalMove = (opt.RobotDirection == RobotDirection.Left || opt.RobotDirection == RobotDirection.Right);
            var rowTol = horizontalMove
                ? Math.Max(1e-9, opt.RowFactor * dY)
                : Math.Max(1e-9, opt.RowFactor * dX);

            var stepPrimary = horizontalMove ? dX : dY;
            var connectThrMax = Math.Max(1e-9, opt.GapFactor * stepPrimary);
            var connectThrMin = Math.Max(1e-9, 0.3 * stepPrimary);

            List<ImageInfo[]> comps;
            if (opt.ClusterOrder == ClusterOrderMode.Position)
            {
                comps = BuildComponentsByPosition(images);
            }
            else
            {
                comps = ConnectedComponents(images, connectThrMax, connectThrMin, horizontalMove);
                comps.Sort((a, b) => CompareComponents(a, b, opt));
            }

            var components = new List<OrderComponent>();
            for (int ci = 0; ci < comps.Count; ci++)
            {
                var pts = comps[ci];
                var rows = opt.ClusterOrder == ClusterOrderMode.Position
                    ? BuildRowsByPosition(pts)
                    : BuildRowsByCoordinates(pts, rowTol, opt);

                var graph = BuildGraph(rows, opt);
                components.Add(new OrderComponent
                {
                    ComponentIndex = ci,
                    Points = pts,
                    Bounds = Bounds2D.FromPoints(pts),
                    Graph = graph,
                    EstimateDistance = stepPrimary
                });
            }
                
            return new OrderedGroupResult
            {
                GroupId = groupId,
                Components = components.ToArray(),
                EstimateDistance = stepPrimary
                
            };
        }

        #region Logic in Order
        private static (double, double) EstimateTypicalStep(ImageInfo[] pts)
        {
            if (pts.Length < 2) return (0.0,0.0);

            var nearestX = new double[pts.Length];
            var nearestY = new double[pts.Length];
            for (int i = 0; i < pts.Length; i++)
            {
                double bestX = double.PositiveInfinity;
                double bestY = double.PositiveInfinity;
                var xi = pts[i].XRobot;
                var yi = pts[i].YRobot;

                for (int j = 0; j < pts.Length; j++)
                {
                    if (i == j) continue;
                    var dx = xi - pts[j].XRobot;
                    var dy = yi - pts[j].YRobot;
                    var d = Math.Sqrt(dx * dx + dy * dy);
                    if ((Math.Abs(dx) > Math.Abs(dy)) && d < bestX)
                    {
                        bestX = d;
                    }
                    else if ((Math.Abs(dx) < Math.Abs(dy)) && (d < bestY))
                    {
                        bestY = d;
                    }
                }
                
                nearestX[i] = (double.IsNaN(bestX) ||double.IsInfinity(bestX)) ? 0 : bestX;
                nearestY[i] = (double.IsNaN(bestY) ||double.IsInfinity(bestY)) ? 0 : bestY;
            }
            Array.Sort(nearestX);
            Array.Sort(nearestY);
            return (Median(nearestX), Median(nearestY));
        }

        private static double Median(double[] sorted)
        {
            if (sorted.Length == 0) return 0;
            int n = sorted.Length;
            if ((n & 1) == 1) return sorted[n / 2];
            return (sorted[(n / 2) - 1] + sorted[n / 2]) / 2.0;
        }

        private static int CompareComponents(ImageInfo[] a, ImageInfo[] b, OrderOptions opt)
        {
            var ba = Bounds2D.FromPoints(a);
            var bb = Bounds2D.FromPoints(b);

            bool horizontalMove = (opt.RobotDirection == RobotDirection.Left || opt.RobotDirection == RobotDirection.Right);

            if (horizontalMove)
            {
                bool startTop = (opt.StartCorner == StartCorner.TopLeft || opt.StartCorner == StartCorner.TopRight);
                double ya = startTop ? ba.MaxY : ba.MinY;
                double yb = startTop ? bb.MaxY : bb.MinY;
                int cmpY = startTop ? yb.CompareTo(ya) : ya.CompareTo(yb);
                if (cmpY != 0) return cmpY;

                bool startLeft = (opt.StartCorner == StartCorner.TopLeft || opt.StartCorner == StartCorner.BottomLeft);
                double xa = startLeft ? ba.MinX : ba.MaxX;
                double xb = startLeft ? bb.MinX : bb.MaxX;
                return startLeft ? xa.CompareTo(xb) : xb.CompareTo(xa);
            }

            bool startLeftPrimary = (opt.StartCorner == StartCorner.TopLeft || opt.StartCorner == StartCorner.BottomLeft);
            double xaPrimary = startLeftPrimary ? ba.MinX : ba.MaxX;
            double xbPrimary = startLeftPrimary ? bb.MinX : bb.MaxX;
            int cmpX = startLeftPrimary ? xaPrimary.CompareTo(xbPrimary) : xbPrimary.CompareTo(xaPrimary);
            if (cmpX != 0) return cmpX;

            bool startTopSecondary = (opt.StartCorner == StartCorner.TopLeft || opt.StartCorner == StartCorner.TopRight);
            double yaSecondary = startTopSecondary ? ba.MaxY : ba.MinY;
            double ybSecondary = startTopSecondary ? bb.MaxY : bb.MinY;
            return startTopSecondary ? ybSecondary.CompareTo(yaSecondary) : yaSecondary.CompareTo(ybSecondary);
        }

        private static List<ImageInfo[]> ConnectedComponents(ImageInfo[] pts, double thrMax, double thrMin, bool horizontalMove)
        {
            int n = pts.Length;
            var visited = new bool[n];
            var comps = new List<ImageInfo[]>();

            for (int i = 0; i < n; i++)
            {
                if (visited[i]) continue;

                var q = new Queue<int>();
                var idxs = new List<int>();

                visited[i] = true;
                q.Enqueue(i);

                while (q.Count > 0)
                {
                    int u = q.Dequeue();
                    idxs.Add(u);

                    var xu = pts[u].XRobot;
                    var yu = pts[u].YRobot;

                    for (int v = 0; v < n; v++)
                    {
                        if (visited[v]) continue;
                        var dx = xu - pts[v].XRobot;
                        var dy = yu - pts[v].YRobot;
                        var d = Math.Sqrt(dx * dx + dy * dy);
                        var primaryDelta = horizontalMove ? Math.Abs(dx) : Math.Abs(dy);
                        if (d <= thrMax && primaryDelta >= thrMin)
                        {
                            visited[v] = true;
                            q.Enqueue(v);
                        }
                    }
                }

                comps.Add(idxs.Select(k => pts[k]).ToArray());
            }

            return comps;
        }

        private static OrderedRow[] BuildRowsByCoordinates(ImageInfo[] pts, double rowTol, OrderOptions opt)
        {
            var rows = ClusterRowsBySecondaryAxis(pts, rowTol, opt);
            bool horizontalMove = (opt.RobotDirection == RobotDirection.Left || opt.RobotDirection == RobotDirection.Right);

            foreach (var row in rows)
            {
                row.Sort((a, b) => GetPrimaryAxisValue(a, horizontalMove)
                    .CompareTo(GetPrimaryAxisValue(b, horizontalMove)));
            }

            return ApplySnakeDirection(rows, opt);
        }

        private sealed class PositionRow
        {
            public int RowIndex { get; set; }
            public int Direction { get; set; }
            public List<ImageInfo> Items { get; } = new List<ImageInfo>();
        }

        private static List<ImageInfo[]> BuildComponentsByPosition(ImageInfo[] pts)
        {
            var rows = BuildPositionRows(pts);
            var orderBuckets = new Dictionary<int, List<PositionRow>>();

            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                var rowParity = i % 2;
                var orderIndex = row.Direction >= 0 ? rowParity : 1 - rowParity;
                if (!orderBuckets.TryGetValue(orderIndex, out var bucket))
                {
                    bucket = new List<PositionRow>();
                    orderBuckets[orderIndex] = bucket;
                }
                bucket.Add(row);
            }

            var comps = new List<ImageInfo[]>();
            foreach (var orderIndex in orderBuckets.Keys.OrderBy(x => x))
            {
                var points = orderBuckets[orderIndex]
                    .OrderBy(r => r.RowIndex)
                    .SelectMany(r => r.Items)
                    .ToArray();
                comps.Add(points);
            }

            return comps;
        }

        private static OrderedRow[] BuildRowsByPosition(ImageInfo[] pts)
        {
            var rows = BuildPositionRows(pts);
            return rows.Select((r, idx) => new OrderedRow
            {
                RowIndex = idx,
                Sequence = r.Items.ToArray()
            }).ToArray();
        }

        private static List<PositionRow> BuildPositionRows(ImageInfo[] pts)
        {
            var sorted = pts.OrderBy(p => p.ImageId).ToArray();
            var rows = new List<PositionRow>();
            PositionRow current = null;
            ImageInfo prev = null;
            int? direction = null;

            foreach (var p in sorted)
            {
                if (current == null)
                {
                    current = new PositionRow { RowIndex = rows.Count };
                    rows.Add(current);
                    current.Items.Add(p);
                    prev = p;
                    continue;
                }

                var delta = p.PositionId - prev.PositionId;
                var step = Math.Sign(delta);
                var isStep = Math.Abs(delta) == 1;
                if (direction == null && isStep)
                    direction = step;

                var sameDirection = direction == null || (isStep && step == direction.Value);

                if (!isStep || !sameDirection)
                {
                    current.Direction = direction ?? 1;
                    current = new PositionRow { RowIndex = rows.Count };
                    rows.Add(current);
                    direction = null;
                }

                current.Items.Add(p);
                prev = p;
            }

            if (current != null && current.Direction == 0)
                current.Direction = direction ?? 1;

            return rows;
        }

        private static List<List<ImageInfo>> ClusterRowsBySecondaryAxis(ImageInfo[] pts, double rowTol, OrderOptions opt)
        {
            bool horizontalMove = (opt.RobotDirection == RobotDirection.Left || opt.RobotDirection == RobotDirection.Right);
            bool startTop = (opt.StartCorner == StartCorner.TopLeft || opt.StartCorner == StartCorner.TopRight);
            bool startLeft = (opt.StartCorner == StartCorner.TopLeft || opt.StartCorner == StartCorner.BottomLeft);

            IEnumerable<ImageInfo> sorted;
            if (horizontalMove)
            {
                sorted = startTop
                    ? pts.OrderByDescending(p => p.YRobot).ThenBy(p => p.XRobot)
                    : pts.OrderBy(p => p.YRobot).ThenBy(p => p.XRobot);
            }
            else
            {
                sorted = startLeft
                    ? pts.OrderBy(p => p.XRobot).ThenByDescending(p => p.YRobot)
                    : pts.OrderByDescending(p => p.XRobot).ThenByDescending(p => p.YRobot);
            }

            var rows = new List<List<ImageInfo>>();
            foreach (var p in sorted)
            {
                if (rows.Count == 0)
                {
                    rows.Add(new List<ImageInfo> { p });
                    continue;
                }

                var last = rows[rows.Count - 1];
                var center = last.Average(x => GetSecondaryAxisValue(x, horizontalMove));
                if (Math.Abs(GetSecondaryAxisValue(p, horizontalMove) - center) <= rowTol)
                {
                    last.Add(p);
                }
                else
                {
                    rows.Add(new List<ImageInfo> { p });
                }
            }

            return rows;
        }

        private static OrderedRow[] ApplySnakeDirection(List<List<ImageInfo>> rows, OrderOptions opt)
        {
            bool forwardAscending = opt.RobotDirection == RobotDirection.Right || opt.RobotDirection == RobotDirection.Up;

            for (int r = 0; r < rows.Count; r++)
            {
                bool rowAscending = forwardAscending;
                if (r % 2 == 1) rowAscending = !rowAscending;

                if (!rowAscending)
                    rows[r].Reverse();
            }

            return rows.Select((r, idx) => new OrderedRow
            {
                RowIndex = idx,
                Sequence = r.ToArray()
            }).ToArray();
        }

        private static double GetPrimaryAxisValue(ImageInfo info, bool horizontalMove)
            => horizontalMove ? info.XRobot : info.YRobot;

        private static double GetSecondaryAxisValue(ImageInfo info, bool horizontalMove)
            => horizontalMove ? info.YRobot : info.XRobot;

        private static OrderGraph BuildGraph(OrderedRow[] rows, OrderOptions opt)
        {
            var links = new Dictionary<int, NodeLinks>();
            var stitchRows = BuildStitchRows(rows, opt);

            // HNext: chain inside each row
            for (int r = 0; r < stitchRows.Length; r++)
            {
                var seq = stitchRows[r].Sequence ?? new ImageInfo[0];
                for (int i = 0; i < seq.Length; i++)
                {
                    var id = seq[i].ImageId;
                    NodeLinks nl;
                    if (!links.TryGetValue(id, out nl))
                    {
                        nl = new NodeLinks { ImageId = id };
                        links[id] = nl;
                    }

                    nl.HNext = (i < seq.Length - 1) ? (int?)seq[i + 1].ImageId : null;
                }
            }

            // VNext:
            // - Branch: Head(row)->Head(next)
            // - Snake : Tail(row)->Head(next)
            for (int r = 0; r < stitchRows.Length - 1; r++)
            {
                var from = (opt.Mode == OrderMode.Branch) ? stitchRows[r].Head : stitchRows[r].Tail;
                var to = stitchRows[r + 1].Head;

                if (from == null || to == null) continue;

                NodeLinks nl;
                if (!links.TryGetValue(from.ImageId, out nl))
                {
                    nl = new NodeLinks { ImageId = from.ImageId };
                    links[from.ImageId] = nl;
                }
                nl.VNext = to.ImageId;
            }

            return new OrderGraph
            {
                Mode = opt.Mode,
                Rows = stitchRows,
                LinksById = links
            };
        }
        private static OrderedRow[] BuildStitchRows(OrderedRow[] rows, OrderOptions opt)
        {
            if (opt.Mode == OrderMode.Snake)
                return rows;

            bool horizontalMove = (opt.RobotDirection == RobotDirection.Left || opt.RobotDirection == RobotDirection.Right);
            bool spineLeft = (opt.StartCorner == StartCorner.TopLeft || opt.StartCorner == StartCorner.BottomLeft);
            bool spineTop = (opt.StartCorner == StartCorner.TopLeft || opt.StartCorner == StartCorner.TopRight);

            var adjusted = new OrderedRow[rows.Length];
            for (int i = 0; i < rows.Length; i++)
            {
                var seq = rows[i].Sequence?.ToArray() ?? Array.Empty<ImageInfo>();
                if (seq.Length > 1)
                {
                    var head = seq[0];
                    var tail = seq[seq.Length - 1];

                    bool headOnSpine;
                    if (horizontalMove)
                    {
                        headOnSpine = spineLeft
                            ? head.XRobot <= tail.XRobot
                            : head.XRobot >= tail.XRobot;
                    }
                    else
                    {
                        headOnSpine = spineTop
                            ? head.YRobot >= tail.YRobot
                            : head.YRobot <= tail.YRobot;
                    }

                    if (!headOnSpine)
                        Array.Reverse(seq);
                }

                adjusted[i] = new OrderedRow
                {
                    RowIndex = rows[i].RowIndex,
                    Sequence = seq
                };
            }

            return adjusted;
        }
        #endregion
        #endregion
    }

    #region class OrderFlattener
    public static class OrderFlattener
    {
        /// <summary>
        /// Flatten an OrderGraph into ordered edge lists (From, To).
        /// Snake:
        ///   - horizontal edges per row
        ///   - vertical edges Tail(row) -> Head(nextRow)
        /// Branch:
        ///   - horizontal edges per row
        ///   - vertical edges Head(row) -> Head(nextRow)
        /// </summary>
        /// 
        public static (List<int> From, List<int> To) Flatten(OrderGraph graph)
        {
            if (graph == null) throw new ArgumentNullException(nameof(graph));

            var from = new List<int>(256);
            var to = new List<int>(256);

            var rows = graph.Rows ?? Array.Empty<OrderedRow>();
            for (int r = 0; r < rows.Length; r++)
            {
                var seq = rows[r].Sequence ?? Array.Empty<ImageInfo>();
                if (seq.Length == 0) continue;

                // Horizontal edges in-row
                for (int i = 0; i < seq.Length - 1; i++)
                {
                    from.Add(seq[i].ImageId);
                    to.Add(seq[i + 1].ImageId);
                }

                // Vertical edge to next row (if any)
                if (r < rows.Length - 1)
                {
                    var nextSeq = rows[r + 1].Sequence ?? Array.Empty<ImageInfo>();
                    if (nextSeq.Length == 0) continue;

                    var headNext = rows[r + 1].Head;
                    if (headNext == null) continue;

                    if (graph.Mode == OrderMode.Branch)
                    {
                        var head = rows[r].Head;
                        if (head == null) continue;

                        from.Add(head.ImageId);
                        to.Add(headNext.ImageId);
                    }
                    else // Snake
                    {
                        var tail = rows[r].Tail;
                        if (tail == null) continue;

                        from.Add(tail.ImageId);
                        to.Add(headNext.ImageId);
                    }
                }
            }

            return (from, to);
        }

        /// <summary>
        /// If you want explicit mode selection (ignoring graph.Mode).
        /// </summary>
        public static (List<int> From, List<int> To) Flatten(OrderGraph graph, OrderMode modeOverride)
        {
            if (graph == null) throw new ArgumentNullException(nameof(graph));
            var original = graph.Mode;
            graph.Mode = modeOverride;
            try { return Flatten(graph); }
            finally { graph.Mode = original; }
        }
    }
    #endregion
}
