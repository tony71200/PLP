using StitchingImage.Connection;
using StitchingImage.Stitch_Tools.Matcher;
using StitchingImage.Stitch_Tools.RobotManager;
using StitchingImage.Stitch_Tools.Utils;
using StitchingImageRunner = StitchingImage.Stitch_Tools.RobotManager.StitchingImage;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace StitchingImage
{
    public partial class MainForm : Form
    {
        private readonly AppSettings _settings;
        private readonly ImageStore _store = new ImageStore();
        private OrderedGroupResult _current;
        private int? _currentGroupId;
        private int? _requestedGroupId;
        private string _lastFolder;
        private string _outputFolder;
        private string _filenamePattern;
        private readonly StitchingConfig _matchConfig;
        private readonly SystemConfig _systemConfig;
        private readonly TcpConnectionManager _connectionManager = new TcpConnectionManager();
        private bool _applyingSystemConfig;
        private FileSystemWatcher _systemConfigWatcher;
        private bool _isStitching;
        private bool _pendingSystemConfigReload;
        private bool _reloadScheduled;
        private bool _reloadInProgress;
        private DateTime _lastSystemConfigWriteUtc;
        private CancellationTokenSource _stitchCts;
        private readonly Color _tcpButtonDefaultColor;
        private int _lastLoadFileCount;
        private int _lastLoadParsedCount;
        private string _lastLoadSampleImagePath;
        private System.Windows.Forms.Button _btnChangeFormat;
        private System.Windows.Forms.Button _btnReloadByPattern;

        public MainForm(AppSettings settings)
        {
            _settings = settings ?? new AppSettings();
            _matchConfig = _settings.MatchConfig?.Clone() ?? new StitchingConfig();
            _systemConfig = _settings.SystemConfig?.Clone() ?? new SystemConfig();
            InitializeComponent();
// [Antigravity] [Change time: 260318] [Hooks relocated from ConfigureFilenamePatternLayout]
//            ConfigureFilenamePatternLayout();
            _btnChangeFormat.Click += (s, e) => OpenFormatDialog();
            _btnReloadByPattern.Click += (s, e) => ReloadCurrentFolderIfAny();
            _filenamePattern = _settings.FilenamePattern ?? string.Empty;
            _txtFilenamePattern.Text = _filenamePattern;
            _txtFilenamePattern.ReadOnly = true;
            _chkSnakeByIndex.CheckedChanged += (s, e) => { RecomputeCurrent(); UpdateOrderMode(); };
            _cmbMatchMethod.Items.AddRange(new object[]
            {
                "Coarse+Fine",
                "ORB",
                "ORB+PhaseCorr",
                "SIFT",
                "BRISK",
                "Manual",
                "PhaseCorr"
            });
            _cmbMode.SelectedIndex = 1;
// [Antigravity] [Change time: 260318] [Merge Corner and RobotDir]
//            _cmbCorner.SelectedIndex = 0;
//            _cmbRobotDir.SelectedIndex = 1;
            _cmbScanDirection.SelectedIndex = 0;
            _cmbClusterOrder.SelectedIndex = 1;
            ApplySystemConfigToUi();
            _cmbMatchMethod.SelectedIndex = MatchMethodIndex(_matchConfig.Method);
            _cmbMode.SelectedIndexChanged += (s, e) =>
            {
                RecomputeCurrent();
                UpdateOrderMode();
            };
// [Antigravity] [Change time: 260318] [Merged scan direction listener]
/*
            _cmbCorner.SelectedIndexChanged += (s, e) =>
            {
                RecomputeCurrent();
                UpdateCorner();
            };
            _cmbRobotDir.SelectedIndexChanged += (s, e) =>
            {
                RecomputeCurrent();
                UpdateRobotDir();
            };
*/
            _cmbScanDirection.SelectedIndexChanged += (s, e) =>
            {
                RecomputeCurrent();
                UpdateScanDirection();
            };
            _cmbClusterOrder.SelectedIndexChanged += (s, e) =>
            {
                RecomputeCurrent();
                UpdateClusterOrder();
            };
            _cmbMatchMethod.SelectedIndexChanged += (s, e) => UpdateMatchMethod();
            // Tony 20260202 Send log output to LOG_<level>_<YYYYMMDD>.txt.
            Logger.Initialize(Log_ListBox, Environment.CurrentDirectory);
            Logger.Info("Application initialized.");
            EnsurePreviewControls();
            _offsetPreview.SetMatchConfig(_matchConfig);
            UpdateMatchMethod();
            nudAlpha.ValueChanged += (s, e) => ApplyConfigChanges();
            nudBeta.ValueChanged += (s, e) => ApplyConfigChanges();
            _nudPreviewMp.ValueChanged += (s, e) => UpdateSystemConfigFromUi();
            num_flynode.ValueChanged += (s, e) => RecomputeCurrent();
            nudAlpha.Value = (decimal)_matchConfig.ConvertAlpha;
            nudBeta.Value = (decimal)_matchConfig.ConvertBeta;

            _configGrid.Initialize(_matchConfig, SaveConfigChanges);
            _systemConfigGrid.Initialize(_systemConfig, SaveSystemConfigChanges);
            _connectionManager.StateChanged += (c,s) => OnConnectionStateChanged(c, s);
            // Tony 20260202 Wire protocol events to ISP-only protocol view.
            _connectionManager.ProtocolSent += message => AppendProtocolMessage(_txtIspSent, message);
            _connectionManager.ProtocolReceived += message => AppendProtocolMessage(_txtIspReceived, message);
            _connectionManager.ProtocolData += message => AppendProtocolMessage(_txtIspData, message);
            _connectionManager.ProtocolStatus += message => AppendProtocolMessage(_txtIspStatus, message);
            _connectionManager.StitchRequested += OnStitchRequested;
            // Tony 20260202 Provide stitching state for TCP BUSY responses.
            _connectionManager.IsStitching = () => _isStitching;
            _connectionManager.StitchStopRequested += reason => StopStitching(reason);
            cnt_btn.Click += (s, e) => ToggleConnection();
            tcp_txt.Text = "Disconnected";
            _tcpButtonDefaultColor = cnt_btn.BackColor;
#if DEBUG
            // Tony 20260202 Populate protocol response samples for AH01 in DEBUG.
            InitializeProtocolSamples();
            _btnSendToAh01.Click += async (s, e) => await SendProtocolSampleAsync();
#else
            // Tony 20260203 Hide protocol sample controls in Release builds.
            _cmbProtocolSamples.Visible = false;
            _btnSendToAh01.Visible = false;
#endif
            StartSystemConfigWatcher();
        }

        private void EnsurePreviewControls()
        {
            if (_offsetPreview == null)
            {
                _offsetPreview = new Stitch_Tools.DesignControls.OffsetPreviewControl
                {
                    Dock = DockStyle.Fill,
                    Name = "_offsetPreview"
                };

                if (tabPage2 != null)
                {
                    tabPage2.Controls.Clear();
                    tabPage2.Controls.Add(_offsetPreview);
                }
            }

            if (_canvas == null)
            {
                _canvas = new Stitch_Tools.DesignControls.PathCanvasControl
                {
                    Dock = DockStyle.Fill,
                    Name = "_canvas"
                };

                if (splitOrderPrev != null)
                {
                    splitOrderPrev.Panel1.Controls.Clear();
                    splitOrderPrev.Panel1.Controls.Add(_canvas);
                }
            }
        }

        private OrderMode CurrentMode
        {
            get
            {
                switch (_cmbMode.SelectedIndex)
                {
                    case 0:
                        return _chkSnakeByIndex.Checked ? OrderMode.Snake : OrderMode.Branch;
                    case 2:
                        return OrderMode.BranchDown;
                    default:
                        return OrderMode.Branch;
                }
            }
        }

        private void UpdateOrderMode()
        {
            switch (_cmbMode.SelectedIndex)
            {
                case 0:
                    _systemConfig.OrderMode = _chkSnakeByIndex.Checked ? OrderMode.Snake : OrderMode.Branch; break;
                case 2:
                    _systemConfig.OrderMode = OrderMode.BranchDown; break;
                default:
                    _systemConfig.OrderMode = OrderMode.Branch; break;
            }
            _systemConfigGrid.RefreshValues();
            SaveSystemConfigChanges();
        }
        private ClusterOrderMode CurrentClusterOrder => _cmbClusterOrder.SelectedIndex == 1
            ? ClusterOrderMode.Position
            : ClusterOrderMode.Coordinates;
        private void UpdateClusterOrder()
        {
            switch (_cmbClusterOrder.SelectedIndex)
            {
                case 0:
                    _systemConfig.ClusterOrderMode = ClusterOrderMode.Coordinates; break;
                case 1:
                default:
                    _systemConfig.ClusterOrderMode = ClusterOrderMode.Position; break;
            }
            _systemConfigGrid.RefreshValues();
            SaveSystemConfigChanges();
        }
// [Antigravity] [Change time: 260318] [Merged StartCorner and RobotMovement]
/*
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

        private void UpdateCorner()
        {
            switch (_cmbCorner.SelectedIndex)
            {
                case 0:
                    _systemConfig.StartCorner = StartCorner.TopLeft; break;
                case 1:
                    _systemConfig.StartCorner = StartCorner.TopRight; break;
                case 2:
                    _systemConfig.StartCorner = StartCorner.BottomLeft; break;
                case 3:
                    _systemConfig.StartCorner = StartCorner.BottomRight; break;
                default: _systemConfig.StartCorner = StartCorner.TopLeft; break;
            }
            Logger.Info($"StartCorner set to {_systemConfig.StartCorner}.");
            _systemConfigGrid.RefreshValues();
            SaveSystemConfigChanges();
        }

        private RobotMovement CurrentRobotDir
        {
            get
            {
                switch (_cmbRobotDir.SelectedIndex)
                {
                    case 0: return RobotMovement.Left;
                    case 1: return RobotMovement.Right;
                    case 2: return RobotMovement.Up;
                    case 3: return RobotMovement.Down;
                    default: return RobotMovement.Right;
                }
            }
        }
        private void UpdateRobotDir()
        {
            switch (_cmbRobotDir.SelectedIndex)
            {
                case 0:
                    _systemConfig.RobotMovement = RobotMovement.Left; break;
                case 1:
                    _systemConfig.RobotMovement = RobotMovement.Right; break;
                case 2:
                    _systemConfig.RobotMovement = RobotMovement.Up; break;
                case 3:
                    _systemConfig.RobotMovement = RobotMovement.Down; break;
                default: _systemConfig.RobotMovement = RobotMovement.Left; break;
            }
            Logger.Info($"RobotMovement set to {_systemConfig.RobotMovement}.");
            _systemConfigGrid.RefreshValues();
            SaveSystemConfigChanges();
        }
*/
        private void UpdateScanDirection()
        {
            switch (_cmbScanDirection.SelectedIndex)
            {
                case 0: _systemConfig.StartCorner = StartCorner.TopLeft; _systemConfig.RobotMovement = RobotMovement.Right; break;
                case 1: _systemConfig.StartCorner = StartCorner.TopLeft; _systemConfig.RobotMovement = RobotMovement.Down; break;
                case 2: _systemConfig.StartCorner = StartCorner.TopRight; _systemConfig.RobotMovement = RobotMovement.Left; break;
                case 3: _systemConfig.StartCorner = StartCorner.TopRight; _systemConfig.RobotMovement = RobotMovement.Down; break;
                case 4: _systemConfig.StartCorner = StartCorner.BottomLeft; _systemConfig.RobotMovement = RobotMovement.Right; break;
                case 5: _systemConfig.StartCorner = StartCorner.BottomLeft; _systemConfig.RobotMovement = RobotMovement.Up; break;
                case 6: _systemConfig.StartCorner = StartCorner.BottomRight; _systemConfig.RobotMovement = RobotMovement.Left; break;
                case 7: _systemConfig.StartCorner = StartCorner.BottomRight; _systemConfig.RobotMovement = RobotMovement.Up; break;
                default: _systemConfig.StartCorner = StartCorner.TopLeft; _systemConfig.RobotMovement = RobotMovement.Right; break;
            }
            Logger.Info($"Scan Direction set to {_systemConfig.StartCorner} -> {_systemConfig.RobotMovement}.");
            _systemConfigGrid.RefreshValues();
            SaveSystemConfigChanges();
        }

        private void UpdateMatchMethod()
        {
            switch (_cmbMatchMethod.SelectedIndex)
            {
                case 0:
                    _matchConfig.Method = Method.CoarseFine;
                    break;
                case 1:
                    _matchConfig.Method = Method.Orb;
                    break;
                case 2:
                    _matchConfig.Method = Method.OrbPharse;
                    break;
                case 3:
                    _matchConfig.Method = Method.Sift;
                    break;
                case 4:
                    _matchConfig.Method = Method.Brisk;
                    break;
                case 5:
                    _matchConfig.Method = Method.Manual;
                    break;
                case 6:
                    _matchConfig.Method = Method.PhaseCorr;
                    break;
                default:
                    _matchConfig.Method = Method.CoarseFine;
                    break;
            }
            Logger.Info($"Match method set to {_matchConfig.Method}.");
            _configGrid.RefreshValues();
            SaveConfigChanges();
        }

// [Antigravity] [Change time: 260318] [Dynamic pattern layout removed to Designer]
/*
        private void ConfigureFilenamePatternLayout()
        {
            if (tableLayoutPanel1 == null)
                return;

            tableLayoutPanel1.SuspendLayout();

            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Clear();
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());

            tableLayoutPanel1.SetRow(_btnSelectFolder, 1);
            tableLayoutPanel1.SetRow(lbl_dir, 1);
            tableLayoutPanel1.SetRow(_lblOutput, 2);
            tableLayoutPanel1.SetRow(_txtOutput, 2);
            tableLayoutPanel1.SetRow(_btnOutputBrowse, 2);
            tableLayoutPanel1.SetRow(label1, 3);
            tableLayoutPanel1.SetRow(_nudGap, 3);
            tableLayoutPanel1.SetRow(label2, 3);
            tableLayoutPanel1.SetRow(_nudRow, 3);
            tableLayoutPanel1.SetRow(label6, 4);
            tableLayoutPanel1.SetRow(nudAlpha, 4);
            tableLayoutPanel1.SetRow(label7, 4);
            tableLayoutPanel1.SetRow(nudBeta, 4);

            _txtFilenamePattern.Visible = true;
            _txtFilenamePattern.ReadOnly = true;
            tableLayoutPanel1.Controls.Add(_txtFilenamePattern, 0, 0);
            tableLayoutPanel1.SetColumnSpan(_txtFilenamePattern, 2);

            _btnChangeFormat = new System.Windows.Forms.Button
            {
                Name = "_btnChangeFormat",
                Text = "Change Format",
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 1, 2, 1)
            };
            _btnChangeFormat.Click += (s, e) => OpenFormatDialog();
            tableLayoutPanel1.Controls.Add(_btnChangeFormat, 2, 0);

            _btnReloadByPattern = new System.Windows.Forms.Button
            {
                Name = "_btnReloadByPattern",
                Text = "Reload",
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 1, 2, 1)
            };
            _btnReloadByPattern.Click += (s, e) => ReloadCurrentFolderIfAny();
            tableLayoutPanel1.Controls.Add(_btnReloadByPattern, 3, 0);

            // hide old controls in TCP panel to avoid layout shift
            if (_lblFilenamePattern != null) _lblFilenamePattern.Visible = false;
            if (_lblFilenamePatternStatus != null) _lblFilenamePatternStatus.Visible = false;
            if (IP_panel != null) IP_panel.Size = new Size(259, 156);

            tableLayoutPanel1.ResumeLayout();
        }
*/

        private void OpenFormatDialog()
        {
            var files = Array.Empty<string>();
            if (!string.IsNullOrWhiteSpace(_lastFolder) && Directory.Exists(_lastFolder))
            {
                var exts = new[] { ".bmp", ".png", ".jpg", ".jpeg", ".tif", ".tiff" };
                files = Directory.EnumerateFiles(_lastFolder)
                    .Where(f => exts.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
                    .Select(Path.GetFileName)
                    .OrderBy(x => x)
                    .ToArray();
            }

            using (var dlg = new FormatDialog(_txtFilenamePattern.Text, files))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                _txtFilenamePattern.Text = dlg.Pattern;
                ApplyFilenamePatternFromUi();
                ReloadCurrentFolderIfAny();
            }
        }

        private static int MatchMethodIndex(Method method)
        {
            switch (method)
            {
                case Method.CoarseFine:
                    return 0;
                case Method.Orb:
                    return 1;
                case Method.OrbPharse:
                    return 2;
                case Method.Sift:
                    return 3;
                case Method.Brisk:
                    return 4;
                case Method.Manual:
                    return 5;
                case Method.PhaseCorr:
                default:
                    return 6;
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
            var hasMissingPositionOrCoordinates = false;
            _lastLoadSampleImagePath = null;
            ApplyFilenamePatternFromUi();
            foreach (var f in files)
            {
                ImageInfo info;
                if (!FilenameParser.TryParse(f, invertX, out info)) continue;
                _store.Add(info);
                parsed++;
                if (!info.PositionId.HasValue || double.IsNaN(info.XRobot) || double.IsNaN(info.YRobot))
                    hasMissingPositionOrCoordinates = true;
                if (_lastLoadSampleImagePath == null)
                    _lastLoadSampleImagePath = f;
            }

            num_flynode.Enabled = hasMissingPositionOrCoordinates;
            _chkInvertX.Enabled = !hasMissingPositionOrCoordinates;
            _cmbClusterOrder.Enabled = !hasMissingPositionOrCoordinates;
            _nudGap.Enabled = !hasMissingPositionOrCoordinates;
            _nudRow.Enabled = !hasMissingPositionOrCoordinates;

            _lastLoadFileCount = files.Length;
            _lastLoadParsedCount = parsed;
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


        private void ApplyFilenamePatternFromUi()
        {
            var raw = _txtFilenamePattern.Text?.Trim() ?? string.Empty;
            try
            {
                FilenameParser.ConfigurePattern(raw);
                _filenamePattern = raw;
                _settings.FilenamePattern = _filenamePattern;
                _settings.Save();
                if (_lblFilenamePatternStatus != null)
                {
                    _lblFilenamePatternStatus.Text = string.IsNullOrWhiteSpace(raw)
                        ? "Using default parser format"
                        : "Pattern active";
                }
            }
            catch (Exception ex)
            {
                if (_lblFilenamePatternStatus != null)
                    _lblFilenamePatternStatus.Text = $"Pattern invalid: {ex.Message}";
            }
        }

        private void RecomputeCurrent()
        {
            if (_applyingSystemConfig)
                return;
            if (_currentGroupId == null) return;

            ImageInfo[] images;
            if (!_store.TryGetGroup(_currentGroupId.Value, out images)) return;

            var opt = new OrderOptions
            {
                GapFactor = (double)_nudGap.Value,
                RowFactor = (double)_nudRow.Value,
                InvertXOnParse = _chkInvertX.Checked,
                Mode = CurrentMode,
// [Antigravity] [Change time: 260318] [Merged StartCorner and RobotMovement]
//                StartCorner = CurrentCorner,
//                RobotMovement = CurrentRobotDir,
                StartCorner = _systemConfig.StartCorner,
                RobotMovement = _systemConfig.RobotMovement,
                ClusterOrder = CurrentClusterOrder,
                FlyNodeInterval = (int)num_flynode.Value
            };

            _current = RobotOrderer.BuildOrdersForGroup(_currentGroupId.Value, images, opt);
            var orderCount = _current?.Components?.Length ?? 0;
            _lblStatus.Text = $"Group {_currentGroupId.Value}: imgs={images.Length} | orders={orderCount}";

            if (_current == null || _current.Components == null || _current.Components.Length == 0)
            {
                _canvas.SetData(null);
                _offsetPreview.SetData(null);
                return;
            }

            _canvas.SetHideAxesWhenNoCoordinates(_current.Components
                .SelectMany(c => c.Points ?? Array.Empty<ImageInfo>())
                .Any(p => double.IsNaN(p.XRobot) || double.IsNaN(p.YRobot)));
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
                Logger.Info($"New Directory: {dlg.SelectedPath}");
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
            UpdateSystemConfigFromUi();
        }

        private void _nudRow_ValueChanged(object sender, EventArgs e)
        {
            RecomputeCurrent();
            UpdateSystemConfigFromUi();
        }

        private void _chkInvertX_CheckedChanged(object sender, EventArgs e)
        {
            if (_applyingSystemConfig)
                return;
            RecomputeCurrent();
            ReloadCurrentFolderIfAny();
        }

        private void _chkStartRTL_CheckedChanged(object sender, EventArgs e)
        {
            ReloadCurrentFolderIfAny();
        }

        private void ApplyConfigChanges()
        {
            if (_matchConfig == null)
                return;

            _matchConfig.ConvertAlpha = (double)nudAlpha.Value;
            _matchConfig.ConvertBeta = (double)nudBeta.Value;
            _configGrid.RefreshValues();
            SaveConfigChanges();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (_systemConfig.AutoLoadLastFolder
                && !string.IsNullOrWhiteSpace(_settings.LastFolderPath)
                && Directory.Exists(_settings.LastFolderPath))
                LoadFolder(_settings.LastFolderPath);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _settings.LastFolderPath = _lastFolder ?? string.Empty;
            _settings.MatchConfig = _matchConfig.Clone();
            _settings.SystemConfig = _systemConfig.Clone();
            _settings.Save();
            _connectionManager.Dispose();
            _systemConfigWatcher?.Dispose();
            Logger.Info("Application closed.");
        }

        private void SaveConfigChanges()
        {
            _settings.MatchConfig = _matchConfig.Clone();
            _settings.Save();
        }

        private void SaveSystemConfigChanges()
        {
            _lastSystemConfigWriteUtc = DateTime.UtcNow;
            _settings.SystemConfig = _systemConfig.Clone();
            _settings.Save();
            ApplySystemConfigToUi();
        }

        private void ToggleConnection()
        {
            if (_connectionManager.State == ConnectionStateTCP.Connected || _connectionManager.State == ConnectionStateTCP.Connecting)
            {
                AppendProtocolMessage(_txtIspSent, $"[{DateTime.Now:HH:mm:ss}] Disconnect request");
                _connectionManager.Stop();
                return;
            }

            var attempts = Math.Max(1, _systemConfig.ConnectAttempts);
            var delaySeconds = Math.Max(0.1, _systemConfig.ConnectDelaySeconds);
            var delay = TimeSpan.FromSeconds(delaySeconds);
            var host = string.IsNullOrWhiteSpace(_systemConfig.RobotHost) ? "127.0.0.1" : _systemConfig.RobotHost;
            var port = _systemConfig.RobotPort;
            AppendProtocolMessage(_txtIspSent, $"[{DateTime.Now:HH:mm:ss}] Connect request to {host}:{port}");
            _connectionManager.Start(host, port, attempts, delay);
        }

        private void OnConnectionStateChanged(ConnectionStateTCP state, string message)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => OnConnectionStateChanged(state, message)));
                return;
            }

            tcp_txt.Text = state == ConnectionStateTCP.Disconnected ? string.Empty : message;
            AppendProtocolMessage(_txtIspReceived, $"[{DateTime.Now:HH:mm:ss}] {message}");
            if (state == ConnectionStateTCP.Connecting || state == ConnectionStateTCP.Connected)
            {
                StatusButton(cnt_btn, true);
            }
            else StatusButton(cnt_btn, false);
            if (_isStitching && !string.IsNullOrWhiteSpace(message)
                && message.IndexOf("STOP", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                StopStitching("TCP/IP stop request received.");
            }
        }

        private void AppendProtocolMessage(System.Windows.Forms.TextBox target, string message)
        {
            if (target == null)
                return;

            if (target.InvokeRequired)
            {
                target.BeginInvoke(new Action(() => AppendProtocolMessage(target, message)));
                return;
            }

            target.AppendText(message + Environment.NewLine);
        }

        private void StatusButton(System.Windows.Forms.Button btn, bool status)
        {
            if (btn == null) return;
            if (btn.InvokeRequired)
            {
                btn.BeginInvoke(new Action(() =>  StatusButton(btn, status)));
                return;
            }
            if (status)
            {
                btn.BackColor = Color.Green;
            }
            else
            {
                // Tony 20260202 Reset to default color when TCP/IP host is stopped.
                btn.BackColor = _tcpButtonDefaultColor;
            }
        }

        private void NotifyProtocolStatus(string message)
        {
            AppendProtocolMessage(_txtIspStatus, $"[{DateTime.Now:HH:mm:ss}] {message}");
        }

        private void StopStitching(string reason)
        {
            if (!_isStitching)
                return;

            Logger.Warning($"Stitching cancel requested: {reason}");
            NotifyProtocolStatus($"Stop stitching: {reason}");
            _stitchCts?.Cancel();
        }

        private void SaveModeChanged(object sender, EventArgs e)
        {
            var previewEnabled = CurrentSaveMode == SaveMode.Preview;
            _nudPreviewMp.Enabled = previewEnabled;
            _lblPreviewMp.Enabled = previewEnabled;
            UpdateSystemConfigFromUi();
        }

        private void SelectOutputFolder(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog
            {
                Description = "Select output folder for stitched images...",
                ShowNewFolderButton = true,
                SelectedPath = !string.IsNullOrWhiteSpace(_outputFolder) ? _outputFolder : _lastFolder
            })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                _outputFolder = dlg.SelectedPath;
                _txtOutput.Text = _outputFolder;
            }
        }

        private SaveMode CurrentSaveMode => _cmbSaveMode.SelectedIndex == 1 ? SaveMode.Full : SaveMode.Preview;
        private void ApplySystemConfigToUi()
        {
            _applyingSystemConfig = true;

            _cmbSaveMode.SelectedIndex = _systemConfig.SaveMode == SaveMode.Full ? 1 : 0;

            _chkInvertX.Checked = _systemConfig.InvertX;
            _cmbClusterOrder.SelectedIndex = _systemConfig.ClusterOrderMode == ClusterOrderMode.Position ? 1 : 0;

// [Antigravity] [Change time: 260318] [Merged to single combobox]
//            _cmbCorner.SelectedIndex = GetCornerIndex(_systemConfig.StartCorner);
//            _cmbRobotDir.SelectedIndex = GetRobotDirIndex(_systemConfig.RobotMovement);
            _cmbScanDirection.SelectedIndex = GetScanDirectionIndex(_systemConfig.StartCorner, _systemConfig.RobotMovement);

            var previewMp = (decimal)Math.Max((double)_nudPreviewMp.Minimum,
                Math.Min((double)_nudPreviewMp.Maximum, _systemConfig.ComposeMegapix));
            _nudPreviewMp.Value = previewMp;

            SaveModeChanged(this, EventArgs.Empty);
            _applyingSystemConfig = false;
            RecomputeCurrent();
        }

        private static int GetCornerIndex(StartCorner corner)
        {
            switch (corner)
            {
                case StartCorner.TopRight:
                    return 1;
                case StartCorner.BottomLeft:
                    return 2;
                case StartCorner.BottomRight:
                    return 3;
                default:
                    return 0;
            }
        }

        private static int GetRobotDirIndex(RobotMovement movement)
        {
            switch (movement)
            {
                case RobotMovement.Left:
                    return 0;
                case RobotMovement.Right:
                    return 1;
                case RobotMovement.Up:
                    return 2;
                case RobotMovement.Down:
                    return 3;
                default:
                    return 1;
            }
        }

        private void UpdateSystemConfigFromUi()
        {
            if (_applyingSystemConfig)
                return;

            _systemConfig.SaveMode = CurrentSaveMode;
            _systemConfig.ComposeMegapix = (double)_nudPreviewMp.Value;
            _systemConfig.GapFactor = (double)_nudGap.Value;
            _systemConfig.GapRow = (double)_nudRow.Value;
            _systemConfigGrid.RefreshValues();
            SaveSystemConfigChanges();
        }

        private void StartSystemConfigWatcher()
        {
            var configDir = AppSettings.SettingsDir;
            Directory.CreateDirectory(configDir);

            _systemConfigWatcher = new FileSystemWatcher(configDir)
            {
                Filter = Path.GetFileName(AppSettings.SystemConfigPath),
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.Size
            };

            _systemConfigWatcher.Changed += OnSystemConfigFileChanged;
            _systemConfigWatcher.Created += OnSystemConfigFileChanged;
            _systemConfigWatcher.Renamed += OnSystemConfigFileChanged;
            _systemConfigWatcher.EnableRaisingEvents = true;
        }

        private void OnSystemConfigFileChanged(object sender, FileSystemEventArgs e)
        {
            if (IsDisposed)
                return;

            var elapsed = DateTime.UtcNow - _lastSystemConfigWriteUtc;
            if (elapsed < TimeSpan.FromMilliseconds(300))
                return;

            ScheduleSystemConfigReload($"File {e.ChangeType}");
        }

        private void ScheduleSystemConfigReload(string reason)
        {
            if (_reloadScheduled)
                return;

            _reloadScheduled = true;
            Task.Run(async () =>
            {
                await Task.Delay(300);
                if (IsDisposed)
                    return;

                BeginInvoke(new Action(() =>
                {
                    _reloadScheduled = false;
                    if (_isStitching)
                    {
                        _pendingSystemConfigReload = true;
                        Logger.Info($"System config change detected ({reason}). Will reload after stitching completes.");
                        NotifyProtocolStatus("System config update queued (waiting for stitching to finish).");
                        return;
                    }

                    ReloadSystemConfig($"Detected change ({reason}).");
                }));
            });
        }

        private void ReloadSystemConfig(string reason)
        {
            if (_reloadInProgress)
                return;

            _reloadInProgress = true;
            try
            {
                Logger.Info($"Reloading system config: {reason}");
                NotifyProtocolStatus("System config updating...");

                var loaded = SystemConfig.LoadFromYaml(AppSettings.SystemConfigPath);
                ApplySystemConfigValues(loaded);

                Logger.Info("System config reloaded successfully.");
                NotifyProtocolStatus("System config update completed.");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to reload system config.", ex);
                NotifyProtocolStatus($"System config update failed: {ex.Message}");
            }
            finally
            {
                _reloadInProgress = false;
            }
        }

        private void ApplySystemConfigValues(SystemConfig source)
        {
            if (source == null)
                return;

            _systemConfig.RobotHost = source.RobotHost;
            _systemConfig.RobotPort = source.RobotPort;
            _systemConfig.ConnectAttempts = source.ConnectAttempts;
            _systemConfig.ConnectDelaySeconds = source.ConnectDelaySeconds;
            _systemConfig.AutoLoadLastFolder = source.AutoLoadLastFolder;
            _systemConfig.AutoLoadFolder = source.AutoLoadFolder;
            _systemConfig.ClusterOrderMode = source.ClusterOrderMode;
            _systemConfig.OrderMode = source.OrderMode;
            _systemConfig.InvertX = source.InvertX;
            _systemConfig.StartCorner = source.StartCorner;
            _systemConfig.RobotMovement = source.RobotMovement;
            _systemConfig.GapFactor = source.GapFactor;
            _systemConfig.GapRow = source.GapRow;
            _systemConfig.SaveMode = source.SaveMode;
            _systemConfig.ComposeMegapix = source.ComposeMegapix;

            _settings.SystemConfig = _systemConfig.Clone();
            _systemConfigGrid.RefreshValues();
            ApplySystemConfigToUi();
        }

        private OrderOptions BuildOrderOptions()
        {
            return new OrderOptions
            {
                GapFactor = (double)_nudGap.Value,
                RowFactor = (double)_nudRow.Value,
                InvertXOnParse = _chkInvertX.Checked,
                Mode = CurrentMode,
                StartCorner = CurrentCorner,
                RobotMovement = CurrentRobotDir,
                ClusterOrder = CurrentClusterOrder,
                FlyNodeInterval = (int)num_flynode.Value
            };
        }

        private StitchRunConfig BuildRunConfig()
        {
            var matchCfg = _matchConfig.Clone();
            matchCfg.WorkMegapix = 10;
            matchCfg.CoarseWorkMegapix = 2;
            matchCfg.FineWorkMegapix = 10;
            matchCfg.RansacThresh = 5;
            matchCfg.EnforceRobotDirection = true;
            matchCfg.MaxPerpOffsetPx = 10;
            matchCfg.PreferPerpOffsetConstraint = true;

            var cfg = new StitchRunConfig
            {
                MatchCfg = matchCfg,
                UseRigidForGlobal = true,
                MaxCanvasMegapix = 250,
                FallbackOffsetHorizontal = (-15, -339),
                FallbackOffsetVertical = (-311, -13)
            };

            return cfg;
        }

        private StitchingImageRunner BuildStitcher()
        {
            return new StitchingImageRunner
            {
                SaveMode = CurrentSaveMode,
                ComposeMegapix = _systemConfig.ComposeMegapix
            };
        }

        private bool TryEnsureOutputFolder(out string outputFolder, bool allowPrompt)
        {
            outputFolder = _txtOutput.Text.Trim();
            if (string.IsNullOrWhiteSpace(outputFolder) || !Directory.Exists(outputFolder))
            {
                if (!allowPrompt)
                {
                    outputFolder = Path.Combine(_lastFolder, "RESULT");
                    _outputFolder = outputFolder;
                    PrepareOutputFolder(outputFolder);
                    _txtOutput.Text = outputFolder;
                    return true;
                    //return false;
                }

                using (var dlg = new FolderBrowserDialog
                {
                    Description = "Select output folder for stitched images...",
                    ShowNewFolderButton = true,
                    SelectedPath = !string.IsNullOrWhiteSpace(outputFolder) ? outputFolder : ""
                })
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK)
                        return false;

                    outputFolder = dlg.SelectedPath;
                    _txtOutput.Text = outputFolder;
                }
            }

            Directory.CreateDirectory(outputFolder);
            _outputFolder = outputFolder;
            return true;
        }

        private static void PrepareOutputFolder(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder))
                return;

            if (Directory.Exists(folder))
            {
                foreach (var file in Directory.EnumerateFiles(folder))
                {
                    try { File.Delete(file); } catch { }
                }

                foreach (var dir in Directory.EnumerateDirectories(folder))
                {
                    try { Directory.Delete(dir, true); } catch { }
                }
            }

            Directory.CreateDirectory(folder);
        }

        private sealed class StitchJob
        {
            public int GroupId { get; set; }
            public OrderComponent Component { get; set; }
        }

        private List<StitchJob> BuildJobs(OrderOptions options, int? targetGroupId)
        {
            var jobs = new List<StitchJob>();
            var groupIds = _store.GroupIds;
            if (targetGroupId.HasValue && targetGroupId.Value >= 0 && groupIds.Contains(targetGroupId.Value))
            {
                groupIds = new List<int> { targetGroupId.Value };
            }

            foreach (var groupId in groupIds)
            {
                if (!_store.TryGetGroup(groupId, out var images)) continue;
                var result = RobotOrderer.BuildOrdersForGroup(groupId, images, options);
                foreach (var comp in result.Components)
                {
                    jobs.Add(new StitchJob
                    {
                        GroupId = groupId,
                        Component = comp
                    });
                }
            }

            return jobs;
        }

        private async void run_btn_Click(object sender, EventArgs e)
        {
            _requestedGroupId = null;
            await ExecuteStitchingAsync(true, true);
        }

        private async void OnStitchRequested(StitchRequest request)
        {
            if (request?.Data == null)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => OnStitchRequested(request)));
                return;
            }

            // Tony 20260202 Apply stitch request data from AH01 and run stitching.
            if (!TryApplyStitchRequest(request.Data, out var errorCode, out var errorMessage))
            {
                Logger.Error($"Stitch request rejected: {errorMessage}");
                StopStitching($"Stitch request rejected: {errorMessage}");
                await _connectionManager.SendStitchResultsAsync(request.MessageId, false, errorCode);
                return;
            }
