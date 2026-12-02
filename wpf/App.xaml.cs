using System;
using System.IO;
using System.Windows;

namespace SmartKhataPlotManager
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            if (e.Args.Length > 0 && e.Args[0] == "--self-test")
            {
                Environment.ExitCode = SelfTest.Run(); Shutdown(); return;
            }
            MainWindow window = new MainWindow(); MainWindow = window;
            if (e.Args.Length > 0 && e.Args[0] == "--screenshots")
            {
                window.Loaded += delegate { window.CaptureScreenshots(Environment.CurrentDirectory); Shutdown(); };
            }
            window.Show();
        }
    }
}
