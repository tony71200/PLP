using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StitchingImage.Stitch_Tools
{
    public class ImagePreviewControl : Control
    {
        private Bitmap _image;
        private float _scale = 1f;
        private PointF _offset = new PointF(0, 0);
        private bool _panning;
        private Point _lastMouse;

        public ImagePreviewControl()
        {
            DoubleBuffered = true;
            BackColor = Color.Black;
            TabStop = true;
        }

        public void SetImage(Bitmap image, bool preserveView = true)
        {
            var hadImage = _image != null;
            _image?.Dispose();
            _image = image;
            if (!preserveView || !hadImage)
                FitToWindow();
            Invalidate();
        }

        public void ResetView()
        {
            FitToWindow();
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _image?.Dispose();
                _image = null;
            }
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.Clear(BackColor);
            if (_image == null)
                return;

            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.TranslateTransform(_offset.X, _offset.Y);
            e.Graphics.ScaleTransform(_scale, _scale);
            e.Graphics.DrawImage(_image, 0, 0, _image.Width, _image.Height);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (_image == null)
                return;

            var oldScale = _scale;
            var delta = e.Delta > 0 ? 1.1f : 0.9f;
            _scale = Math.Max(0.1f, Math.Min(10f, _scale * delta));

            var mousePos = e.Location;
            var dx = mousePos.X - _offset.X;
            var dy = mousePos.Y - _offset.Y;
            var scaleRatio = _scale / oldScale;
            _offset = new PointF(mousePos.X - dx * scaleRatio, mousePos.Y - dy * scaleRatio);
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _panning = true;
                _lastMouse = e.Location;
                Focus();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_panning)
            {
                var dx = e.Location.X - _lastMouse.X;
                var dy = e.Location.Y - _lastMouse.Y;
                _offset = new PointF(_offset.X + dx, _offset.Y + dy);
                _lastMouse = e.Location;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _panning = false;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            FitToWindow();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.R)
            {
                ResetView();
                e.Handled = true;
            }
        }

        private void FitToWindow()
        {
            if (_image == null || Width <= 0 || Height <= 0)
                return;

            var scaleX = Width / (float)_image.Width;
            var scaleY = Height / (float)_image.Height;
            _scale = Math.Min(scaleX, scaleY);
            if (_scale <= 0)
                _scale = 1f;

            var drawW = _image.Width * _scale;
            var drawH = _image.Height * _scale;
            _offset = new PointF((Width - drawW) / 2f, (Height - drawH) / 2f);
        }
    }
}
