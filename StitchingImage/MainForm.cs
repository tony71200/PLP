using StitchingImage.Stitch_Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;

namespace StitchingImage
{
    public partial class MainForm : Form
    {
        private readonly AppSettings _settings;
        private readonly ImageStore _store = new ImageStore();
        private OrderedGroupResult _current;
        private int? _currentGroupId;
        private string _lastFolder;
        public MainForm(AppSettings settings)
        {
            _settings = settings ?? new AppSettings();
            InitializeComponent();
            _cmbMode.SelectedIndex = 1;
            _cmbCorner.SelectedIndex = 0;
            _cmbRobotDir.SelectedIndex = 1;
            _cmbMode.SelectedIndexChanged += (s, e) => RecomputeCurrent();
            _cmbCorner.SelectedIndexChanged += (s, e) => RecomputeCurrent();
            _cmbRobotDir.SelectedIndexChanged += (s, e) => RecomputeCurrent();

        }

        private OrderMode CurrentMode => _cmbMode.SelectedIndex == 1 ? OrderMode.Branch : OrderMode.Snake;
        private StartCorner CurrentCorner
        {
            get
            {
                switch (_cmbCorner.SelectedIndex)
                {
                    case 0: return StartCorner.TopLeft;
                    case 1: return StartCorner.TopRight;
                    case 2: return StartCorner.BottomLeft;
                    case 3: return StartCorner.BottomRight;
                    default: return StartCorner.TopLeft;
                }
            }
        }

        private RobotDirection CurrentRobotDir
        {
            get
            {
                switch (_cmbRobotDir.SelectedIndex)
                {
                    case 0: return RobotDirection.Left;
                    case 1: return RobotDirection.Right;
                    case 2: return RobotDirection.Up;
                    case 3: return RobotDirection.Down;
                    default: return RobotDirection.Right;
                }
            }
        }
        private void ReloadCurrentFolderIfAny()
        {
            if (!string.IsNullOrWhiteSpace(_lastFolder) && Directory.Exists(_lastFolder))
                LoadFolder(_lastFolder);
        }

        private void LoadFolder(string folder)
        {
            _lastFolder = folder;
            _store.Clear();
            _current = null;
            _currentGroupId = null;

            var invertX = _chkInvertX.Checked;

            var exts = new[] { ".bmp", ".png", ".jpg", ".jpeg", ".tif", ".tiff" };
            var files = Directory.EnumerateFiles(folder)
                .Where(f => exts.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
                .OrderBy(f => f)
                .ToArray();

            int parsed = 0;
            foreach (var f in files)
            {
                ImageInfo info;
                if (!FilenameParser.TryParse(f, invertX, out info)) continue;
                _store.Add(info);
                parsed++;
            }

            _lstGroups.Items.Clear();
            foreach (var gid in _store.GroupIds)
                _lstGroups.Items.Add(gid);

            _lblStatus.Text = $"Folder: {folder} | Files: {files.Length} | Parsed: {parsed} | Groups: {_store.GroupIds.Count}";
            // persist immediately
            _settings.LastFolderPath = _lastFolder ?? string.Empty;
            _settings.Save();
            if (_lstGroups.Items.Count > 0)
                _lstGroups.SelectedIndex = 0;
            else
            {
                _canvas.SetData(null);
                _offsetPreview.SetData(null);
            }
        }

        private void RecomputeCurrent()
        {
            if (_currentGroupId == null) return;

            ImageInfo[] images;
            if (!_store.TryGetGroup(_currentGroupId.Value, out images)) return;

            var opt = new OrderOptions
            {
                GapFactor = (double)_nudGap.Value,
                RowFactor = (double)_nudRow.Value,
                InvertXOnParse = _chkInvertX.Checked,
                Mode = CurrentMode,
                StartCorner = CurrentCorner,
                RobotDirection = CurrentRobotDir
            };

            _current = RobotOrderer.BuildOrdersForGroup(_currentGroupId.Value, images, opt);
            _lblStatus.Text = $"Group {_current.GroupId}: imgs={images.Length} | orders={_current.Components.Length}";
            var graph = _current.Components[0].Graph;
            //var (from, to) = OrderFlattener.Flatten(graph);
            _canvas.SetData(_current);
            _offsetPreview.SetData(_current);
        }

        private void SelectFolderAndLoad(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog
            {
                Description = "Select the folder containing the CameraImage...",
                ShowNewFolderButton = false,
                SelectedPath = !string.IsNullOrWhiteSpace(_lastFolder) ? _lastFolder : ""
            })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                lbl_dir.Text = dlg.SelectedPath;
                LoadFolder(dlg.SelectedPath);
            }
        }

        private void OnGroupSelected(object sender, EventArgs e)
        {
            if (!(_lstGroups.SelectedItem is int gid)) return;
            _currentGroupId = gid;
            RecomputeCurrent();
        }

        private void _nudGap_ValueChanged(object sender, EventArgs e)
        {
            RecomputeCurrent();
        }

        private void _nudRow_ValueChanged(object sender, EventArgs e)
        {
            RecomputeCurrent();
        }

        private void _chkInvertX_CheckedChanged(object sender, EventArgs e)
        {
            RecomputeCurrent();
            ReloadCurrentFolderIfAny();
        }

        private void _chkStartRTL_CheckedChanged(object sender, EventArgs e)
        {
            ReloadCurrentFolderIfAny();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_settings.LastFolderPath) && Directory.Exists(_settings.LastFolderPath))
                LoadFolder(_settings.LastFolderPath);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _settings.LastFolderPath = _lastFolder ?? string.Empty;
            _settings.Save();
        }

        private void run_btn_Click(object sender, EventArgs e)
        {
            var comp = _current.Components;
            //var stitch_cfg = new StitchingConfig();
            //PairTest.TestOneEdge(cmp[0], stitch_cfg);
            
            var cfg = new StitchRunConfig
            {
                MatchCfg = new StitchingConfig
                {
                    WorkMegapix = 10,
                    RoiMatchFraction = 0.35,
                    RansacThresh = 5
                },
                UseRigidForGlobal = true,
                ComposeMegapix = 10,
                MaxCanvasMegapix = 250,
                FallbackOffsetHorizontal = (-15, -339),
                FallbackOffsetVertical = (-311, -13)
            };
            using (var res = OrderStitchRunner.TestOneComponentAndStitch(comp[0], cfg, @"D:\order0_1.jpg"))
            {
                Debug.WriteLine($"Matching(ms)={res.MatchingMs:0.##}, Stitching(ms)={res.StitchingMs:0.##}, out={res.OutputPath}");
                

                var bad = res.EdgeTransforms.Count(er => !er.Ok);
                Debug.WriteLine($"Edges total={res.EdgeTransforms.Count}, bad={bad}, fallback={res.EdgeTransforms.Count(er => er.UsedFallback)}");
            }
        }
    }
}
