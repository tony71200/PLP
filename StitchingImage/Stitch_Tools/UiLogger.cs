using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace StitchingImage.Stitch_Tools
{
    public enum LogLevel
    {
        Info,
        Warning,
        Error
    }

    public static class UiLogger
    {
        private static readonly object _lock = new object();
        private static ListBox _listBox;
        private static string _logFilePath;

        public static void Initialize(ListBox listBox, string logFilePath)
        {
            _listBox = listBox;
            _logFilePath = logFilePath;
            if (!string.IsNullOrWhiteSpace(_logFilePath))
            {
                var dir = Path.GetDirectoryName(_logFilePath);
                if (!string.IsNullOrWhiteSpace(dir))
                    Directory.CreateDirectory(dir);
            }
        }

        public static void Info(string message) => Log(LogLevel.Info, message);

        public static void Warning(string message) => Log(LogLevel.Warning, message);

        public static void Error(string message, Exception ex = null)
        {
            var full = ex == null ? message : $"{message} | {ex}";
            Log(LogLevel.Error, full);
        }

        public static void Log(LogLevel level, string message)
        {
            var entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}";
            lock (_lock)
            {
                if (!string.IsNullOrWhiteSpace(_logFilePath))
                {
                    File.AppendAllText(_logFilePath, entry + Environment.NewLine);
                }
            }

            if (_listBox == null)
                return;

            if (_listBox.IsDisposed)
                return;

            if (_listBox.InvokeRequired)
            {
                _listBox.BeginInvoke(new Action(() => AppendToListBox(entry)));
            }
            else
            {
                AppendToListBox(entry);
            }
        }

        private static void AppendToListBox(string entry)
        {
            if (_listBox == null || _listBox.IsDisposed)
                return;

            _listBox.Items.Add(entry);
            if (_listBox.Items.Count > 0)
                _listBox.TopIndex = _listBox.Items.Count - 1;
        }
    }
}
