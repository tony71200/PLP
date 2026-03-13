using OpenCvSharp;
using OpenCvSharp.Extensions;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace StitchingImage.Stitch_Tools.DesignControls
{
    public class ExternalOffsetPreviewControl : UserControl
    {
        private readonly TextBox _txtHA;
        private readonly TextBox _txtHB;
        private readonly NumericUpDown _nudHTx;
        private readonly NumericUpDown _nudHTy;
        private readonly Button _btnHRun;
        private readonly PictureBox _picH;

        private readonly TextBox _txtVA;
        private readonly TextBox _txtVB;
        private readonly NumericUpDown _nudVTx;
        private readonly NumericUpDown _nudVTy;
        private readonly Button _btnVRun;
        private readonly PictureBox _picV;

        public ExternalOffsetPreviewControl()
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            Controls.Add(layout);

            layout.Controls.Add(BuildPanel("Horizontal", out _txtHA, out _txtHB, out _nudHTx, out _nudHTy, out _btnHRun, out _picH), 0, 0);
            layout.Controls.Add(BuildPanel("Vertical", out _txtVA, out _txtVB, out _nudVTx, out _nudVTy, out _btnVRun, out _picV), 1, 0);

            _btnHRun.Click += (s, e) => RunPreview(_txtHA.Text, _txtHB.Text, (double)_nudHTx.Value, (double)_nudHTy.Value, _picH);
            _btnVRun.Click += (s, e) => RunPreview(_txtVA.Text, _txtVB.Text, (double)_nudVTx.Value, (double)_nudVTy.Value, _picV);
        }

        private Control BuildPanel(string title, out TextBox txtA, out TextBox txtB, out NumericUpDown nudTx, out NumericUpDown nudTy, out Button btnRun, out PictureBox pic)
        {
            var grp = new GroupBox { Text = title, Dock = DockStyle.Fill };
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 4 };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 55));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            grp.Controls.Add(panel);

            txtA = new TextBox { Dock = DockStyle.Fill };
            txtB = new TextBox { Dock = DockStyle.Fill };
            nudTx = new NumericUpDown { DecimalPlaces = 2, Minimum = -100000, Maximum = 100000, Dock = DockStyle.Fill };
            nudTy = new NumericUpDown { DecimalPlaces = 2, Minimum = -100000, Maximum = 100000, Dock = DockStyle.Fill };
            btnRun = new Button { Text = "Check", Dock = DockStyle.Fill };
            pic = new PictureBox { Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom };

            var btnA = new Button { Text = "...", Dock = DockStyle.Fill };
            var btnB = new Button { Text = "...", Dock = DockStyle.Fill };
            btnA.Click += (s, e) => PickFile(txtA);
            btnB.Click += (s, e) => PickFile(txtB);

            panel.Controls.Add(new Label { Text = "Img A", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 0);
            panel.Controls.Add(txtA, 1, 0); panel.Controls.Add(btnA, 2, 0);
            panel.Controls.Add(new Label { Text = "Img B", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 1);
            panel.Controls.Add(txtB, 1, 1); panel.Controls.Add(btnB, 2, 1);
            panel.Controls.Add(new Label { Text = "Tx", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 2);
            panel.Controls.Add(nudTx, 1, 2);
            panel.Controls.Add(new Label { Text = "Ty", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 2, 2);
            panel.Controls.Add(nudTy, 3, 2);
            panel.Controls.Add(btnRun, 2, 0);
            panel.SetRowSpan(pic, 1);
            panel.Controls.Add(pic, 0, 3);
            panel.SetColumnSpan(pic, 4);
            return grp;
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

        private static void RunPreview(string aPath, string bPath, double tx, double ty, PictureBox pic)
        {
            if (string.IsNullOrWhiteSpace(aPath) || string.IsNullOrWhiteSpace(bPath))
                return;
            using (var a = Cv2.ImRead(aPath, ImreadModes.Color))
            using (var b = Cv2.ImRead(bPath, ImreadModes.Color))
            {
                if (a.Empty() || b.Empty())
                    return;
                int w = Math.Max(a.Width, b.Width + (int)Math.Abs(tx));
                int h = Math.Max(a.Height, b.Height + (int)Math.Abs(ty));
                using (var canvas = new Mat(h * 2, w * 2, MatType.CV_8UC3, Scalar.Black))
                {
                    var ax = w / 2;
                    var ay = h / 2;
                    a.CopyTo(new Mat(canvas, new Rect(ax, ay, a.Width, a.Height)));
                    int bx = ax + (int)Math.Round(tx);
                    int by = ay + (int)Math.Round(ty);
                    bx = Math.Max(0, Math.Min(canvas.Width - b.Width, bx));
                    by = Math.Max(0, Math.Min(canvas.Height - b.Height, by));
                    Cv2.AddWeighted(new Mat(canvas, new Rect(ax, ay, a.Width, a.Height)), 0.5, new Mat(canvas, new Rect(ax, ay, a.Width, a.Height)), 0.5, 0);
                    b.CopyTo(new Mat(canvas, new Rect(bx, by, b.Width, b.Height)));
                    var bmp = BitmapConverter.ToBitmap(canvas);
                    var old = pic.Image;
                    pic.Image = bmp;
                    old?.Dispose();
                }
            }
        }
    }
}
