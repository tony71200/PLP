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

            var connectThrMax = Math.Max(1e-9, opt.GapFactor * dX);
            var connectThrMin = Math.Max(1e-9, 0.3 * dX);
            var rowTol = Math.Max(1e-9, opt.RowFactor * dX);

            List<ImageInfo[]> comps;
            if (opt.ClusterOrder == ClusterOrderMode.Position)
            {
                comps = BuildComponentsByPosition(images);
            }
            else
            {
                comps = ConnectedComponents(images, connectThrMax, connectThrMin);
                // Sort components using StartCorner and RobotDirection (rough “scan order”).
                comps.Sort((a, b) => CompareComponents(a, b, opt));
            }

            var components = new List<OrderComponent>();

            for (int ci = 0; ci < comps.Count; ci++)
            {
                var pts = comps[ci];
                OrderedRow[] rows = opt.ClusterOrder == ClusterOrderMode.Position
                    ? BuildRowsByPosition(pts)
                    : BuildRows(pts, rowTol, opt);

                var graph = BuildGraph(rows, opt.Mode);
                components.Add(new OrderComponent
                {
                    ComponentIndex = ci,
                    Points = pts,
                    Bounds = Bounds2D.FromPoints(pts),
                    Graph = graph,
                    EstimateDistance = dX
                });
            }
                
            return new OrderedGroupResult
            {
                GroupId = groupId,
                Components = components.ToArray(),
                EstimateDistance = dX
                
            };
        }

        private static int CompareComponents(ImageInfo[] a, ImageInfo[] b, OrderOptions opt)
        {
            var ba = Bounds2D.FromPoints(a);
            var bb = Bounds2D.FromPoints(b);

            // Determine primary axis order based on start corner and robot direction.
            // If robot moves horizontally, rows progress along Y; else along X.
            bool horizontalMove = (opt.RobotDirection == RobotDirection.Left || opt.RobotDirection == RobotDirection.Right);

            if (horizontalMove)
            {
                // Primary: Y (top->bottom or bottom->top)
                bool startTop = (opt.StartCorner == StartCorner.TopLeft || opt.StartCorner == StartCorner.TopRight);
                double ya = startTop ? ba.MaxY : ba.MinY;
                double yb = startTop ? bb.MaxY : bb.MinY;
                int cmpY = startTop ? yb.CompareTo(ya) : ya.CompareTo(yb);
                if (cmpY != 0) return cmpY;

                // Secondary: X (left->right or right->left)
                bool startLeft = (opt.StartCorner == StartCorner.TopLeft || opt.StartCorner == StartCorner.BottomLeft);
                double xa = startLeft ? ba.MinX : ba.MaxX;
                double xb = startLeft ? bb.MinX : bb.MaxX;
                return startLeft ? xa.CompareTo(xb) : xb.CompareTo(xa);
            }
            else
            {
                // Primary: X (left->right or right->left)
                bool startLeft = (opt.StartCorner == StartCorner.TopLeft || opt.StartCorner == StartCorner.BottomLeft);
                double xa = startLeft ? ba.MinX : ba.MaxX;
                double xb = startLeft ? bb.MinX : bb.MaxX;
                int cmpX = startLeft ? xa.CompareTo(xb) : xb.CompareTo(xa);
                if (cmpX != 0) return cmpX;

                // Secondary: Y (top->bottom or bottom->top)
                bool startTop = (opt.StartCorner == StartCorner.TopLeft || opt.StartCorner == StartCorner.TopRight);
                double ya = startTop ? ba.MaxY : ba.MinY;
                double yb = startTop ? bb.MaxY : bb.MinY;
                return startTop ? yb.CompareTo(ya) : ya.CompareTo(yb);
            }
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

        private static List<ImageInfo[]> ConnectedComponents(ImageInfo[] pts, double thrMax, double thrMin)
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
                        if (d <= thrMax && Math.Abs(dx) >= thrMin)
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

        #region v2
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
        private static OrderedRow[] BuildRows(ImageInfo[] pts, double rowTol, OrderOptions opt)
        {
            // Current scope: your examples are grid scan; rows cluster by Y, cols by X.
            // (We still keep RobotDirection/StartCorner for component ordering; within component use spine logic below.)

            // 1) cluster rows by Y (top->bottom OR bottom->top depends on StartCorner)
            bool startTop = (opt.StartCorner == StartCorner.TopLeft || opt.StartCorner == StartCorner.TopRight);
            var sorted = startTop
                ? pts.OrderByDescending(p => p.YRobot).ThenBy(p => p.XRobot).ToArray()
                : pts.OrderBy(p => p.YRobot).ThenBy(p => p.XRobot).ToArray();

            var rows = new List<List<ImageInfo>>();
            for (int i = 0; i < sorted.Length; i++)
            {
                var p = sorted[i];
                if (rows.Count == 0)
                {
                    rows.Add(new List<ImageInfo> { p });
                    continue;
                }

                var last = rows[rows.Count - 1];
                var yCenter = last.Average(x => x.YRobot);
                if (Math.Abs(p.YRobot - yCenter) <= rowTol)
                    last.Add(p);
                else
                    rows.Add(new List<ImageInfo> { p });
            }

            // 2) sort each row by X asc baseline
            foreach (var r in rows)
                r.Sort((a, b) => a.XRobot.CompareTo(b.XRobot));

            // 3) determine spine side from StartCorner
            bool spineLeft = (opt.StartCorner == StartCorner.TopLeft || opt.StartCorner == StartCorner.BottomLeft);

            // Branch: all rows same direction (head on spine side)
            // Snake : alternate direction (serpentine)
            for (int r = 0; r < rows.Count; r++)
            {
                bool wantHeadOnLeft = spineLeft;

                if (opt.Mode == OrderMode.Snake)
                {
                    // alternate head side each row for snake
                    if (r % 2 == 1) wantHeadOnLeft = !wantHeadOnLeft;
                }

                // rows are currently X asc: head=left. If want head right => reverse.
                if (!wantHeadOnLeft)
                    rows[r].Reverse();
            }

            return rows.Select((r, idx) => new OrderedRow
            {
                RowIndex = idx,
                Sequence = r.ToArray()
            }).ToArray();
        }

        private static OrderGraph BuildGraph(OrderedRow[] rows, OrderMode mode)
        {
            var links = new Dictionary<int, NodeLinks>();

            // HNext: chain inside each row
            for (int r = 0; r < rows.Length; r++)
            {
                var seq = rows[r].Sequence ?? new ImageInfo[0];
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
            for (int r = 0; r < rows.Length - 1; r++)
            {
                var from = (mode == OrderMode.Branch) ? rows[r].Head : rows[r].Tail;
                var to = rows[r + 1].Head;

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
                Mode = mode,
                Rows = rows,
                LinksById = links
            };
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