#if DEBUG
            Logger.Info("DEBUG: Stitch request received; skipping real run and waiting.");
            //_isStitching = true;
            //await Task.Delay(TimeSpan.FromSeconds(300));
            //_isStitching = false;
            var result = await ExecuteStitchingAsync(false, false);
            await _connectionManager.SendStitchResultsAsync(request.MessageId, true, string.Empty);
            return;
#else
            var result = await ExecuteStitchingAsync(false, false);
            await _connectionManager.SendStitchResultsAsync(request.MessageId, result.Success, result.ErrorCode);
#endif
        }

        private async Task<StitchExecutionResult> ExecuteStitchingAsync(bool allowPrompt, bool showErrors)
        {
            if (_store.GroupIds.Count == 0)
            {
                if (showErrors)
                    MessageBox.Show(this, "No groups loaded yet.", "Stitching", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return new StitchExecutionResult(false, ErrorCodePLP.DataSharedFolderEmpty);
            }

            if (!TryEnsureOutputFolder(out var outputFolder, allowPrompt))
            {
                return new StitchExecutionResult(false, ErrorCodePLP.DataImageSaveFailed);
            }

            var orderOptions = BuildOrderOptions();
            var targetGroupId = _requestedGroupId;
            var jobs = BuildJobs(orderOptions, targetGroupId);
            if (jobs.Count == 0)
            {
                if (showErrors)
                    MessageBox.Show(this, "No orders found to stitch.", "Stitching", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return new StitchExecutionResult(false, ErrorCodePLP.DataSharedFolderEmpty);
            }

            var runCfg = BuildRunConfig();
            var stitcher = BuildStitcher();
            run_btn.Enabled = false;
            _isStitching = true;
            Logger.Info($"Run stitching: method={runCfg.MatchCfg.Method} alpha={runCfg.MatchCfg.ConvertAlpha:0.###} beta={runCfg.MatchCfg.ConvertBeta:0.###} h(tx,ty)=({runCfg.MatchCfg.ManualOffsetHorizontalTx:0.###},{runCfg.MatchCfg.ManualOffsetHorizontalTy:0.###}) v(tx,ty)=({runCfg.MatchCfg.ManualOffsetVerticalTx:0.###},{runCfg.MatchCfg.ManualOffsetVerticalTy:0.###})");

            try
            {
                using (var dialog = new ProcessDialog())
                {
                    dialog.SetTotalOrders(jobs.Count);
                    dialog.Show(this);
                    _stitchCts = new CancellationTokenSource();
                    var token = _stitchCts.Token;
                    dialog.CancelRequested += () => StopStitching("Processing dialog closed.");

                    await Task.Run(() =>
                    {
                        var orderIndex = 0;
                        foreach (var job in jobs)
                        {
                            token.ThrowIfCancellationRequested();
                            var outputPath = Path.Combine(outputFolder, $"group{job.GroupId}_order{job.Component.ComponentIndex}.tiff");
                            dialog.UpdateStatus(orderIndex, job.GroupId, job.Component.ComponentIndex, job.Component.Points?.Length ?? 0);

                            using (var res = OrderStitchRunner.TestOneComponentAndStitch(job.Component, runCfg, stitcher, outputPath))
                            {
                                Debug.WriteLine($"Matching(ms)={res.MatchingMs:0.##}, Stitching(ms)={res.StitchingMs:0.##}, Save(ms)={res.SaveMs:0.##}, out={res.OutputPath}");
                                var bad = res.EdgeTransforms.Count(er => !er.Ok);
                                Debug.WriteLine($"Edges total={res.EdgeTransforms.Count}, bad={bad}, fallback={res.EdgeTransforms.Count(er => er.UsedFallback)}");
                                Logger.Info($"Component {job.Component.ComponentIndex}: edges={res.EdgeTransforms.Count} bad={bad} fallback={res.EdgeTransforms.Count(er => er.UsedFallback)}");
                            }
                            orderIndex++;
                        }
                    }, token);

                    dialog.MarkCompleted();
                    dialog.Close();
                }

                return new StitchExecutionResult(true, string.Empty);
            }
            catch (OperationCanceledException)
            {
                Logger.Warning("Stitching cancelled by user.");
                return new StitchExecutionResult(false, ErrorCodePLP.DataStitchCancelled);
            }
            catch (Exception ex)
            {
                Logger.Error("Stitching failed.", ex);
                if (showErrors)
                    MessageBox.Show(this, $"Stitching failed: {ex.Message}", "Stitching", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new StitchExecutionResult(false, ErrorCodePLP.DataStitchFailed);
            }
            finally
            {
                run_btn.Enabled = true;
                _isStitching = false;
                _requestedGroupId = null;
                _stitchCts?.Dispose();
                _stitchCts = null;
                if (_pendingSystemConfigReload)
                {
                    _pendingSystemConfigReload = false;
                    ReloadSystemConfig("Pending update after stitching.");
                }
            }
        }

        private bool TryApplyStitchRequest(StitchPayload data, out string errorCode, out string errorMessage)
        {
            errorCode = string.Empty;
            errorMessage = string.Empty;
            if (data == null)
            {
                errorCode = ErrorCodePLP.DataStitchFailed;
                errorMessage = "Request payload missing.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(data.SharedFolder))
            {
                _systemConfig.SaveMode = SaveMode.Full;
                var timeout = TimeSpan.FromSeconds(3);
                if (!TryValidateSharedFolder(data.SharedFolder, timeout, out errorCode, out errorMessage))
                {
                    return false;
                }

                try
                {
                    lbl_dir.Text = data.SharedFolder;
                    LoadFolder(data.SharedFolder);
                }
                catch (Exception ex)
                {
                    errorCode = ErrorCodeConnection.SharedFolderUnavailable;
                    errorMessage = $"Failed to load shared folder: {ex.Message}";
                    Logger.Error(errorMessage, ex);
                    return false;
                }
                if (_lastLoadFileCount <= 0)
                {
                    errorCode = ErrorCodePLP.DataSharedFolderEmpty;
                    errorMessage = "Shared folder has no images.";
                    return false;
                }

                if (_lastLoadParsedCount <= 0)
                {
                    errorCode = ErrorCodePLP.DataImageFormatInvalid;
                    errorMessage = "No valid images parsed from shared folder.";
                    return false;
                }

                if (!TryValidateSampleImage(out errorCode, out errorMessage))
                {
                    return false;
                }

                var expectedCount = Math.Max(0, data.Rows * data.Columns);
                if (expectedCount > 0 && _lastLoadParsedCount < expectedCount)
                {
                    errorCode = _lastLoadParsedCount < expectedCount
                        ? ErrorCodePLP.DataSharedFolderInsufficient
                        : ErrorCodePLP.DataImageCountMismatch;
                    errorMessage = $"Image count mismatch. Expected={expectedCount}, Parsed={_lastLoadParsedCount}.";
                    return false;
                }

                _systemConfig.StartCorner = (StartCorner)Math.Max(0, Math.Min(3, data.StartPoint));
                _systemConfig.RobotMovement = (RobotMovement)Math.Max(0, Math.Min(3, data.Direction));

                var overlapRaw = data.Overlap;
                var overlapFraction = overlapRaw > 1.0 ? overlapRaw / 100d : overlapRaw;
                if (overlapRaw > 0)
                {
                    _matchConfig.PhaseCorrFractionW = overlapRaw;
                    _matchConfig.PhaseCorrFractionH = overlapRaw;
                    _matchConfig.RoiMatchFraction = overlapFraction;
                    _configGrid.RefreshValues();
                    _configGrid.HighlightKeys(new[]
                    {
                        nameof(StitchingConfig.PhaseCorrFractionW),
                        nameof(StitchingConfig.PhaseCorrFractionH),
                        nameof(StitchingConfig.RoiMatchFraction)
                    });
                }

                _requestedGroupId = data.GroupId;
                if (_requestedGroupId == -1 || !_store.GroupIds.Contains(_requestedGroupId.Value))
                {
                    _requestedGroupId = null;
                }
                else if (_lstGroups.Items.Contains(_requestedGroupId.Value))
                {
                    _lstGroups.SelectedItem = _requestedGroupId.Value;
                }

                ApplySystemConfigToUi();
                return true;
            }

            // If SharedFolder is null or whitespace, treat as error
            errorCode = ErrorCodeConnection.SharedFolderNotFound;
            errorMessage = "Shared folder path is empty.";
            return false;
        }

        private void ApplyStitchRequest(StitchPayload data)
        {
            if (data == null)
                return;

            if (!string.IsNullOrWhiteSpace(data.SharedFolder))
            {
                _systemConfig.SaveMode = SaveMode.Full;
                lbl_dir.Text = data.SharedFolder;
                LoadFolder(data.SharedFolder);
            }

            _systemConfig.StartCorner = (StartCorner)Math.Max(0, Math.Min(3, data.StartPoint));
            _systemConfig.RobotMovement = (RobotMovement)Math.Max(0, Math.Min(3, data.Direction));
            ApplySystemConfigToUi();
        }

        private sealed class StitchExecutionResult
        {
            public StitchExecutionResult(bool success, string errorCode)
            {
                Success = success;
                ErrorCode = errorCode;
            }

            public bool Success { get; }
            public string ErrorCode { get; }
        }

        private bool TryValidateSharedFolder(string folder, TimeSpan timeout, out string errorCode, out string errorMessage)
        {
            errorCode = string.Empty;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(folder))
            {
                errorCode = ErrorCodeConnection.SharedFolderNotFound;
                errorMessage = "Shared folder path is empty.";
                return false;
            }

            try
            {
                var existsTask = Task.Run(() => Directory.Exists(folder));
                if (!existsTask.Wait(timeout))
                {
                    errorCode = ErrorCodeConnection.SharedFolderTimeout;
                    errorMessage = "Shared folder access timed out.";
                    return false;
                }

                if (!existsTask.Result)
                {
                    errorCode = ErrorCodeConnection.SharedFolderNotFound;
                    errorMessage = "Shared folder not found.";
                    return false;
                }

                var probeTask = Task.Run(() => Directory.EnumerateFiles(folder).Take(1).Any());
                if (!probeTask.Wait(timeout))
                {
                    errorCode = ErrorCodeConnection.SharedFolderTimeout;
                    errorMessage = "Shared folder probe timed out.";
                    return false;
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                errorCode = ErrorCodeConnection.SharedFolderUnauthorized;
                errorMessage = $"Shared folder access denied: {ex.Message}";
                return false;
            }
            catch (Exception ex)
            {
                errorCode = ErrorCodeConnection.SharedFolderUnavailable;
                errorMessage = $"Shared folder unavailable: {ex.Message}";
                return false;
            }

            return true;
        }

        private bool TryValidateSampleImage(out string errorCode, out string errorMessage)
        {
            errorCode = string.Empty;
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(_lastLoadSampleImagePath))
                return true;

            try
            {
                using (var img = ImageRead.ReadImage(_lastLoadSampleImagePath, OpenCvSharp.ImreadModes.ReducedColor2))
                {
                    if (img == null || img.Empty())
                    {
                        errorCode = ErrorCodePLP.DataImageReadFailed;
                        errorMessage = "Sample image read returned empty data.";
                        return false;
                    }
                }
            }
            catch (ImageRead.ImageReadException ex)
            {
                errorCode = ErrorCodePLP.DataImageReadFailed;
                errorMessage = $"Sample image read failed: {ex.Message}";
                return false;
            }
            catch (Exception ex)
            {
                errorCode = ErrorCodePLP.DataImageReadFailed;
                errorMessage = $"Sample image read error: {ex.Message}";
                return false;
            }

            return true;
        }
        private sealed class ProtocolSample
        {
            public string LabelProtocol { get; set; }
            public Func<string> Builder { get; set; }

            public override string ToString() => LabelProtocol;
        }

        private void InitializeProtocolSamples()
        {
            var samples = new[]
            {
                new ProtocolSample
                {
                    LabelProtocol = "ISP.LINK.ACK",
                    Builder = () => BuildAckSample("LINK", "OK", string.Empty)
                },
                new ProtocolSample
                {
                    LabelProtocol = "ISP.STITCH.ACK",
                    Builder = () => BuildAckSample("STITCH", "OK", string.Empty)
                },
                new ProtocolSample
                {
                    LabelProtocol = "ISP.STITCH.RESULTS (Success)",
                    Builder = () => BuildResultsSample(true, string.Empty)
                },
                new ProtocolSample
                {
                    LabelProtocol = "ISP.STITCH.RESULTS (Fail)",
                    Builder = () => BuildResultsSample(false, "E1001")
                }
            };

            _cmbProtocolSamples.Items.Clear();
            _cmbProtocolSamples.Items.AddRange(samples);
            if (_cmbProtocolSamples.Items.Count > 0)
                _cmbProtocolSamples.SelectedIndex = 0;
        }

        private async Task SendProtocolSampleAsync()
        {
            if (!(_cmbProtocolSamples.SelectedItem is ProtocolSample sample))
                return;

            var payload = sample.Builder?.Invoke();
            if (string.IsNullOrWhiteSpace(payload))
                return;

            await _connectionManager.SendRawAsync(payload, CancellationToken.None);
        }

        private static string BuildAckSample(string task, string ack, string error)
        {
            return $"{{\"respond\":\"ISP.{task}.ACK\",\"message_id\":1001,\"source\":\"ISP\",\"destination\":\"AH01\",\"task\":\"{task}\",\"action\":\"ACK\",\"timestamp\":\"{DateTime.Now:yyyy-MM-ddTHH:mm:ss}\",\"data\":{{\"ACK\":\"{ack}\",\"errors\":\"{error}\"}}}}";
        }

        private static string BuildResultsSample(bool success, string error)
        {
            var status = success ? 0 : 1;
            var errors = success ? string.Empty : error;
            return $"{{\"respond\":\"ISP.STITCH.RESULTS\",\"message_id\":1001,\"source\":\"ISP\",\"destination\":\"AH01\",\"task\":\"STITCH\",\"action\":\"RESULTS\",\"timestamp\":\"{DateTime.Now:yyyy-MM-ddTHH:mm:ss}\",\"data\":{{\"status\":{status},\"errors\":\"{errors}\"}}}}";
        }


        private void OpenConfigLocation(object sender, EventArgs e)
        {
            try
            {
                var configDir = AppSettings.SettingsDir;
                Directory.CreateDirectory(configDir);

                Process.Start(new ProcessStartInfo
                {
                    FileName = configDir,
                    UseShellExecute = true
                });

                Logger.Info($"Opened config folder: {configDir}");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to open config folder.", ex);
                MessageBox.Show(this, $"Failed to open config folder: {ex.Message}", "Config", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
