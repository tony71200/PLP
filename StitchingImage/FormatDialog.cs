using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using StitchingImage.Stitch_Tools.RobotManager;
using StitchingImage.Stitch_Tools.Utils;

namespace StitchingImage
{
    public class FormatDialog : Form
    {
        private readonly TextBox _txtPattern = new TextBox();
        private readonly ListBox _lstKeywords = new ListBox();
        private readonly ListBox _lstFiles = new ListBox();
        private readonly TextBox _txtGroup = new TextBox();
        private readonly TextBox _txtId = new TextBox();
        private readonly TextBox _txtPosition = new TextBox();
        private readonly TextBox _txtX = new TextBox();
        private readonly TextBox _txtY = new TextBox();
        private readonly Label _lblStatus = new Label();

        public string Pattern => _txtPattern.Text.Trim();

        public FormatDialog(string pattern, string[] sampleFiles)
        {
            Text = "Format Parser";
            Width = 980;
            Height = 620;
            StartPosition = FormStartPosition.CenterParent;

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            Controls.Add(root);

            var top = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 };
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
            top.Controls.Add(new Label { Text = "Format", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 0);
            _txtPattern.Dock = DockStyle.Fill;
            _txtPattern.AllowDrop = true;
            _txtPattern.DragEnter += (s, e) => e.Effect = e.Data.GetDataPresent(typeof(string)) ? DragDropEffects.Copy : DragDropEffects.None;
            _txtPattern.DragDrop += (s, e) => InsertKeyword(e.Data.GetData(typeof(string)) as string);
            _txtPattern.Text = pattern;
            top.Controls.Add(_txtPattern, 1, 0);

            var btnApply = new Button { Text = "Apply", Dock = DockStyle.Fill };
            btnApply.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            top.Controls.Add(btnApply, 2, 0);

            var btnCheck = new Button { Text = "Check", Dock = DockStyle.Fill };
            btnCheck.Click += (s, e) => CheckCurrent();
            top.Controls.Add(btnCheck, 3, 0);
            root.Controls.Add(top, 0, 0);

            var middle = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            _lstKeywords.Dock = DockStyle.Fill;
            _lstKeywords.Items.AddRange(new object[] { "<group_id>", "<id>", "<index>", "<x>", "<y>", "[mask]" });
            _lstKeywords.MouseDown += (s, e) =>
            {
                if (_lstKeywords.SelectedItem != null)
                    _lstKeywords.DoDragDrop(_lstKeywords.SelectedItem.ToString(), DragDropEffects.Copy);
            };
            middle.Controls.Add(Group("Keyword", _lstKeywords), 0, 0);

            _lstFiles.Dock = DockStyle.Fill;
            _lstFiles.Items.AddRange((sampleFiles ?? Array.Empty<string>()).Cast<object>().ToArray());
            if (_lstFiles.Items.Count > 0) _lstFiles.SelectedIndex = 0;
            middle.Controls.Add(Group("Sample file name image", _lstFiles), 1, 0);
            root.Controls.Add(middle, 0, 1);

            var results = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 10 };
            for (int i = 0; i < 10; i++) results.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10));
            AddResultField(results, "Group Id", _txtGroup, 0);
            AddResultField(results, "Id", _txtId, 2);
            AddResultField(results, "Position", _txtPosition, 4);
            AddResultField(results, "X", _txtX, 6);
            AddResultField(results, "Y", _txtY, 8);
            root.Controls.Add(results, 0, 2);

            var bottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            _lblStatus.Dock = DockStyle.Fill;
            _lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            _lblStatus.Text = "Ready";
            bottom.Controls.Add(_lblStatus, 0, 0);
            var btnCancel = new Button { Text = "Cancel", Dock = DockStyle.Right, Width = 120 };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            bottom.Controls.Add(btnCancel, 1, 0);
            root.Controls.Add(bottom, 0, 3);
        }

        private static GroupBox Group(string text, Control content)
        {
            var g = new GroupBox { Text = text, Dock = DockStyle.Fill };
            g.Controls.Add(content);
            return g;
        }

        private void InsertKeyword(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return;
            var pos = _txtPattern.SelectionStart;
            _txtPattern.Text = _txtPattern.Text.Insert(pos, keyword);
            _txtPattern.SelectionStart = pos + keyword.Length;
            _txtPattern.Focus();
        }

        private static void AddResultField(TableLayoutPanel panel, string label, TextBox value, int col)
        {
            panel.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, col, 0);
            panel.SetColumnSpan(value, 2);
            value.ReadOnly = true;
            value.Dock = DockStyle.Fill;
            panel.Controls.Add(value, col, 1);
        }

        private void CheckCurrent()
        {
            var fileName = _lstFiles.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(fileName))
            {
                _lblStatus.Text = "No sample filename to check.";
                return;
            }

            if (!FilenameParser.TryParseWithPattern(fileName, Pattern, true, out ImageInfo info, out var err))
            {
                _txtGroup.Text = _txtId.Text = _txtPosition.Text = _txtX.Text = _txtY.Text = string.Empty;
                _lblStatus.Text = $"Parse failed: {err}";
                return;
            }

            _txtGroup.Text = info.GroupId.ToString(CultureInfo.InvariantCulture);
            _txtId.Text = info.ImageId.ToString(CultureInfo.InvariantCulture);
            _txtPosition.Text = info.PositionId.HasValue ? info.PositionId.Value.ToString(CultureInfo.InvariantCulture) : "None";
            _txtX.Text = double.IsNaN(info.XRobot) ? "N/A" : info.XRobot.ToString("0.###", CultureInfo.InvariantCulture);
            _txtY.Text = double.IsNaN(info.YRobot) ? "N/A" : info.YRobot.ToString("0.###", CultureInfo.InvariantCulture);
            _lblStatus.Text = "Parse success.";
        }
    }
}
