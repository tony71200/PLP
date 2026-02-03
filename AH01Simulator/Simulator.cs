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
        private bool _clientEndpointLocked;
        private string _clientEndpointHost = string.Empty;
        private int _clientEndpointPort;
        public Simulator()
        {
            InitializeComponent();
            // Client endpoint selector (Auto/Manual) for binding local IP/port.
            _cbIpMode.Items.AddRange(new object[] { "Auto", "Manual" });
            _cbIpMode.SelectedIndex = 0;
            _cbIpMode.SelectedIndexChanged += (s, e) => UpdateClientEndpointMode();
            _txtClientHost.TextChanged += (s, e) => ResetClientEndpoint();
            _txtClientPort.TextChanged += (s, e) => ResetClientEndpoint();
            _btnCheckClient.Click += (s, e) => CheckClientEndpoint();

            // Wire client events to UI loggers and connection indicators.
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
            // Prepare default payload rows and cases.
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
            // Populate the available simulator actions for the combo box.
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
            // Initialize the STITCH.START payload grid with default values.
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
            // Connect to the host using the selected local endpoint (if any).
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
                ApplyClientEndpoint();
                await _client.ConnectAsync(host, port);
            }
            catch (Exception ex)
            {
                UiAppendReceived($"[ERR] {ex.GetType().Name}: {ex.Message}");
            }
        }

        private async Task DisconnectUiAsync()
        {
            // Disconnect with a best-effort LINK.END notification.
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
            // Execute the selected simulated command.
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
            // Toggle UI elements based on connection state.
            _btnConnect.Text = connected ? "Disconnect" : "Connect";
            _txtHost.Enabled = !connected;
            _txtPort.Enabled = !connected;
            _cbIpMode.Enabled = !connected;
            _txtClientHost.Enabled = !connected;
            _txtClientPort.Enabled = !connected;
            _btnCheckClient.Enabled = !connected;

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
            // Blink the status dot while connected.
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
            // Append outgoing payload summaries to the TX log.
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
            // Append incoming payload summaries to the RX log.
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

        private void UpdateClientEndpointMode()
        {
            // Reset any locked endpoint when switching Auto/Manual.
            ResetClientEndpoint();
        }

        private void ResetClientEndpoint()
        {
            // Clear manual bind state and revert to OS-assigned local endpoint.
            _clientEndpointLocked = false;
            _clientEndpointHost = string.Empty;
            _clientEndpointPort = 0;
            _client.SetLocalEndpoint(string.Empty, 0);
        }

        private void CheckClientEndpoint()
        {
            // Validate or auto-pick a local endpoint before connecting.
            if (_client.IsConnected)
                return;

            var isAuto = _cbIpMode.SelectedIndex == 0;
            if (isAuto)
            {
                var ip = GetPreferredLocalIp();
                if (!TryFindAvailablePort(ip, out var port))
                {
                    MessageBox.Show(this, "Cannot find an available local port.", "Client Endpoint", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _txtClientHost.Text = ip.ToString();
                _txtClientPort.Text = port.ToString(CultureInfo.InvariantCulture);
                SetClientEndpoint(ip.ToString(), port, "Auto");
                return;
            }

            var host = (_txtClientHost.Text ?? string.Empty).Trim();
            if (!int.TryParse(_txtClientPort.Text, out var portValue))
            {
                MessageBox.Show(this, "Client port is invalid.", "Client Endpoint", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryCheckLocalPortAvailable(host, portValue, out var error))
            {
                MessageBox.Show(this, error, "Client Endpoint", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetClientEndpoint(host, portValue, "Manual");
        }

        private void SetClientEndpoint(string host, int port, string modeLabel)
        {
            _clientEndpointLocked = true;
            _clientEndpointHost = host;
            _clientEndpointPort = port;
            _client.SetLocalEndpoint(host, port);
            MessageBox.Show(this, $"Client endpoint is available ({modeLabel}): {host}:{port}", "Client Endpoint", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ApplyClientEndpoint()
        {
            if (_clientEndpointLocked)
            {
                _client.SetLocalEndpoint(_clientEndpointHost, _clientEndpointPort);
                return;
            }

            _client.SetLocalEndpoint(string.Empty, 0);
        }

        private static System.Net.IPAddress GetPreferredLocalIp()
        {
            var hostName = System.Net.Dns.GetHostName();
            var addresses = System.Net.Dns.GetHostAddresses(hostName);
            foreach (var ip in addresses)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork && !System.Net.IPAddress.IsLoopback(ip))
                    return ip;
            }

            return System.Net.IPAddress.Loopback;
        }

        private static bool TryFindAvailablePort(System.Net.IPAddress ip, out int port)
        {
            port = 0;
            try
            {
                var listener = new System.Net.Sockets.TcpListener(ip, 0);
                listener.Start();
                port = ((System.Net.IPEndPoint)listener.LocalEndpoint).Port;
                listener.Stop();
                return port > 0;
            }
            catch
            {
                return false;
            }
        }

        private static bool TryCheckLocalPortAvailable(string host, int port, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(host))
            {
                error = "Client IP is empty.";
                return false;
            }

            if (!System.Net.IPAddress.TryParse(host, out var ip))
            {
                error = "Client IP is invalid.";
                return false;
            }

            if (port <= 0 || port > 65535)
            {
                error = "Client port is out of range.";
                return false;
            }

            try
            {
                var listener = new System.Net.Sockets.TcpListener(ip, port);
                listener.Start();
                listener.Stop();
                return true;
            }
            catch (Exception ex)
            {
                error = $"Client endpoint is in use: {ex.Message}";
                return false;
            }
        }
    }
}
