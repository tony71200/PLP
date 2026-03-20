using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StitchingImage.Stitch_Tools.RobotManager;

namespace StitchingImage.Stitch_Tools.DesignControls
{
    public partial class PathCanvasControl : UserControl
    {
        private OrderedGroupResult _data;
        private readonly Font _labelFont = new Font("Segoe UI", 9f, FontStyle.Regular);
        private readonly Font _axisFont = new Font("Segoe UI", 8f, FontStyle.Regular);
        private bool _hideAxes;
        public PathCanvasControl()
        {
            InitializeComponent();
            SetStyle(ControlStyles.AllPaintingInWmPaint 
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw
                | ControlStyles.UserPaint, true);
        }

        public void SetHideAxesWhenNoCoordinates(bool hideAxes)
        {
            _hideAxes = hideAxes;
            Invalidate();
        }

        public void SetData(OrderedGroupResult data)
        {
            _data = data;
            UpdateTraversalStatus();
            Invalidate();
        }

// [Codex] [Change time: 260319] [Restructure paint pipeline and add separated Zigzag/layout vs stitching arrows]
//        protected override void OnPaint(PaintEventArgs e)
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            if (_data == null || _data.Components == null || _data.Components.Length == 0)
            {
                using (var br = new SolidBrush(Color.FromArgb(160, Color.Black)))
                {
                    g.DrawString("No data", _labelFont, br, 10, 10);
                    return;
                }
            }

            var allPts = _data.Components.SelectMany(c => c.Points).ToArray();
// [Codex] [Change time: 260320] [Drive visualization from inferred physical/traversal rows instead of implicit normalized row order]
//            var hasMissingLayoutData = allPts.Any(p => !p.PositionId.HasValue || double.IsNaN(p.XRobot) || double.IsNaN(p.YRobot));
//            var useVirtualLayout = hasMissingLayoutData;
//            var virtualCoords = useVirtualLayout ? BuildVirtualCoordinates(_data.Components) : new Dictionary<int, PointF>();
            var hasMissingLayoutData = allPts.Any(p => double.IsNaN(p.XRobot) || double.IsNaN(p.YRobot));
            var useVirtualLayout = hasMissingLayoutData;
            var componentVisuals = _data.Components
                .OrderBy(c => c.ComponentIndex)
                .Select(c => BuildComponentVisualization(c, useVirtualLayout))
                .ToArray();
            var virtualCoords = useVirtualLayout
                ? BuildVirtualCoordinates(componentVisuals)
                : new Dictionary<int, PointF>();
            var bounds = useVirtualLayout
                ? ComputeVirtualBounds(allPts, virtualCoords)
                : Bounds2D.FromPoints(allPts);

            float padLeft = 58f;   // extra for Y axis labels
            float statusStripHeight = statusStripTraversal?.Visible == true ? statusStripTraversal.Height : 0f;
            float padBottom = 46f + statusStripHeight; // extra for X axis labels + status strip
            float padTop = 20f;
            float padRight = 20f;

            float plotW = Math.Max(1f, ClientSize.Width - padLeft - padRight);
            float plotH = Math.Max(1f, ClientSize.Height - padTop - padBottom);

            double spanX = bounds.MaxX - bounds.MinX;
            double spanY = bounds.MaxY - bounds.MinY;

            // hard guard
            if (spanX <= 0 || spanY <= 0 || double.IsNaN(spanX) || double.IsNaN(spanY))
            {
                using (var br = new SolidBrush(Color.FromArgb(160, Color.Red)))
                    g.DrawString("Invalid bounds (spanX/spanY). Check parsing / bounds.", _labelFont, br, 10, 10);
                return;
            }
            float scale = (float)Math.Min(plotW / spanX, plotH / spanY);
            float scaleX = (float)(plotW / spanX);
            float scaleY = (float)(plotH / spanY);
            // optional clamp (avoid absurd zoom)
            if (scale > 25_000f) scale = 25_000f;
            if (scaleX > 25_000f) scaleX = 25_000f;
            if (scaleY > 25_000f) scaleY = 25_000f;
            Func<ImageInfo, PointF> map = p =>
            {
                var logical = useVirtualLayout ? GetVirtualPoint(p, virtualCoords) : new PointF((float)p.XRobot, (float)p.YRobot);
                var sx = useVirtualLayout ? scaleX : scale;
                var sy = useVirtualLayout ? scaleY : scale;
                float x = (float)((logical.X - bounds.MinX) * sx + padLeft);
                float y = (float)((bounds.MaxY - logical.Y) * sy + padTop); // invert Y for screen
                return new PointF(x, y);
            };

