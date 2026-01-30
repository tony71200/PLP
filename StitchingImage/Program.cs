using StitchingImage.Stitch_Tools.Utils;
using System;
using System.Windows.Forms;

namespace StitchingImage
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.ThreadException += (sender, args) =>
            {
                ErrorReporter.Report(
                    ErrorCode.MainUiThreadException,
                    "Unhandled UI Error",
                    "UI thread encountered an unexpected error.",
                    args.Exception);
            };
            AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
            {
                ErrorReporter.Report(
                    ErrorCode.MainUnhandledException,
                    "Unhandled Error",
                    "Unexpected error occurred.",
                    args.ExceptionObject as Exception);
            };

            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                var settings = AppSettings.Load();
                Logger.Info("Program start.");
                Application.Run(new MainForm(settings));
            }
            catch (Exception ex)
            {
                ErrorReporter.Report(
                    ErrorCode.MainStartupFailed,
                    "Startup Error",
                    "Failed to start application.",
                    ex);
            }
        }
    }
}
