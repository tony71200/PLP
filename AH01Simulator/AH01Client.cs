using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace AH01Simulator
{
    /// <summary>
    /// UI-friendly container for a simulator action.
    /// </summary>
    public sealed class SimulateCase
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; }
        public Func<Task> Func { get; set; }

        public override string ToString() => $"{Name}: {Code}" ?? base.ToString();
    }

    /// <summary>
    /// Stitching payload values that map to the AH01.STITCH.START command.
    /// </summary>
    public sealed class StitchStartOptions 
    {
        public string SharedFolder { get; set; } = string.Empty;
        public int Rows { get; set; }
        public int Columns { get; set; }
        public int GroupId { get; set; }
        public int StartPoint { get; set; }
        public int Direction { get; set; }
        public double Overlap { get; set; } = 0.03;
        public double Resolution { get; set; } = 0.0065;
    }
    /// <summary>
    /// TCP client wrapper that sends AH01 protocol commands and exposes Rx/Tx events.
    /// </summary>
    public sealed class AH01Client : IDisposable
    {
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer();

        private TcpClient _client;
        private StreamReader _reader;
        private StreamWriter _writer;
        private IPEndPoint _localEndpoint;

        private CancellationTokenSource _cts;
        private Task _readLoop;

        private int _messageId = 1000;
        private readonly object _sendLock = new object();

        public event EventHandler<bool> ConnectionChanged;
        public event EventHandler<string> Tx;
        public event EventHandler<string> Rx;
        public event EventHandler<string> Log;

        public bool IsConnected => _client != null && _client.Connected && _reader != null && _writer != null;

        public void Dispose() => DisconnectAsync().GetAwaiter().GetResult();

        /// <summary>
        /// Connect to the ISP host using an optional local bind endpoint.
        /// </summary>
        public async Task ConnectAsync(string host, int port)
        {
            await DisconnectAsync().ConfigureAwait(false);

            _client = _localEndpoint != null ? new TcpClient(_localEndpoint) : new TcpClient();
            _client.NoDelay = true;
            EmitLog($"Connecting to {host}:{port}...");
            await _client.ConnectAsync(host, port).ConfigureAwait(false);

            var ns = _client.GetStream();
            _reader = new StreamReader(ns, Encoding.UTF8, false, 8192, true);
            _writer = new StreamWriter(ns, new UTF8Encoding(false), 8192, true)
            {
                AutoFlush = true,
                NewLine = "\n"
            };

            _cts = new CancellationTokenSource();
            _readLoop = Task.Run(() => ReadLoopAsync(_cts.Token));
            EmitLog("[OK]Connected.");
            ConnectionChanged?.Invoke(this, true);
        }

        /// <summary>
        /// Gracefully disconnect and notify the host when possible.
        /// </summary>
        public async Task DisconnectAsync()
        {
            if (IsConnected)
            {
                try { await SendLinkEndAsync().ConfigureAwait(false); } catch { }
            }

            if (_cts != null)
            {
                try { _cts.Cancel(); } catch { }
            }

            if (_writer != null)
            {
                try { _writer.Dispose(); } catch { }
                _writer = null;
            }
            if (_reader != null)
            {
                try { _reader.Dispose(); } catch { }
                _reader = null;
            }

            if (_client != null)
            {
                try { _client.Client?.Shutdown(SocketShutdown.Both); } catch { }
                try { _client.Close(); } catch { }
                _client = null;
            }
            if (_readLoop != null)
            {
                try { await _readLoop.ConfigureAwait(false); } catch { }
            }
            _readLoop = null;
            if (_cts != null)
            {
                try { _cts.Dispose(); } catch { }
                _cts = null;
            }
            ConnectionChanged?.Invoke(this, false);
            EmitLog("[OK]Disconnected.");
        }
        #region call func
        /// <summary>
        /// Send AH01.LINK.START (heartbeat) command.
        /// </summary>
        public async Task SendHeartbeatAsync(bool useDuplicateMessageId)
        {
            EnsureConnected();

            int msgId = useDuplicateMessageId ? _messageId : NextMessageId();

            var payload = BuildCommand(
                cmd: "AH01.LINK.START",
                task: "LINK",
                action: "START",
                messageId: msgId,
                data: new Dictionary<string, object>()
            );
            await SendJsonAsync(payload).ConfigureAwait(false);
        }

        /// <summary>
        /// Send AH01.STITCH.START with user payload.
        /// </summary>
        public async Task SendStitchStartAsync(StitchStartOptions opts)
        {
            EnsureConnected();
            if (opts == null) throw new ArgumentNullException(nameof(opts));
            var data = new Dictionary<string, object>
            {
                ["shared_folder"] = opts.SharedFolder,
                ["rows"] = opts.Rows,
                ["columns"] = opts.Columns,
                ["group_id"] = opts.GroupId,
                ["start_point"] = opts.StartPoint,
                ["direction"] = opts.Direction,
                ["overlap"] = opts.Overlap,
                ["resolution"] = opts.Resolution
            };

            var payload = BuildCommand(
                cmd: "AH01.STITCH.START",
                task: "STITCH",
                action: "START",
                messageId: NextMessageId(),
                data: data
            );
            await SendJsonAsync(payload).ConfigureAwait(false);
        }

        /// <summary>
        /// Send AH01.STITCH.END to mark the task completion.
        /// </summary>
        public async Task SendStitchEndAsync()
        {
            EnsureConnected();
            var payload = BuildCommand(
                cmd: "AH01.STITCH.END",
                task: "STITCH",
                action: "END",
                messageId: NextMessageId(),
                data: new Dictionary<string, object>()
            );
            await SendJsonAsync(payload).ConfigureAwait(false);
        }

        /// <summary>
        /// Send AH01.LINK.END to notify the host before disconnecting.
        /// </summary>
        public async Task SendLinkEndAsync()
        {
            if (!IsConnected)
                return;

            var payload = BuildCommand(
                cmd: "AH01.LINK.END",
                task: "LINK",
                action: "END",
                messageId: NextMessageId(),
                data: new Dictionary<string, object>()
            );
            await SendJsonAsync(payload).ConfigureAwait(false);
        }

        #endregion

        #region Helpers
        private async Task SendJsonAsync(Dictionary<string, object> payload)
        {
            var line = Json.Serialize(payload);
            await SendRawLineAsync(line).ConfigureAwait(false);
        }

        public Task SendRawLineAsync(string line)
        {
            EnsureConnected();
            if (line == null) line = "";

            lock (_sendLock)
            {
                _writer.WriteLine(line);
            }

            var summary = ExtractCmdSummary(line);
            Tx?.Invoke(this, $"[TX] {summary}");
            return Task.CompletedTask;
        }

        private Dictionary<string, object> BuildCommand(
            string cmd,
            string task,
            string action,
            int messageId,
            Dictionary<string, object> data)
        {
            return new Dictionary<string, object>
            {
                ["cmd"] = cmd,
                ["message_id"] = messageId,
                ["source"] = "AH01",
                ["destination"] = "ISP",
                ["task"] = task,
                ["action"] = action,
                ["timestamp"] = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture),
                ["data"] = data ?? new Dictionary<string, object>()
            };
        }

        private int NextMessageId() => Interlocked.Increment(ref _messageId);

        private static string ExtractCmdSummary(string jsonOrRaw)
        {
            try
            {
                var obj = Json.DeserializeObject(jsonOrRaw) as Dictionary<string, object>;
                if (obj == null) return jsonOrRaw;

                var cmd = obj.TryGetValue("cmd", out var c) ? Convert.ToString(c) : "";
                var mid = obj.TryGetValue("message_id", out var m) ? Convert.ToString(m) : "";
                return string.IsNullOrWhiteSpace(cmd)
                    ? jsonOrRaw
                    : $"{cmd} (message_id={mid})";
            }
            catch
            {
                return jsonOrRaw;
            }
        }

        private static string ExtractRxSummary(string jsonLine)
        {
            try
            {
                var obj = Json.DeserializeObject(jsonLine) as Dictionary<string, object>;
                if (obj == null) return jsonLine;

                var respond = obj.TryGetValue("respond", out var r) ? Convert.ToString(r) : "";
                var task = obj.TryGetValue("task", out var t) ? Convert.ToString(t) : "";
                var action = obj.TryGetValue("action", out var a) ? Convert.ToString(a) : "";
                var mid = obj.TryGetValue("message_id", out var m) ? Convert.ToString(m) : "";
                var data =obj.TryGetValue("data", out var d) ? d : null;
                var respondString = $"respond={respond}, task={task}, action={action}, message_id={mid}";
                if (data != null)
                {
                    var dataString = Json.Serialize(data);
                    return $"{respondString}, data={dataString}";
                }

                return respondString;
            }
            catch
            {
                return jsonLine;
            }
        }

        private void EnsureConnected()
        {
            if (!IsConnected) throw new InvalidOperationException("Not connected.");
        }

        private void EmitLog(string msg) => Log?.Invoke(this, msg);

        /// <summary>
        /// Configure a static local endpoint for the next connection.
        /// </summary>
        public void SetLocalEndpoint(string ip, int port)
        {
            if (string.IsNullOrWhiteSpace(ip))
            {
                _localEndpoint = null;
                return;
            }

            if (!IPAddress.TryParse(ip, out var address))
            {
                _localEndpoint = null;
                return;
            }

            _localEndpoint = new IPEndPoint(address, port);
        }

        private async Task ReadLoopAsync(CancellationToken ct)
        {
            try
            {
                while (!ct.IsCancellationRequested)
                {
                    var line = await _reader.ReadLineAsync().ConfigureAwait(false);
                    if (line == null)
                    {
                        EmitLog("[INFO] Server closed connection.");
                        return;
                    }

                    if (line.Trim().Length == 0) continue;
                    Rx?.Invoke(this, $"[RX] {ExtractRxSummary(line)}");
                }
            }
            catch (IOException)
            {
                EmitLog("[INFO] Connection dropped (IO).");
            }
            catch (ObjectDisposedException)
            {
                // shutdown
            }
            catch (Exception ex)
            {
                EmitLog($"[READ ERR] {ex.GetType().Name}: {ex.Message}");
            }
        }
        #endregion
    }
}
