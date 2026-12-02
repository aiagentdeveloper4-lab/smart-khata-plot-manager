using System;
using System.Drawing;
using System.Windows.Forms;
using SmartKhataPlotManager;

class UiSmoke
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        MainForm form = new MainForm();
        form.Size = new Size(1280, 760);
        form.Show();
        Application.DoEvents();
        TabControl tabs = FindTabs(form);
        for (int tab = 0; tab < tabs.TabPages.Count; tab++)
        {
            tabs.SelectedIndex = tab;
            Application.DoEvents();
            using (Bitmap image = new Bitmap(form.Width, form.Height))
            {
                form.DrawToBitmap(image, new Rectangle(0, 0, image.Width, image.Height));
                image.Save("ui-smoke-" + tab + ".png");
            }
        }
        form.Close();
    }

    static TabControl FindTabs(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            TabControl tabs = control as TabControl;
            if (tabs != null) return tabs;
            TabControl nested = FindTabs(control);
            if (nested != null) return nested;
        }
        return null;
    }
}
