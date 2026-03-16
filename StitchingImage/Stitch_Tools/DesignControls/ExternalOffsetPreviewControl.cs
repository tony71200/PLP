using OpenCvSharp;
using OpenCvSharp.Extensions;
using System;
using System.Windows.Forms;

namespace StitchingImage.Stitch_Tools.DesignControls
{
    public class ExternalOffsetPreviewControl : UserControl
    {
        private readonly ComboBox _cmbMode = new ComboBox();
        private readonly TextBox _txtHFrom = new TextBox();
        private readonly TextBox _txtHTo = new TextBox();
        private readonly TextBox _txtVFrom = new TextBox();
        private readonly TextBox _txtVTo = new TextBox();

        private readonly TextBox _txtHTx = new TextBox();
        private readonly TextBox _txtHTy = new TextBox();
        private readonly TextBox _txtHTheta = new TextBox();
        private readonly TextBox _txtVTx = new TextBox();
        private readonly TextBox _txtVTy = new TextBox();
        private readonly TextBox _txtVTheta = new TextBox();

        private readonly NumericUpDown _nudHTx = new NumericUpDown();
        private readonly NumericUpDown _nudHTy = new NumericUpDown();
        private readonly NumericUpDown _nudVTx = new NumericUpDown();
        private readonly NumericUpDown _nudVTy = new NumericUpDown();

        private readonly TextBox _txtOverlapH = new TextBox();
        private readonly TextBox _txtOverlapV = new TextBox();
        private readonly TextBox _txtTimeH = new TextBox();
        private readonly TextBox _txtTimeV = new TextBox();

        private readonly ImagePreviewControl _previewH = new ImagePreviewControl();
        private readonly ImagePreviewControl _previewV = new ImagePreviewControl();

        public ExternalOffsetPreviewControl()
        {
            Dock = DockStyle.Fill;
            BuildLayout();
        }

        private void BuildLayout()
        {
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 520));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Controls.Add(root);

