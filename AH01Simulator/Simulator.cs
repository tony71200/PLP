using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AH01Simulator
{
    public partial class Simulator : Form
    {
        private readonly AH01Client _client = new AH01Client();
        private readonly List<SimulateCase> _simulateCases = new List<SimulateCase>();
        private readonly System.Windows.Forms.Timer _blinkTimer = new System.Windows.Forms.Timer();
        private bool _blinkOn = true;
        public Simulator()
        {
            InitializeComponent();
            _client.ConnectionChanged += (s, connected) =>
            {
                if (IsDisposed) return;
                BeginInvoke(new Action(() => UpdateUiConnected(connected)));
            };
            _client.Tx += (s, line) => UiAppendSent(line);
            _client.Rx += (s, line) => UiAppendReceived(line);
            _client.Log += (s, line) => UiAppendReceived(line);

            _blinkTimer.Interval = 500;
            _blinkTimer.Tick += (s, e) => OnBlinkTick();
            BuildSimulateCases();
            InitParamsGrid();
            UpdateUiConnected(false);
        }

        protected override async void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                await _client.DisconnectAsync().ConfigureAwait(false);
            }
            catch { }
            base.OnFormClosing(e);
        }

        private void BuildSimulateCases()
        {
            _simulateCases.Clear();
            _simulateCases.Add(new SimulateCase{
                Name = "LINK.START (Heartbeat)",
                Code = "AH01.LINK.START",
                Func = async () => await _client.SendHeartbeatAsync(useDuplicateMessageId: false)
            });
            _simulateCases.Add(new SimulateCase
            {
                Name = "STITCH.START",
                Code = "AH01.STITCH.START",
                Func = async () =>
                {
                    var opts = ReadStitchOptionsFromGrid();
                    await _client.SendStitchStartAsync(opts);
                }
            });
            _simulateCases.Add(new SimulateCase
            {
                Name = "STITCH.END",
                Code = "AH01.STITCH.END",
                Func = async () => await _client.SendStitchEndAsync()
            });

            _cbCases.DataSource = null;
            _cbCases.DataSource = _simulateCases;
            _cbCases.DisplayMember = nameof(SimulateCase.Name);
            _cbCases.ValueMember = nameof(SimulateCase.Code);

            if (_cbCases.Items.Count > 0)
            {
                _cbCases.SelectedIndex = 0;
            }
        }

        private void InitParamsGrid()
        {
            _dgvParams.Columns.Clear();
            _dgvParams.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Key",
                HeaderText = "Key",
                ReadOnly = true,
            });
            _dgvParams.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Value",
                HeaderText = "Value",
                ReadOnly = false,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            });
            _dgvParams.Rows.Clear();

            // Default keys for STITCH.START payload (user can edit values)
            AddParamRow("shared_folder", @"D:\IMAGE");
            AddParamRow("rows", "3");
            AddParamRow("columns", "10");
            AddParamRow("group_id", "1");
            AddParamRow("start_point", "1");  // 0 TL,1 TR,2 BL,3 BR
            AddParamRow("direction", "1");    // 0 Left,1 Right,2 Down,3 Up
            AddParamRow("overlap", "0.03");
            AddParamRow("resolution", "0.005");

            SetParamsGridEnabled(false);
        }

        private void AddParamRow(string key, string value)
        {
            _dgvParams.Rows.Add(key, value);
        }

        private async Task ConnectUiAsync()
        {
            var host = (_txtHost.Text ?? string.Empty).Trim();
            if (!int.TryParse(_txtPort.Text, out var port))
            {
                MessageBox.Show(this, "Port is invalid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(host))
            {
                UiAppendReceived("[UI] Host is empty.");
                return;
            }
            try
            {
                await _client.ConnectAsync(host, port);
            }
            catch (Exception ex)
            {
                UiAppendReceived($"[ERR] {ex.GetType().Name}: {ex.Message}");
            }
        }

        private async Task DisconnectUiAsync()
        {
            try
            {
                await _client.DisconnectAsync();
            }
            catch (Exception ex)
            {
                UiAppendReceived($"[ERR] {ex.GetType().Name}: {ex.Message}");
            }
        }

        private async Task SendSelectedCaseAsync()
        {
            var sc = _cbCases.SelectedItem as SimulateCase;
            if (sc == null)
            {
                UiAppendReceived("[UI] No case selected.");
                return;
            }

            try
            {
                await sc.Func();
            }
            catch (Exception ex)
            {
                UiAppendReceived($"[ERR] {ex.GetType().Name}: {ex.Message}");
            }
        }

        private static bool IsStitchCase(SimulateCase sc)
        {
            if (sc == null) return false;
            return sc.Code != null && sc.Code.StartsWith("AH01.STITCH", StringComparison.OrdinalIgnoreCase);
        }

        private void SetParamsGridEnabled(bool enabled)
        {
            _dgvParams.Enabled = enabled;
            _dgvParams.DefaultCellStyle.BackColor = enabled ? SystemColors.Window : SystemColors.Control;
        }

        private StitchStartOptions ReadStitchOptionsFromGrid()
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (DataGridViewRow row in _dgvParams.Rows)
            {
                var k = Convert.ToString(row.Cells[0].Value)?.Trim();
                var v = Convert.ToString(row.Cells[1].Value)?.Trim();
                if (!string.IsNullOrWhiteSpace(k))
                {
                    dict[k] = v ?? string.Empty;
                }
            }
            string shared = Get(dict, "shared_folder", @"D:\Images");
            int rows = ParseInt(Get(dict, "rows", "3"), 3);
            int cols = ParseInt(Get(dict, "columns", "10"), 10);
            int groupId = ParseInt(Get(dict, "group_id", "1"), 1);
            int startPoint = ParseInt(Get(dict, "start_point", "1"), 1);
            int direction = ParseInt(Get(dict, "direction", "1"), 1);
            double overlap = ParseDouble(Get(dict, "overlap", "0.2"), 0.2);
            double resolution = ParseDouble(Get(dict, "resolution", "0.005"), 0.005);
            return new StitchStartOptions
            {
                SharedFolder = shared,
                Rows = rows,
                Columns = cols,
                GroupId = groupId,
                StartPoint = startPoint,
                Direction = direction,
                Overlap = overlap,
                Resolution = resolution
            };
        }

        private static string Get(Dictionary<string, string> dict, string key, string def)
        {
            if (dict.TryGetValue(key, out var v) && !string.IsNullOrWhiteSpace(v)) return v;
            return def;
        }

        private static int ParseInt(string s, int def)
        {
            if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var x)) return x;
            if (int.TryParse(s, out x)) return x;
            return def;
        }

        private static double ParseDouble(string s, double def)
        {
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var x)) return x;
            if (double.TryParse(s, out x)) return x;
            return def;
        }

        private void UpdateUiConnected(bool connected)
        {
            _btnConnect.Text = connected ? "Disconnect" : "Connect";
            _txtHost.Enabled = !connected;
            _txtPort.Enabled = !connected;

            _btnSendCase.Enabled = connected;
            _cbCases.Enabled = connected;

            var sc = _cbCases.SelectedItem as SimulateCase;
            SetParamsGridEnabled(connected && IsStitchCase(sc));

            _lblStatus.Text = connected ? "Connected" : "Disconnected";
            _lblDot.ForeColor = connected ? Color.Green : Color.DarkRed;

            if (connected)
            {
                _blinkOn = true;
                _lblDot.Visible = true;
                _blinkTimer.Start();
            }
            else
            {
                _blinkTimer.Stop();
                _lblDot.Visible = true;
            }
        }

        private void OnBlinkTick()
        {
            if (!_client.IsConnected)
            {
                _blinkTimer.Stop();
                _lblDot.Visible = true;
                _lblDot.ForeColor = Color.DarkRed;
                return;
            }

            _blinkOn = !_blinkOn;
            //_lblDot.Visible = _blinkOn;
            _lblDot.ForeColor = _blinkOn ? Color.Green : Color.White ;
        }

        private void UiAppendSent(string line)
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => UiAppendSent(line)));
                return;
            }
            _rtbSent.AppendText($"{DateTime.Now:HH:mm:ss.fff} {line}{Environment.NewLine}");
            _rtbSent.SelectionStart = _rtbSent.TextLength;
            _rtbSent.ScrollToCaret();
        }

        private void UiAppendReceived(string line)
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => UiAppendReceived(line)));
                return;
            }
            _rtbReceived.AppendText($"{DateTime.Now:HH:mm:ss.fff} {line}{Environment.NewLine}");
            _rtbReceived.SelectionStart = _rtbReceived.TextLength;
            _rtbReceived.ScrollToCaret();
        }

        private async void _btnConnect_Click(object sender, EventArgs e)
        {
            if (_client.IsConnected)
                await DisconnectUiAsync();
            else
                await ConnectUiAsync();
        }

        private async void _btnSendCase_Click(object sender, EventArgs e)
        {
            await SendSelectedCaseAsync();
        }

        private void _cbCases_SelectedIndexChanged(object sender, EventArgs e)
        {
            var sc = _cbCases.SelectedItem as SimulateCase;
            SetParamsGridEnabled(IsStitchCase(sc));
        }
    }
}