            // axes
            if (!_hideAxes && !useVirtualLayout)
                DrawAxes(g, bounds, padLeft, padTop, plotW, plotH);
            // component boxes + labels

            // component boxes
            using (var penBox = new Pen(Color.FromArgb(180, Color.Green), 2f))
            using (var brLabel = new SolidBrush(Color.FromArgb(220, Color.Green)))
            {
                foreach (var c in _data.Components)
                {
                    var componentBounds = useVirtualLayout
                        ? ComputeVirtualBounds(c.Points ?? Array.Empty<ImageInfo>(), virtualCoords)
                        : c.Bounds;

                    var boxScaleX = useVirtualLayout ? scaleX : scale;
                    var boxScaleY = useVirtualLayout ? scaleY : scale;

                    var tl = new PointF(
                        (float)((componentBounds.MinX - bounds.MinX) * boxScaleX + padLeft),
                        (float)((bounds.MaxY - componentBounds.MaxY) * boxScaleY + padTop)
                    );

                    var br = new PointF(
                        (float)((componentBounds.MaxX - bounds.MinX) * boxScaleX + padLeft),
                        (float)((bounds.MaxY - componentBounds.MinY) * boxScaleY + padTop)
                    );

                    var rect = RectangleF.FromLTRB(
                        Math.Min(tl.X, br.X), Math.Min(tl.Y, br.Y),
                        Math.Max(tl.X, br.X), Math.Max(tl.Y, br.Y));

                    g.DrawRectangle(penBox, rect.X, rect.Y, rect.Width, rect.Height);
                    g.DrawString($"order {c.ComponentIndex}", _labelFont, brLabel, rect.X + 6, rect.Y - 24);
                }
            }

// [Codex] [Change time: 260319] [Split node painting from arrow painting and add separate Zigzag layout/stitch visuals]
//            using (var brPoint = new SolidBrush(Color.Black))
//            using (var brText = new SolidBrush(Color.FromArgb(230, Color.RoyalBlue)))
//            using (var penH = new Pen(Color.FromArgb(220, Color.Red), 2f))
//            using (var penV = new Pen(Color.FromArgb(220, Color.DarkRed), 2f))
            using (var brPoint = new SolidBrush(Color.Black))
            using (var brText = new SolidBrush(Color.FromArgb(230, Color.RoyalBlue)))
            using (var zigzagLayoutPen = CreateArrowPen(Color.FromArgb(220, Color.DodgerBlue), 2.2f))
            using (var stitchTraversePen = CreateArrowPen(Color.FromArgb(220, Color.Red), 2.6f))
            {
                foreach (var visual in componentVisuals)
                {
                    var comp = visual.Component;
                    var graph = comp.Graph;
                    if (graph == null || graph.LinksById == null) continue;

                    var byId = (comp.Points ?? Array.Empty<ImageInfo>()).ToDictionary(p => p.ImageId);
                    var indexById = BuildTraversalIndexById(graph);

                    DrawPhysicalLayoutCues(g, visual, map);
                    DrawLayoutDirectionArrows(g, visual, map, zigzagLayoutPen);
                    DrawStitchTraversalArrows(g, graph, byId, map, stitchTraversePen);
                    DrawComponentNodes(g, comp, map, brPoint, brText, indexById, useVirtualLayout);
                    //DrawTraversalLegend(g, comp, brText);
                }
            }
        }


