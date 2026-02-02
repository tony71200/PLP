using System;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using StitchingImage.Stitch_Tools.Utils;

namespace StitchingImage.Connection
{
    public enum ConnectionStateTCP
    {
        Disconnected,
        Connecting,
        Connected,
        Failed
    }

    public sealed class TcpConnectionManager : IDisposable
    {
        private readonly object _lock = new object();
        private TcpClient _client;
        private TcpListener _listener;
        private CancellationTokenSource _cts;
        private Task _listenTask;

        public event Action<ConnectionStateTCP, string> StateChanged;

        public ConnectionStateTCP State { get; private set; } = ConnectionStateTCP.Disconnected;

        public void Start(string host, int port, int maxAttempts, TimeSpan delay)
        {
            Stop();

            _cts = new CancellationTokenSource();
            // Tony 20260202 Switch to TCP host listener (ISP role).
            _listenTask = Task.Run(() => ListenLoop(host, port, maxAttempts, delay, _cts.Token));
        }

        public void Stop()
        {
            lock (_lock)
            {
                _cts?.Cancel();
                _cts = null;
            }

            // Tony 20260202 Stop listener before waiting to unblock AcceptTcpClient.
            CloseListener();

            try
            {
                _listenTask?.Wait(500);
            }
            catch
            {
                // ignore
            }
            finally
            {
                _listenTask = null;
            }

            CloseClient();
            UpdateState(ConnectionStateTCP.Disconnected, "Disconnected");
        }

        private void ListenLoop(string host, int port, int maxAttempts, TimeSpan delay, CancellationToken token)
        {
            var bindAddress = ResolveBindAddress(host);
            var bindLabel = bindAddress == System.Net.IPAddress.Any ? "0.0.0.0" : bindAddress.ToString();
            // Tony 20260202 Start TCP host listener with retry support.
            UpdateState(ConnectionStateTCP.Connecting, $"Starting TCP host on {bindLabel}:{port}...");
            Logger.Info($"TCP listen loop started. Bind={bindLabel}:{port}, attempts={maxAttempts}, delay={delay.TotalSeconds}s");

            for (var attempt = 1; attempt <= maxAttempts && !token.IsCancellationRequested; attempt++)
            {
                try
                {
                    UpdateState(ConnectionStateTCP.Connecting, $"Attempt {attempt}/{maxAttempts} -> {bindLabel}:{port}");
                    Logger.Info($"TCP listen attempt {attempt}/{maxAttempts} on {bindLabel}:{port}");
                    var listener = new TcpListener(bindAddress, port);
                    listener.Start();
                    lock (_lock)
                    {
                        _listener = listener;
                    }

                    UpdateState(ConnectionStateTCP.Connected, $"Listening on {bindLabel}:{port}");
                    Logger.Info($"TCP listener started on {bindLabel}:{port}");
                    break;
                }
                catch (Exception ex)
                {
                    Logger.Warning($"TCP listen failed {attempt}/{maxAttempts}: {ex.Message}");
                }

                if (attempt < maxAttempts && !token.IsCancellationRequested)
                {
                    try
                    {
                        Task.Delay(delay, token).Wait(token);
                    }
                    catch
                    {
                        // ignore
                    }
                }
            }

            if (_listener == null)
            {
                UpdateState(ConnectionStateTCP.Failed, $"Failed to start host on {bindLabel}:{port}");
                Logger.Warning($"TCP listener failed after {maxAttempts} attempts.");
                return;
            }

            while (!token.IsCancellationRequested)
            {
                try
                {
                    var client = _listener.AcceptTcpClient();
                    if (token.IsCancellationRequested)
                    {
                        client.Close();
                        break;
                    }

                    lock (_lock)
                    {
                        _client?.Close();
                        _client = client;
                    }

                    var remoteEndPoint = client.Client?.RemoteEndPoint?.ToString() ?? "unknown";
                    // Tony 20260202 Update state when AH01 connects to ISP host.
                    UpdateState(ConnectionStateTCP.Connected, $"Client connected: {remoteEndPoint}");
                    Logger.Info($"TCP client connected from {remoteEndPoint}");

#if DEBUG
                    _ = DebugReceiveLoop(client, token);
#endif
                }
                catch (SocketException ex)
                {
                    if (token.IsCancellationRequested)
                        break;
                    Logger.Warning($"TCP accept failed: {ex.Message}");
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
            }
        }

        private void CloseClient()
        {
            lock (_lock)
            {
                if (_client == null)
                    return;

                try
                {
                    _client.Close();
                }
                catch
                {
                    // ignore
                }
                finally
                {
                    _client = null;
                }
            }
        }

        private void CloseListener()
        {
            // Tony 20260202 Ensure TCP listener shuts down cleanly.
            lock (_lock)
            {
                if (_listener == null)
                    return;

                try
                {
                    _listener.Stop();
                }
                catch
                {
                    // ignore
                }
                finally
                {
                    _listener = null;
                }
            }
        }

        private static System.Net.IPAddress ResolveBindAddress(string host)
        {
            // Tony 20260202 Default to binding on any interface when host is empty.
            if (string.IsNullOrWhiteSpace(host) || host == "0.0.0.0")
            {
                return System.Net.IPAddress.Any;
            }

            if (System.Net.IPAddress.TryParse(host, out var address))
            {
                return address;
            }

            return System.Net.IPAddress.Any;
        }

#if DEBUG
        private static async Task DebugReceiveLoop(TcpClient client, CancellationToken token)
        {
            // Tony 20260202 DEBUG-only: simulate processing when a payload is received.
            var buffer = new byte[4096];
            try
            {
                using (var stream = client.GetStream())
                {
                    while (!token.IsCancellationRequested && client.Connected)
                    {
                        if (!stream.DataAvailable)
                        {
                            await Task.Delay(200, token);
                            continue;
                        }

                        var read = await stream.ReadAsync(buffer, 0, buffer.Length, token);
                        if (read <= 0)
                            break;

                        var payload = System.Text.Encoding.UTF8.GetString(buffer, 0, read);
                        Logger.Info($"DEBUG received payload: {payload}");
                        Logger.Info("DEBUG simulated execution for received command.");
                    }
                }
                    
            }
            catch (OperationCanceledException)
            {
                // ignore
            }
            catch (Exception ex)
            {
                Logger.Warning($"DEBUG receive loop error: {ex.Message}");
            }
        }
#endif

        private void UpdateState(ConnectionStateTCP state, string message)
        {
            State = state;
            StateChanged?.Invoke(state, message);
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
