using System;
using System.Threading;
using System.Windows.Forms;

namespace SmartKhataPlotManager
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--self-test")
            {
                Environment.ExitCode = SelfTest.Run();
                return;
            }
            bool created;
            using (Mutex mutex = new Mutex(true, "SmartKhataPlotManager_SingleInstance", out created))
            {
                if (!created)
                {
                    MessageBox.Show("Smart Khata is already running.", "Smart Khata", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
        }
    }
}