        private static Dictionary<int, int> BuildTraversalIndexById(OrderGraph graph)
        {
            var indexById = new Dictionary<int, int>();
// [Codex] [Change time: 260319] [Rename traversal index variable to Zigzag business term]
//            int snakeIdx = 1;
            int zigzagIndex = 1;
            foreach (var row in graph?.Rows ?? Array.Empty<OrderedRow>())
            {
                foreach (var node in row.Sequence ?? Array.Empty<ImageInfo>())
                {
//                    indexById[node.ImageId] = snakeIdx++;
                    indexById[node.ImageId] = zigzagIndex++;
                }
            }

            return indexById;
        }

        private static Pen CreateArrowPen(Color color, float width)
        {
            var pen = new Pen(color, width)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            pen.CustomEndCap = new AdjustableArrowCap(5, 7, true);
            return pen;
        }

        private void DrawTraversalLegend(Graphics g, OrderComponent comp, Brush textBrush)
        {
            var modeLabel = GetBusinessModeLabel(comp?.Graph?.Mode ?? OrderMode.Branch);
            var originX = 12f;
            var originY = 12f + ((comp?.ComponentIndex ?? 0) * 32f);
            g.DrawString($"Blue: zigzag layout ordering", _axisFont, textBrush, originX, originY);
            g.DrawString($"Red: stitch traversal mode = {modeLabel}", _axisFont, textBrush, originX, originY + 12f);
        }

// [Codex] [Change time: 260320] [Remove stale Snake label and align node labels with implementation plan illustrations]
//        private static string GetBusinessModeLabel(OrderMode mode)
//        {
//            if (mode == OrderMode.Zigzag)
//                return "Zigzag (OrderMode.Snake)";
//            return mode.ToString();
//        }
        private static string GetBusinessModeLabel(OrderMode mode)
        {
            if (mode == OrderMode.Zigzag)
                return "Zigzag";
            return mode.ToString();
        }

// [Codex] [Change time: 260320] [Show traversal index for manual layout and ImageId-PositionId for position layout illustrations]
//        private void DrawComponentNodes(Graphics g, OrderComponent comp, Func<ImageInfo, PointF> map, Brush pointBrush, Brush textBrush, Dictionary<int, int> indexById, bool useVirtualLayout)
//        {
//            foreach (var row in comp?.Graph?.Rows ?? Array.Empty<OrderedRow>())
//            {
//                var rowSeq = row.Sequence ?? Array.Empty<ImageInfo>();
//                if (rowSeq.Length == 0)
//                    continue;
//
//                var start = indexById[rowSeq[0].ImageId];
//                var end = indexById[rowSeq[rowSeq.Length - 1].ImageId];
//                var rowPt = map(rowSeq[0]);
//                g.DrawString($"idx {start}->{end}", _axisFont, textBrush, rowPt.X + 4, rowPt.Y + 6);
//            }
//
//            foreach (var p in comp?.Points ?? Array.Empty<ImageInfo>())
//            {
//                var pt = map(p);
//                const float r = 4.8f;
//                g.FillEllipse(pointBrush, pt.X - r, pt.Y - r, 2 * r, 2 * r);
//                var idxText = indexById.TryGetValue(p.ImageId, out var ord) ? ord.ToString() : "-";
//                var showPosition = !useVirtualLayout && p.PositionId.HasValue;
//                var label = showPosition
//                    ? $"{p.ImageId}_{p.PositionId.Value}"
//                    : $"{p.ImageId}";
//                SizeF size = g.MeasureString(label, _labelFont);
//                g.DrawString(label, _labelFont, textBrush, pt.X - (int)size.Width - 5, pt.Y - 18);
//            }
//        }
        private void DrawComponentNodes(Graphics g, OrderComponent comp, Func<ImageInfo, PointF> map, Brush pointBrush, Brush textBrush, Dictionary<int, int> indexById, bool useVirtualLayout)
        {
            foreach (var row in comp?.Graph?.Rows ?? Array.Empty<OrderedRow>())
            {
                var rowSeq = row.Sequence ?? Array.Empty<ImageInfo>();
                if (rowSeq.Length == 0)
                    continue;

                var start = indexById[rowSeq[0].ImageId];
                var end = indexById[rowSeq[rowSeq.Length - 1].ImageId];
                var rowPt = map(rowSeq[0]);
                g.DrawString($"idx {start}->{end}", _axisFont, textBrush, rowPt.X + 4, rowPt.Y + 6);
            }

            foreach (var p in comp?.Points ?? Array.Empty<ImageInfo>())
            {
                var pt = map(p);
                const float r = 4.8f;
                g.FillEllipse(pointBrush, pt.X - r, pt.Y - r, 2 * r, 2 * r);
                var traversalIndex = indexById.TryGetValue(p.ImageId, out var ord) ? ord.ToString() : "-";
                var showPosition = !useVirtualLayout && p.PositionId.HasValue;
                var label = useVirtualLayout
                    ? traversalIndex
                    : (showPosition ? $"{p.ImageId}-{p.PositionId.Value}" : $"{p.ImageId}");
                SizeF size = g.MeasureString(label, _labelFont);
                g.DrawString(label, _labelFont, textBrush, pt.X - (int)size.Width - 5, pt.Y - 18);
            }
        }

// [Codex] [Change time: 260320] [Render traversal arrows from row traversal while physical layout is drawn separately]
//        private static void DrawLayoutDirectionArrows(Graphics g, OrderGraph graph, Func<ImageInfo, PointF> map, Pen zigzagLayoutPen)
        private static void DrawLayoutDirectionArrows(Graphics g, ComponentVisualization visual, Func<ImageInfo, PointF> map, Pen zigzagLayoutPen)
        {
            foreach (var row in visual?.Rows ?? Array.Empty<VisualRow>())
            {
                var sequence = row.TraversalSequence ?? Array.Empty<ImageInfo>();
                if (sequence.Length == 0)
                    continue;

                var head = map(sequence[0]);
                using (var markerBrush = new SolidBrush(Color.FromArgb(220, row.IsForward ? Color.DodgerBlue : Color.MediumPurple)))
                    g.FillEllipse(markerBrush, head.X - 5f, head.Y - 5f, 10f, 10f);

                if (sequence.Length < 2)
                    continue;

                for (int i = 0; i < sequence.Length - 1; i++)
                {
                    var from = map(sequence[i]);
                    var to = map(sequence[i + 1]);
                    var offset = ComputePerpendicularOffset(from, to, 8f);
                    DrawArrowSegment(g, zigzagLayoutPen, OffsetPoint(from, offset), OffsetPoint(to, offset), 0f);
                }
            }

            var rows = visual?.Rows ?? Array.Empty<VisualRow>();
            for (int i = 0; i < rows.Length - 1; i++)
            {
                var current = rows[i]?.TraversalSequence ?? Array.Empty<ImageInfo>();
                var next = rows[i + 1]?.TraversalSequence ?? Array.Empty<ImageInfo>();
                if (current.Length == 0 || next.Length == 0)
                    continue;

                DrawOrthogonalArrow(g, zigzagLayoutPen, map(current[current.Length - 1]), map(next[0]), 10f);
            }
        }

