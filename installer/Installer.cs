using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("AL ARAB CONSTRUCTION Sale Purchase Setup")]
[assembly: AssemblyDescription("Installer for AL ARAB CONSTRUCTION Sale Purchase Manager")]
[assembly: AssemblyCompany("AL ARAB CONSTRUCTION")]
[assembly: AssemblyProduct("AL ARAB CONSTRUCTION Sale Purchase Manager")]
[assembly: AssemblyVersion("7.2.0.0")]
[assembly: AssemblyFileVersion("7.2.0.0")]

namespace SmartKhataInstaller
{
    static class InstallerProgram
    {
        const string AppName = "AL ARAB CONSTRUCTION - Sale Purchase Manager";
        static readonly string InstallDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Smart Khata Plot Manager");
        static readonly string AppExe = Path.Combine(InstallDir, "SmartKhata.exe");
        static readonly string Uninstaller = Path.Combine(InstallDir, "Uninstall.exe");

        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            if (args.Length > 0 && args[0].Equals("/uninstall", StringComparison.OrdinalIgnoreCase)) { Uninstall(); return; }
            Install();
        }

        static void Install()
        {
            DialogResult answer = MessageBox.Show(
                "Install AL ARAB CONSTRUCTION Sale Purchase Manager on this computer?\n\nIt includes Purchase, Investors, Expenses, House Sales, Wallets and Reports.",
                "AL ARAB CONSTRUCTION Setup", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;
            try
            {
                if (!CloseRunningApplication()) return;
                Directory.CreateDirectory(InstallDir);
                using (Stream input = Assembly.GetExecutingAssembly().GetManifestResourceStream("SmartKhata.exe"))
                {
                    if (input == null) throw new Exception("Application payload is missing.");
                    using (FileStream output = File.Create(AppExe)) input.CopyTo(output);
                }
                File.Copy(Application.ExecutablePath, Uninstaller, true);
                TryDelete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Smart Khata.lnk"));
                TryDelete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Smart Khata.lnk"));
                CreateShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "AL ARAB Sale Purchase.lnk"), AppExe, AppName);
                CreateShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "AL ARAB Sale Purchase.lnk"), AppExe, AppName);

                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\SmartKhataPlotManager"))
                {
                    key.SetValue("DisplayName", AppName); key.SetValue("DisplayVersion", "7.2.0"); key.SetValue("Publisher", "AL ARAB CONSTRUCTION");
                    key.SetValue("InstallLocation", InstallDir); key.SetValue("DisplayIcon", AppExe);
                    key.SetValue("UninstallString", "\"" + Uninstaller + "\" /uninstall");
                    key.SetValue("NoModify", 1, RegistryValueKind.DWord); key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                }
                DialogResult launch = MessageBox.Show("AL ARAB Sale Purchase Manager installed successfully.\n\nA shortcut was added to your Desktop.\n\nOpen it now?", "Installation Complete", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (launch == DialogResult.Yes) Process.Start(AppExe);
            }
            catch (Exception ex) { MessageBox.Show("Installation failed:\n\n" + ex.Message, "AL ARAB CONSTRUCTION Setup", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        static bool CloseRunningApplication()
        {
            Process[] running = Process.GetProcessesByName("SmartKhata");
            if (running.Length == 0) return true;

            DialogResult close = MessageBox.Show(
                "AL ARAB Sale Purchase Manager is currently running.\n\nSetup must close it before installing the update. Close it now?",
                "Application Is Running", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (close != DialogResult.Yes) return false;

            foreach (Process process in running)
            {
                try
                {
                    process.CloseMainWindow();
                    process.WaitForExit(7000);
                }
                catch { }
            }

            running = Process.GetProcessesByName("SmartKhata");
            if (running.Length == 0) return true;
            DialogResult force = MessageBox.Show(
                "The application did not close normally. Force close it and continue?\n\nSaved records are stored automatically.",
                "Close Required", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (force != DialogResult.Yes) return false;
            foreach (Process process in running)
            {
                try { process.Kill(); process.WaitForExit(3000); }
                catch { }
            }
            return Process.GetProcessesByName("SmartKhata").Length == 0;
        }

        static void Uninstall()
        {
            if (MessageBox.Show("Remove AL ARAB Sale Purchase Manager?\n\nYour saved business data will be kept for safety.", "Uninstall AL ARAB", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                TryDelete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "AL ARAB Sale Purchase.lnk"));
                TryDelete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "AL ARAB Sale Purchase.lnk"));
                TryDelete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Smart Khata.lnk"));
                TryDelete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Smart Khata.lnk")); TryDelete(AppExe);
                try { Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\SmartKhataPlotManager"); } catch { }
                MessageBox.Show("AL ARAB Sale Purchase Manager was removed. Your data was not deleted.", "Uninstall Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Process.Start(new ProcessStartInfo { FileName = "cmd.exe", Arguments = "/c ping 127.0.0.1 -n 3 > nul & rmdir /s /q \"" + InstallDir + "\"", WindowStyle = ProcessWindowStyle.Hidden, CreateNoWindow = true });
            }
            catch (Exception ex) { MessageBox.Show("Uninstall failed:\n" + ex.Message, "Uninstall Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        static void TryDelete(string path) { try { if (File.Exists(path)) File.Delete(path); } catch { } }
        static void CreateShortcut(string shortcutPath, string targetPath, string description)
        {
            Type type = Type.GetTypeFromProgID("WScript.Shell"); dynamic shell = Activator.CreateInstance(type); dynamic shortcut = shell.CreateShortcut(shortcutPath);
            shortcut.TargetPath = targetPath; shortcut.WorkingDirectory = InstallDir; shortcut.Description = description; shortcut.IconLocation = targetPath + ",0"; shortcut.Save();
        }
    }
}