            var left = BuildLeftPanel();
            var right = BuildRightPanel();
            root.Controls.Add(left, 0, 0);
            root.Controls.Add(right, 1, 0);
        }

        private Control BuildLeftPanel()
        {
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 180));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 140));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            panel.Controls.Add(BuildSourceBlock(), 0, 0);
            panel.Controls.Add(BuildResultManualBlock(), 0, 1);
            panel.Controls.Add(BuildMetricsBlock(), 0, 2);
            panel.Controls.Add(BuildActionBlock(), 0, 3);
            return panel;
        }

        private Control BuildSourceBlock()
        {
            var grp = new GroupBox { Text = "Source", Dock = DockStyle.Fill };
            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 55));

            t.Controls.Add(new Label { Text = "Mode", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 0);
            _cmbMode.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbMode.Items.AddRange(new object[] { "Auto", "Manual" });
            _cmbMode.SelectedIndex = 0;
            _cmbMode.SelectedIndexChanged += (s, e) => UpdateMode();
            t.Controls.Add(_cmbMode, 1, 0);

            AddPathRow(t, 1, "Horizontal", _txtHFrom, _txtHTo);
            AddPathRow(t, 2, "", _txtHTo, null);
            AddPathRow(t, 3, "Vertical", _txtVFrom, _txtVTo);
            AddPathRow(t, 4, "", _txtVTo, null);

            grp.Controls.Add(t);
            return grp;
        }

        private void AddPathRow(TableLayoutPanel t, int row, string label, TextBox txtMain, TextBox txtOptional)
        {
            if (t.RowCount <= row)
            {
                t.RowCount = row + 1;
                t.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            }

            t.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, row);
            t.Controls.Add(txtMain, 1, row);
            t.SetColumnSpan(txtMain, 2);
            txtMain.Dock = DockStyle.Fill;
            var btn = new Button { Text = "...", Dock = DockStyle.Fill };
            btn.Click += (s, e) => PickFile(txtMain);
            t.Controls.Add(btn, 3, row);
        }

        private Control BuildResultManualBlock()
        {
            var wrapper = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3 };
            wrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            wrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40));
            wrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));

            var result = new GroupBox { Text = "Results Tx/Ty/Theta", Dock = DockStyle.Fill };
            var rt = Create2x3WithLabels(_txtHTx, _txtHTy, _txtHTheta, _txtVTx, _txtVTy, _txtVTheta);
            result.Controls.Add(rt);

            var arrows = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            arrows.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            arrows.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            arrows.Controls.Add(new Label { Text = "→", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleCenter }, 0, 0);
            arrows.Controls.Add(new Label { Text = "→", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleCenter }, 0, 1);

            var manual = new GroupBox { Text = "Manual Tx/Ty", Dock = DockStyle.Fill };
            var mt = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3 };
            mt.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));
            mt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            mt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            SetupNud(_nudHTx); SetupNud(_nudHTy); SetupNud(_nudVTx); SetupNud(_nudVTy);
            mt.Controls.Add(new Label { Text = "Horizontal", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 0);
            mt.Controls.Add(_nudHTx, 1, 0);
            mt.Controls.Add(_nudHTy, 2, 0);
            mt.Controls.Add(new Label { Text = "Vertical", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 1);
            mt.Controls.Add(_nudVTx, 1, 1);
            mt.Controls.Add(_nudVTy, 2, 1);
            manual.Controls.Add(mt);

            wrapper.Controls.Add(result, 0, 0);
            wrapper.Controls.Add(arrows, 1, 0);
            wrapper.Controls.Add(manual, 2, 0);
            return wrapper;
        }

        private Control BuildMetricsBlock()
        {
            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            InitRO(_txtOverlapH); InitRO(_txtOverlapV); InitRO(_txtTimeH); InitRO(_txtTimeV);
            t.Controls.Add(new Label { Text = "Overlap", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 0);
            t.Controls.Add(_txtOverlapH, 1, 0);
            t.Controls.Add(new Label { Text = "Match time", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 2, 0);
            t.Controls.Add(_txtTimeH, 3, 0);
            t.Controls.Add(new Label { Text = "", Dock = DockStyle.Fill }, 0, 1);
            t.Controls.Add(_txtOverlapV, 1, 1);
            t.Controls.Add(new Label { Text = "", Dock = DockStyle.Fill }, 2, 1);
            t.Controls.Add(_txtTimeV, 3, 1);
            return t;
        }

        private Control BuildActionBlock()
        {
            var flow = new FlowLayoutPanel { Dock = DockStyle.Top, FlowDirection = FlowDirection.LeftToRight, Height = 36 };
            var btnRun = new Button { Text = "Run Auto", Width = 100 };
            var btnApply = new Button { Text = "Apply", Width = 100 };
            btnRun.Click += (s, e) => Run(false);
            btnApply.Click += (s, e) => Run(true);
            flow.Controls.Add(btnRun);
            flow.Controls.Add(btnApply);
            return flow;
        }

        private Control BuildRightPanel()
        {
            var t = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            var g1 = new GroupBox { Text = "Horizontal preview", Dock = DockStyle.Fill };
            _previewH.Dock = DockStyle.Fill;
            g1.Controls.Add(_previewH);

            var g2 = new GroupBox { Text = "Vertical preview", Dock = DockStyle.Fill };
            _previewV.Dock = DockStyle.Fill;
            g2.Controls.Add(_previewV);

            t.Controls.Add(g1, 0, 0);
            t.Controls.Add(g2, 0, 1);
            return t;
        }

        private static Control Create2x3WithLabels(TextBox h1, TextBox h2, TextBox h3, TextBox v1, TextBox v2, TextBox v3)
        {
            InitRO(h1); InitRO(h2); InitRO(h3); InitRO(v1); InitRO(v2); InitRO(v3);
            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            t.Controls.Add(new Label { Text = "Horizontal", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 0);
            t.Controls.Add(h1, 1, 0); t.Controls.Add(h2, 2, 0); t.Controls.Add(h3, 3, 0);
            t.Controls.Add(new Label { Text = "Vertical", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 1);
            t.Controls.Add(v1, 1, 1); t.Controls.Add(v2, 2, 1); t.Controls.Add(v3, 3, 1);
            return t;
        }

        private static void SetupNud(NumericUpDown nud)
        {
            nud.DecimalPlaces = 2;
            nud.Minimum = -100000;
            nud.Maximum = 100000;
            nud.Dock = DockStyle.Fill;
        }

        private static void InitRO(TextBox tb)
        {
            tb.ReadOnly = true;
            tb.Dock = DockStyle.Fill;
        }

        private void UpdateMode()
        {
            var manual = _cmbMode.SelectedIndex == 1;
            _nudHTx.Enabled = manual;
            _nudHTy.Enabled = manual;
            _nudVTx.Enabled = manual;
            _nudVTy.Enabled = manual;
        }

        private static void PickFile(TextBox txt)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image files|*.bmp;*.png;*.jpg;*.jpeg;*.tif;*.tiff|All files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                    txt.Text = ofd.FileName;
            }
        }

        private void Run(bool manual)
        {
            manual = manual || _cmbMode.SelectedIndex == 1;
            Render(_txtHFrom.Text, _txtHTo.Text, manual ? (double)_nudHTx.Value : 0, manual ? (double)_nudHTy.Value : 0, _previewH, _txtHTx, _txtHTy, _txtHTheta, _txtOverlapH, _txtTimeH);
            Render(_txtVFrom.Text, _txtVTo.Text, manual ? (double)_nudVTx.Value : 0, manual ? (double)_nudVTy.Value : 0, _previewV, _txtVTx, _txtVTy, _txtVTheta, _txtOverlapV, _txtTimeV);
        }

        private static void Render(string aPath, string bPath, double tx, double ty, ImagePreviewControl preview, TextBox txBox, TextBox tyBox, TextBox thetaBox, TextBox overlap, TextBox matchTime)
        {
            if (string.IsNullOrWhiteSpace(aPath) || string.IsNullOrWhiteSpace(bPath))
                return;

            var start = DateTime.UtcNow;
            using (var a = Cv2.ImRead(aPath, ImreadModes.Color))
            using (var b = Cv2.ImRead(bPath, ImreadModes.Color))
            {
                if (a.Empty() || b.Empty())
                    return;

                var left = Math.Min(0, (int)Math.Round(tx));
                var top = Math.Min(0, (int)Math.Round(ty));
                var right = Math.Max(a.Width, (int)Math.Round(tx) + b.Width);
                var bottom = Math.Max(a.Height, (int)Math.Round(ty) + b.Height);
                var w = Math.Max(1, right - left);
                var h = Math.Max(1, bottom - top);

                using (var canvasA = new Mat(h, w, MatType.CV_8UC3, Scalar.All(0)))
                using (var canvasB = new Mat(h, w, MatType.CV_8UC3, Scalar.All(0)))
                using (var merged = new Mat())
                {
                    a.CopyTo(new Mat(canvasA, new Rect(-left, -top, a.Width, a.Height)));
                    b.CopyTo(new Mat(canvasB, new Rect((int)Math.Round(tx) - left, (int)Math.Round(ty) - top, b.Width, b.Height)));
                    Cv2.AddWeighted(canvasA, 0.5, canvasB, 0.5, 0, merged);
                    preview.SetImage(BitmapConverter.ToBitmap(merged), preserveView: false);
                }
            }

            txBox.Text = tx.ToString("0.###");
            tyBox.Text = ty.ToString("0.###");
            thetaBox.Text = "0";
            overlap.Text = "N/A";
            matchTime.Text = (DateTime.UtcNow - start).TotalSeconds.ToString("0.###");
        }
    }
}