        private static void DrawStitchTraversalArrows(Graphics g, OrderGraph graph, Dictionary<int, ImageInfo> byId, Func<ImageInfo, PointF> map, Pen stitchTraversePen)
        {
            foreach (var kv in graph?.LinksById ?? new Dictionary<int, NodeLinks>())
            {
                var fromId = kv.Key;
                var link = kv.Value;

                if (!byId.TryGetValue(fromId, out var from))
                    continue;

                if (link.HNext.HasValue && byId.TryGetValue(link.HNext.Value, out var hNext))
                    DrawArrowSegment(g, stitchTraversePen, map(from), map(hNext), 0f);

// [Codex] [Change time: 260319] [Clarify VNext comment with Zigzag business term]
//                // draw VNext edges (branch head-to-head or snake tail->head)
                // draw VNext edges (branch head-to-head or zigzag tail->head)
                if (link.VNext.HasValue && byId.TryGetValue(link.VNext.Value, out var vNext))
                    DrawArrowSegment(g, stitchTraversePen, map(from), map(vNext), 0f);
            }
        }

        private static void DrawArrowSegment(Graphics g, Pen pen, PointF from, PointF to, float perpendicularOffset)
        {
            var offset = Math.Abs(perpendicularOffset) > 0.001f
                ? ComputePerpendicularOffset(from, to, perpendicularOffset)
                : PointF.Empty;
            g.DrawLine(pen, OffsetPoint(from, offset), OffsetPoint(to, offset));
        }

