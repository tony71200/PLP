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
            Invalidate();
        }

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
            var hasMissingLayoutData = allPts.Any(p => !p.PositionId.HasValue || double.IsNaN(p.XRobot) || double.IsNaN(p.YRobot));
            var useVirtualLayout = hasMissingLayoutData;
            var virtualCoords = useVirtualLayout ? BuildVirtualCoordinates(_data.Components) : new Dictionary<int, PointF>();
            var bounds = useVirtualLayout
                ? ComputeVirtualBounds(allPts, virtualCoords)
                : Bounds2D.FromPoints(allPts);

            float padLeft = 58f;   // extra for Y axis labels
            float padBottom = 46f; // extra for X axis labels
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

            using (var brPoint = new SolidBrush(Color.Black))
            using (var brText = new SolidBrush(Color.FromArgb(230, Color.RoyalBlue)))
            using (var penH = new Pen(Color.FromArgb(220, Color.Red), 2f))
            using (var penV = new Pen(Color.FromArgb(220, Color.DarkRed), 2f))
            {
                penH.CustomEndCap = new AdjustableArrowCap(5, 7, true);
                penV.CustomEndCap = new AdjustableArrowCap(5, 7, true);

                foreach (var comp in _data.Components.OrderBy(c => c.ComponentIndex))
                {
                    var graph = comp.Graph;
                    if (graph == null || graph.LinksById == null) continue;
                    // ✅ O(1) lookup for drawing edges
                    var byId = comp.Points.ToDictionary(p => p.ImageId);
                    // draw nodes
                    var indexById = new Dictionary<int, int>();
                    int snakeIdx = 1;
                    foreach (var row in graph.Rows ?? new OrderedRow[0])
                    {
                        foreach (var node in row.Sequence ?? new ImageInfo[0])
                            indexById[node.ImageId] = snakeIdx++;

                        var rowSeq = row.Sequence ?? new ImageInfo[0];
                        if (rowSeq.Length > 0)
                        {
                            var start = indexById[rowSeq[0].ImageId];
                            var end = indexById[rowSeq[rowSeq.Length - 1].ImageId];
                            var rowPt = map(rowSeq[0]);
                            g.DrawString($"idx {start}->{end}", _axisFont, brText, rowPt.X + 4, rowPt.Y + 6);
                        }
                    }

                    foreach (var p in comp.Points)
                    {
                        var pt = map(p);
                        const float r = 4.8f;
                        g.FillEllipse(brPoint, pt.X - r, pt.Y - r, 2 * r, 2 * r);
                        var idxText = indexById.TryGetValue(p.ImageId, out var ord) ? ord.ToString() : "-";
                        var showPosition = !useVirtualLayout && p.PositionId.HasValue;
                        var label = showPosition
                            ? $"{idxText}:{p.ImageId}_{p.PositionId.Value}"
                            : $"{idxText}:{p.ImageId}";
                        SizeF size = g.MeasureString(label, _labelFont);
                        g.DrawString(label, _labelFont, brText, pt.X - (int)size.Width - 5, pt.Y - 18);
                    }

                    // draw HNext edges first (within row)
                    foreach (var kv in graph.LinksById)
                    {
                        var fromId = kv.Key;
                        var link = kv.Value;
                        if (!link.HNext.HasValue) continue;
                        ImageInfo from, to;
                        if (!byId.TryGetValue(fromId, out from)) continue;
                        if (!byId.TryGetValue(link.HNext.Value, out to)) continue;

                        g.DrawLine(penH, map(from), map(to));
                    }

                    // draw VNext edges (branch head-to-head or snake tail->head)
                    foreach (var kv in graph.LinksById)
                    {
                        var fromId = kv.Key;
                        var link = kv.Value;
                        if (!link.VNext.HasValue) continue;
                        ImageInfo from, to;
                        if (!byId.TryGetValue(fromId, out from)) continue;
                        if (!byId.TryGetValue(link.VNext.Value, out to)) continue;

                        g.DrawLine(penV, map(from), map(to));
                    }
                }
            }
        }


        private static Dictionary<int, PointF> BuildVirtualCoordinates(IEnumerable<OrderComponent> components)
        {
            var result = new Dictionary<int, PointF>();
            if (components == null)
                return result;

            int fallbackIndex = 0;
            foreach (var comp in components)
            {
                var rows = comp?.Graph?.Rows ?? Array.Empty<OrderedRow>();
                for (int r = 0; r < rows.Length; r++)
                {
                    var seq = rows[r].Sequence ?? Array.Empty<ImageInfo>();
                    for (int c = 0; c < seq.Length; c++)
                    {
                        var node = seq[c];
                        if (node == null) continue;
                        var vertical = comp?.Graph != null && (comp.Graph.RobotMovement == RobotMovement.Up || comp.Graph.RobotMovement == RobotMovement.Down);
                        result[node.ImageId] = vertical ? new PointF(r, -c) : new PointF(c, -r);
                    }
                }

                foreach (var p in comp?.Points ?? Array.Empty<ImageInfo>())
                {
                    if (!result.ContainsKey(p.ImageId))
                    {
                        result[p.ImageId] = new PointF(fallbackIndex, 0);
                        fallbackIndex++;
                    }
                }
            }

            return result;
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

    }
}
