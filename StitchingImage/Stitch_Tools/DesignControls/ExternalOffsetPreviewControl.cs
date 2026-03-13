using OpenCvSharp;
using OpenCvSharp.Extensions;
using System;
using System.Drawing;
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
        private readonly NumericUpDown _nudHTx = new NumericUpDown();
        private readonly NumericUpDown _nudHTy = new NumericUpDown();
        private readonly NumericUpDown _nudVTx = new NumericUpDown();
        private readonly NumericUpDown _nudVTy = new NumericUpDown();
        private readonly TextBox _txtHTx = new TextBox();
        private readonly TextBox _txtHTy = new TextBox();
        private readonly TextBox _txtHTheta = new TextBox();
        private readonly TextBox _txtVTx = new TextBox();
        private readonly TextBox _txtVTy = new TextBox();
        private readonly TextBox _txtVTheta = new TextBox();
        private readonly Label _lblStatus = new Label();
        private readonly PictureBox _picHorizontal = new PictureBox();
        private readonly PictureBox _picVertical = new PictureBox();

        public ExternalOffsetPreviewControl()
        {
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 140));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            var top = BuildTopPanel();
            var preview = BuildPreviewPanel();
            root.Controls.Add(top, 0, 0);
            root.Controls.Add(preview, 0, 1);

            _cmbMode.SelectedIndex = 0;
            _cmbMode.SelectedIndexChanged += (s, e) => ApplyMode();
            ApplyMode();
        }

        private Control BuildTopPanel()
        {
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 6 };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));

            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));

            _cmbMode.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbMode.Items.AddRange(new object[] { "Auto", "Manual" });
            panel.Controls.Add(new Label { Text = "Mode", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 0);
            panel.Controls.Add(_cmbMode, 1, 0);

            panel.Controls.Add(new Label { Text = "Horizontal", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 1);
            panel.Controls.Add(BuildPairInput(_txtHFrom, _txtHTo), 1, 1);

            panel.Controls.Add(new Label { Text = "Vertical", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 2);
            panel.Controls.Add(BuildPairInput(_txtVFrom, _txtVTo), 1, 2);

            var manual = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 };
            manual.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 24));
            manual.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            manual.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 24));
            manual.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            ConfigureNud(_nudHTx); ConfigureNud(_nudHTy); ConfigureNud(_nudVTx); ConfigureNud(_nudVTy);
            manual.Controls.Add(new Label { Text = "X", TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill }, 0, 0);
            manual.Controls.Add(_nudHTx, 1, 0);
            manual.Controls.Add(new Label { Text = "Y", TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill }, 2, 0);
            manual.Controls.Add(_nudHTy, 3, 0);
            panel.Controls.Add(new Label { Text = "H Manual Tx/Ty", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 2, 1);
            panel.Controls.Add(manual, 2, 2);

            var manualV = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 };
            manualV.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 24));
            manualV.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            manualV.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 24));
            manualV.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            manualV.Controls.Add(new Label { Text = "X", TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill }, 0, 0);
            manualV.Controls.Add(_nudVTx, 1, 0);
            manualV.Controls.Add(new Label { Text = "Y", TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill }, 2, 0);
            manualV.Controls.Add(_nudVTy, 3, 0);
            panel.Controls.Add(new Label { Text = "V Manual Tx/Ty", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 2, 3);
            panel.Controls.Add(manualV, 2, 4);

            var result = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 };
            result.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            result.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            result.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            result.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0));
            InitReadonly(_txtHTx); InitReadonly(_txtHTy); InitReadonly(_txtHTheta);
            InitReadonly(_txtVTx); InitReadonly(_txtVTy); InitReadonly(_txtVTheta);
            result.Controls.Add(_txtHTx, 0, 0); result.Controls.Add(_txtHTy, 1, 0); result.Controls.Add(_txtHTheta, 2, 0);
            result.Controls.Add(_txtVTx, 0, 1); result.Controls.Add(_txtVTy, 1, 1); result.Controls.Add(_txtVTheta, 2, 1);
            panel.Controls.Add(new Label { Text = "Result Tx/Ty/Theta", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 2, 0);
            panel.Controls.Add(result, 2, 5);

            var actionPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown };
            var btnRun = new Button { Text = "Run Auto", Width = 100 };
            var btnApply = new Button { Text = "Apply", Width = 100 };
            btnRun.Click += (s, e) => ExecutePreview(false);
            btnApply.Click += (s, e) => ExecutePreview(true);
            _lblStatus.Text = "Ready";
            actionPanel.Controls.Add(btnRun);
            actionPanel.Controls.Add(btnApply);
            actionPanel.Controls.Add(_lblStatus);
            panel.Controls.Add(actionPanel, 3, 0);
            panel.SetRowSpan(actionPanel, 6);

            return panel;
        }

        private Control BuildPairInput(TextBox txtFrom, TextBox txtTo)
        {
            var row = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28));

            var btnFrom = new Button { Text = "...", Dock = DockStyle.Fill };
            var btnTo = new Button { Text = "...", Dock = DockStyle.Fill };
            btnFrom.Click += (s, e) => PickFile(txtFrom);
            btnTo.Click += (s, e) => PickFile(txtTo);

            txtFrom.Dock = DockStyle.Fill;
            txtTo.Dock = DockStyle.Fill;
            row.Controls.Add(txtFrom, 0, 0);
            row.Controls.Add(btnFrom, 1, 0);
            row.Controls.Add(txtTo, 2, 0);
            row.Controls.Add(btnTo, 3, 0);
            return row;
        }

        private Control BuildPreviewPanel()
        {
            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical };
            _picHorizontal.Dock = DockStyle.Fill;
            _picHorizontal.BorderStyle = BorderStyle.FixedSingle;
            _picHorizontal.SizeMode = PictureBoxSizeMode.Zoom;
            _picVertical.Dock = DockStyle.Fill;
            _picVertical.BorderStyle = BorderStyle.FixedSingle;
            _picVertical.SizeMode = PictureBoxSizeMode.Zoom;
            split.Panel1.Controls.Add(_picHorizontal);
            split.Panel2.Controls.Add(_picVertical);
            return split;
        }

        private void ApplyMode()
        {
            bool manual = _cmbMode.SelectedIndex == 1;
            _nudHTx.Enabled = manual;
            _nudHTy.Enabled = manual;
            _nudVTx.Enabled = manual;
            _nudVTy.Enabled = manual;
        }

        private void ExecutePreview(bool forceManual)
        {
            bool manual = forceManual || _cmbMode.SelectedIndex == 1;
            try
            {
                Render(_txtHFrom.Text, _txtHTo.Text, manual ? (double)_nudHTx.Value : 0d, manual ? (double)_nudHTy.Value : 0d, _picHorizontal, _txtHTx, _txtHTy, _txtHTheta);
                Render(_txtVFrom.Text, _txtVTo.Text, manual ? (double)_nudVTx.Value : 0d, manual ? (double)_nudVTy.Value : 0d, _picVertical, _txtVTx, _txtVTy, _txtVTheta);
                _lblStatus.Text = "Ready";
            }
            catch (Exception ex)
            {
                _lblStatus.Text = ex.Message;
            }
        }

        private static void Render(string pathA, string pathB, double tx, double ty, PictureBox target, TextBox txBox, TextBox tyBox, TextBox thetaBox)
        {
            if (string.IsNullOrWhiteSpace(pathA) || string.IsNullOrWhiteSpace(pathB))
                return;

            using (var a = Cv2.ImRead(pathA, ImreadModes.Color))
            using (var b = Cv2.ImRead(pathB, ImreadModes.Color))
            {
                if (a.Empty() || b.Empty())
                    return;

                int left = Math.Min(0, (int)Math.Floor(tx));
                int top = Math.Min(0, (int)Math.Floor(ty));
                int right = Math.Max(a.Width, (int)Math.Ceiling(tx) + b.Width);
                int bottom = Math.Max(a.Height, (int)Math.Ceiling(ty) + b.Height);
                int w = Math.Max(1, right - left);
                int h = Math.Max(1, bottom - top);

                using (var canvasA = new Mat(h, w, MatType.CV_8UC3, Scalar.All(0)))
                using (var canvasB = new Mat(h, w, MatType.CV_8UC3, Scalar.All(0)))
                using (var merged = new Mat())
                {
                    var roiA = new Rect(-left, -top, a.Width, a.Height);
                    var roiB = new Rect((int)Math.Round(tx) - left, (int)Math.Round(ty) - top, b.Width, b.Height);
                    a.CopyTo(new Mat(canvasA, roiA));
                    b.CopyTo(new Mat(canvasB, roiB));
                    Cv2.AddWeighted(canvasA, 0.5, canvasB, 0.5, 0, merged);

                    var bmp = BitmapConverter.ToBitmap(merged);
                    var old = target.Image;
                    target.Image = bmp;
                    old?.Dispose();
                }
            }

            txBox.Text = tx.ToString("0.###");
            tyBox.Text = ty.ToString("0.###");
            thetaBox.Text = "0";
        }

        private static void ConfigureNud(NumericUpDown nud)
        {
            nud.DecimalPlaces = 2;
            nud.Minimum = -100000;
            nud.Maximum = 100000;
            nud.Dock = DockStyle.Fill;
        }

        private static void InitReadonly(TextBox tb)
        {
            tb.Dock = DockStyle.Fill;
            tb.ReadOnly = true;
        }

        private static void PickFile(TextBox target)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image files|*.bmp;*.png;*.jpg;*.jpeg;*.tif;*.tiff|All files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                    target.Text = ofd.FileName;
            }
        }
    }
}