        private static void DrawOrthogonalArrow(Graphics g, Pen pen, PointF from, PointF to, float elbowPadding)
        {
            var dx = Math.Abs(to.X - from.X);
            var dy = Math.Abs(to.Y - from.Y);
            if (dx < 0.001f || dy < 0.001f)
            {
                g.DrawLine(pen, from, to);
                return;
            }

            var horizontalFirst = dy >= dx;
            if (horizontalFirst)
            {
                var midX = from.X + Math.Sign(to.X - from.X) * Math.Min(dx / 2f, elbowPadding);
                var p1 = new PointF(midX, from.Y);
                var p2 = new PointF(midX, to.Y);
                g.DrawLine(pen, from, p1);
                g.DrawLine(pen, p1, p2);
                g.DrawLine(pen, p2, to);
            }
            else
            {
                var midY = from.Y + Math.Sign(to.Y - from.Y) * Math.Min(dy / 2f, elbowPadding);
                var p1 = new PointF(from.X, midY);
                var p2 = new PointF(to.X, midY);
                g.DrawLine(pen, from, p1);
                g.DrawLine(pen, p1, p2);
                g.DrawLine(pen, p2, to);
            }
        }

        private static PointF ComputePerpendicularOffset(PointF from, PointF to, float distance)
        {
            var dx = to.X - from.X;
            var dy = to.Y - from.Y;
            var len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len < 0.001f)
                return PointF.Empty;

            return new PointF(-dy / len * distance, dx / len * distance);
        }

        private static PointF OffsetPoint(PointF point, PointF offset)
            => new PointF(point.X + offset.X, point.Y + offset.Y);

        private static Dictionary<int, PointF> BuildVirtualCoordinates(IEnumerable<ComponentVisualization> visuals)
        {
            var result = new Dictionary<int, PointF>();
            if (visuals == null)
                return result;

            float componentOffset = 0f;
            foreach (var visual in visuals)
            {
                var rows = visual?.Rows ?? Array.Empty<VisualRow>();
                var maxCols = Math.Max(1, rows.Length == 0 ? 1 : rows.Max(r => r.PhysicalSequence?.Length ?? 0));
                for (int r = 0; r < rows.Length; r++)
                {
                    var physical = rows[r].PhysicalSequence ?? Array.Empty<ImageInfo>();
                    for (int c = 0; c < physical.Length; c++)
                    {
                        var node = physical[c];
                        if (node == null)
                            continue;

                        result[node.ImageId] = visual.IsVertical
                            ? new PointF(componentOffset + r, -c)
                            : new PointF(componentOffset + c, -r);
                    }
                }

                foreach (var p in visual?.Component?.Points ?? Array.Empty<ImageInfo>())
                {
                    if (!result.ContainsKey(p.ImageId))
                        result[p.ImageId] = new PointF(componentOffset, 0f);
                }

                componentOffset += maxCols + 2f;
            }

            return result;
        }


