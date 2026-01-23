using System;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using StitchingImage.Stitch_Tools;

namespace StitchingImage.Connection
{
    public enum ConnectionState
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
        private CancellationTokenSource _cts;
        private Task _connectTask;

        public event Action<ConnectionState, string> StateChanged;

        public ConnectionState State { get; private set; } = ConnectionState.Disconnected;

        public void Start(string host, int port, int maxAttempts, TimeSpan delay)
        {
            Stop();

            _cts = new CancellationTokenSource();
            _connectTask = Task.Run(() => ConnectLoop(host, port, maxAttempts, delay, _cts.Token));
        }

        public void Stop()
        {
            lock (_lock)
            {
                _cts?.Cancel();
                _cts = null;
            }

            try
            {
                _connectTask?.Wait(500);
            }
            catch
            {
                // ignore
            }
            finally
            {
                _connectTask = null;
            }

            CloseClient();
            UpdateState(ConnectionState.Disconnected, "Disconnected");
        }

        private void ConnectLoop(string host, int port, int maxAttempts, TimeSpan delay, CancellationToken token)
        {
            UpdateState(ConnectionState.Connecting, $"Connecting to {host}:{port}...");
            Logger.Info($"TCP connect loop started. Target={host}:{port}, attempts={maxAttempts}, delay={delay.TotalSeconds}s");

            for (var attempt = 1; attempt <= maxAttempts && !token.IsCancellationRequested; attempt++)
            {
                try
                {
                    UpdateState(ConnectionState.Connecting, $"Attempt {attempt}/{maxAttempts} -> {host}:{port}");
                    Logger.Info($"TCP connect attempt {attempt}/{maxAttempts} to {host}:{port}");

                    var client = new TcpClient();
                    var connectTask = client.ConnectAsync(host, port);
                    var completed = Task.WhenAny(connectTask, Task.Delay(TimeSpan.FromSeconds(3), token)).Result;

                    if (completed == connectTask && client.Connected)
                    {
                        lock (_lock)
                        {
                            _client = client;
                        }

                        UpdateState(ConnectionState.Connected, $"Connected to {host}:{port}");
                        Logger.Info($"TCP connected to {host}:{port}");
                        return;
                    }

                    client.Close();
                    Logger.Warning($"TCP connect timeout {attempt}/{maxAttempts}.");
                }
                catch (Exception ex)
                {
                    Logger.Warning($"TCP connect failed {attempt}/{maxAttempts}: {ex.Message}");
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

            UpdateState(ConnectionState.Failed, $"Failed to connect to {host}:{port}");
            Logger.Warning($"TCP connect failed after {maxAttempts} attempts.");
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

        private void UpdateState(ConnectionState state, string message)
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