// [Codex] [Change time: 260320] [Add visualization helpers that separate physical row layout from traversal arrows]
        private sealed class ComponentVisualization
        {
            public OrderComponent Component { get; set; }
            public bool IsVertical { get; set; }
            public VisualRow[] Rows { get; set; }
            public Dictionary<int, int> ColumnById { get; set; }
            public HashSet<int> SpineIds { get; set; }
        }

        private sealed class VisualRow
        {
            public ImageInfo[] TraversalSequence { get; set; }
            public ImageInfo[] PhysicalSequence { get; set; }
            public bool IsForward { get; set; }
        }

        private static ComponentVisualization BuildComponentVisualization(OrderComponent comp, bool forceVirtualLayout)
        {
            var graph = comp?.Graph;
            var traversalRows = graph?.Rows ?? Array.Empty<OrderedRow>();
            var isVertical = graph != null && (graph.RobotMovement == RobotMovement.Up || graph.RobotMovement == RobotMovement.Down);
            var rows = traversalRows.Select(row => new VisualRow
            {
                TraversalSequence = row?.Sequence ?? Array.Empty<ImageInfo>(),
                PhysicalSequence = Array.Empty<ImageInfo>(),
                IsForward = true
            }).ToArray();
            var columnById = new Dictionary<int, int>();
            var spineIds = new HashSet<int>();

            if (!forceVirtualLayout)
            {
                for (int r = 0; r < rows.Length; r++)
                {
                    rows[r].PhysicalSequence = SortByPhysicalAxis(rows[r].TraversalSequence, isVertical);
                    rows[r].IsForward = IsForward(rows[r].TraversalSequence, isVertical);
                    for (int c = 0; c < rows[r].PhysicalSequence.Length; c++)
                    {
                        var node = rows[r].PhysicalSequence[c];
                        if (node != null)
                            columnById[node.ImageId] = c;
                    }
                }
            }
            else if (graph?.Mode == OrderMode.BranchDown)
            {
                BuildBranchDownVirtualLayout(rows, graph, columnById, spineIds);
            }
            else
            {
                for (int r = 0; r < rows.Length; r++)
                {
                    rows[r].PhysicalSequence = rows[r].TraversalSequence.ToArray();
                    rows[r].IsForward = true;
                    for (int c = 0; c < rows[r].PhysicalSequence.Length; c++)
                    {
                        var node = rows[r].PhysicalSequence[c];
                        if (node != null)
                            columnById[node.ImageId] = c;
                    }
                }
            }

            if (graph?.Mode == OrderMode.Branch)
            {
                foreach (var row in rows)
                {
                    var spineNode = row.TraversalSequence.FirstOrDefault();
                    if (spineNode != null)
                        spineIds.Add(spineNode.ImageId);
                }
            }
            else if (graph?.Mode == OrderMode.BranchDown)
            {
                foreach (var kv in graph.LinksById.Where(kv => kv.Value?.VNext.HasValue == true))
                    spineIds.Add(kv.Key);
            }

            return new ComponentVisualization
            {
                Component = comp,
                IsVertical = isVertical,
                Rows = rows,
                ColumnById = columnById,
                SpineIds = spineIds
            };
        }

        private static ImageInfo[] SortByPhysicalAxis(IEnumerable<ImageInfo> sequence, bool isVertical)
        {
            var nodes = (sequence ?? Array.Empty<ImageInfo>()).Where(n => n != null).ToArray();
            return isVertical
                ? nodes.OrderBy(n => n.YRobot).ToArray()
                : nodes.OrderBy(n => n.XRobot).ToArray();
        }

        private static bool IsForward(IReadOnlyList<ImageInfo> sequence, bool isVertical)
        {
            if (sequence == null || sequence.Count < 2)
                return true;

            var first = sequence[0];
            var last = sequence[sequence.Count - 1];
            return isVertical ? first.YRobot <= last.YRobot : first.XRobot <= last.XRobot;
        }

        private static void BuildBranchDownVirtualLayout(VisualRow[] rows, OrderGraph graph, Dictionary<int, int> columnById, HashSet<int> spineIds)
        {
            if (rows.Length == 0)
                return;

            rows[0].PhysicalSequence = rows[0].TraversalSequence.ToArray();
            rows[0].IsForward = true;
            for (int c = 0; c < rows[0].PhysicalSequence.Length; c++)
            {
                var node = rows[0].PhysicalSequence[c];
                if (node != null)
                    columnById[node.ImageId] = c;
            }

            for (int r = 1; r < rows.Length; r++)
            {
                var physical = new ImageInfo[Math.Max(rows[r].TraversalSequence.Length, columnById.Count == 0 ? 0 : columnById.Values.Max() + 1)];
                foreach (var kv in graph?.LinksById ?? new Dictionary<int, NodeLinks>())
                {
                    if (kv.Value == null || !kv.Value.VNext.HasValue)
                        continue;

                    if (!columnById.TryGetValue(kv.Key, out var col))
                        continue;

                    var node = rows[r].TraversalSequence.FirstOrDefault(x => x != null && x.ImageId == kv.Value.VNext.Value);
                    if (node != null)
                    {
                        if (col >= physical.Length)
                            Array.Resize(ref physical, col + 1);
                        physical[col] = node;
                        columnById[node.ImageId] = col;
                        spineIds.Add(node.ImageId);
                    }
                }

                int nextCol = 0;
                foreach (var node in rows[r].TraversalSequence)
                {
                    if (node == null || columnById.ContainsKey(node.ImageId))
                        continue;

                    while (nextCol < physical.Length && physical[nextCol] != null)
                        nextCol++;
                    if (nextCol >= physical.Length)
                        Array.Resize(ref physical, nextCol + 1);
                    physical[nextCol] = node;
                    columnById[node.ImageId] = nextCol;
                    nextCol++;
                }

                rows[r].PhysicalSequence = physical.Where(x => x != null).ToArray();
                rows[r].IsForward = !ReferenceEquals(rows[r].PhysicalSequence, rows[r].TraversalSequence) && rows[r].TraversalSequence.Length > 1
                    ? rows[r].TraversalSequence.First().ImageId == rows[r].PhysicalSequence.First().ImageId
                    : true;
            }
        }

        private static void DrawPhysicalLayoutCues(Graphics g, ComponentVisualization visual, Func<ImageInfo, PointF> map)
        {
            using (var rowPen = new Pen(Color.FromArgb(80, Color.DarkGray), 1.2f) { DashStyle = DashStyle.Dash })
            using (var spinePen = new Pen(Color.FromArgb(160, Color.ForestGreen), 1.6f) { DashStyle = DashStyle.Dot })
            using (var alignPen = new Pen(Color.FromArgb(100, Color.DarkOrange), 1.1f) { DashStyle = DashStyle.Dot })
            {
                foreach (var row in visual?.Rows ?? Array.Empty<VisualRow>())
                {
                    var physical = row.PhysicalSequence ?? Array.Empty<ImageInfo>();
                    for (int i = 0; i < physical.Length - 1; i++)
                    {
                        if (physical[i] == null || physical[i + 1] == null)
                            continue;
                        g.DrawLine(rowPen, map(physical[i]), map(physical[i + 1]));
                    }
                }

                if (visual?.Component?.Graph?.Mode == OrderMode.BranchDown)
                {
                    foreach (var group in visual.ColumnById.GroupBy(kv => kv.Value))
                    {
                        var pts = group.Select(kv => visual.Component.Points.FirstOrDefault(p => p.ImageId == kv.Key))
                            .Where(p => p != null)
                            .OrderBy(p => visual.IsVertical ? p.XRobot : p.YRobot)
                            .ToArray();
                        for (int i = 0; i < pts.Length - 1; i++)
                            g.DrawLine(alignPen, map(pts[i]), map(pts[i + 1]));
                    }
                }

                if (visual?.SpineIds != null && visual.SpineIds.Count > 1)
                {
                    var spinePts = visual.Component.Points
                        .Where(p => visual.SpineIds.Contains(p.ImageId))
                        .OrderBy(p => visual.IsVertical ? p.XRobot : p.YRobot)
                        .ToArray();
                    for (int i = 0; i < spinePts.Length - 1; i++)
                        g.DrawLine(spinePen, map(spinePts[i]), map(spinePts[i + 1]));
                }
            }
        }

        private static PointF GetVirtualPoint(ImageInfo info, Dictionary<int, PointF> coords)
        {
            if (info != null && coords != null && coords.TryGetValue(info.ImageId, out var p))
                return p;
            return new PointF(0, 0);
        }

        private static Bounds2D ComputeVirtualBounds(IEnumerable<ImageInfo> points, Dictionary<int, PointF> coords)
        {
            if (points == null)
                return new Bounds2D { MinX = 0, MinY = 0, MaxX = 1, MaxY = 1 };

            var used = 0;
            double minX = double.MaxValue;
            double minY = double.MaxValue;
            double maxX = double.MinValue;
            double maxY = double.MinValue;

            foreach (var p in points)
            {
                if (p == null) continue;
                var vp = GetVirtualPoint(p, coords);
                if (vp.X < minX) minX = vp.X;
                if (vp.Y < minY) minY = vp.Y;
                if (vp.X > maxX) maxX = vp.X;
                if (vp.Y > maxY) maxY = vp.Y;
                used++;
            }

            if (used == 0)
                return new Bounds2D { MinX = 0, MinY = 0, MaxX = 1, MaxY = 1 };

            if (Math.Abs(maxX - minX) < 1e-9) maxX = minX + 1;
            if (Math.Abs(maxY - minY) < 1e-9) maxY = minY + 1;
            return new Bounds2D { MinX = minX, MinY = minY, MaxX = maxX, MaxY = maxY };
        }

        private void DrawAxes(Graphics g, Bounds2D b, float padLeft, float padTop, float plotW, float plotH)
        {
            using (var pen = new Pen(Color.FromArgb(160, Color.Gray), 1f))
            using (var br = new SolidBrush(Color.FromArgb(200, Color.Black)))
            {
                float x0 = padLeft;
                float y0 = padTop + plotH;

                // axis lines
                g.DrawLine(pen, x0, padTop, x0, y0);         // Y axis
                g.DrawLine(pen, x0, y0, x0 + plotW, y0);     // X axis

                int ticks = 6;
                for (int i = 0; i <= ticks; i++)
                {
                    // X ticks
                    float tx = x0 + (plotW * i / ticks);
                    g.DrawLine(pen, tx, y0, tx, y0 + 4);

                    double xv = b.MinX + (b.MaxX - b.MinX) * i / ticks;
                    var xs = xv.ToString("0.##");
                    var sz = g.MeasureString(xs, _axisFont);
                    g.DrawString(xs, _axisFont, br, tx - sz.Width / 2f, y0 + 6);

                    // Y ticks
                    float ty = padTop + (plotH * i / ticks);
                    g.DrawLine(pen, x0 - 4, ty, x0, ty);

                    double yv = b.MaxY - (b.MaxY - b.MinY) * i / ticks;
                    var ys = yv.ToString("0.##");
                    var szy = g.MeasureString(ys, _axisFont);
                    g.DrawString(ys, _axisFont, br, x0 - 6 - szy.Width, ty - szy.Height / 2f);
                }

                g.DrawString("XRobot", _axisFont, br, x0 + plotW - 40, y0 + 26);
                g.DrawString("YRobot", _axisFont, br, 6, padTop);
            }
        }

        private void UpdateTraversalStatus()
        {
            if (statusLabelTraversal == null)
                return;

            if (_data?.Components == null || _data.Components.Length == 0)
            {
                statusLabelTraversal.Text = "Traversal legend: Gray = physical layout, Blue = row traversal, Red = stitch traversal.";
                return;
            }

            var graph = _data.Components[0]?.Graph;
            var modeLabel = GetBusinessModeLabel(graph?.Mode ?? OrderMode.Branch);
            var movementLabel = graph == null ? "-" : $"-> {graph.RobotMovement}";
            statusLabelTraversal.Text = $"Traversal legend: Gray = physical layout, Blue = row traversal, Red = stitch traversal ({modeLabel}). Start/movement: {movementLabel}.";
        }

    }
}
