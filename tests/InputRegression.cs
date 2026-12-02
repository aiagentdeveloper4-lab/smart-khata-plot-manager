using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SmartKhataPlotManager;

class InputRegression
{
    static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
    static string Lines(string text) { return text.Replace("\r\n", "\n"); }
    static System.Collections.Generic.IEnumerable<TextBox> Inputs(DependencyObject parent)
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            DependencyObject child = VisualTreeHelper.GetChild(parent, i);
            TextBox box = child as TextBox;
            if (box != null) yield return box;
            foreach (TextBox nested in Inputs(child)) yield return nested;
        }
    }
    static TextBox Box(MainWindow w, string name) { return (TextBox)w.FindName(name); }
    static void Call(MainWindow w, string name) { typeof(MainWindow).GetMethod(name, Private).Invoke(w, new object[] { null, null }); }
    [STAThread]
    static int Main(string[] args)
    {
        string directory = Path.Combine(Path.GetTempPath(), "khata-input-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            App app = new App(); app.InitializeComponent();
            app.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            MainWindow w = new MainWindow();
            // Constructor only reads production data. Redirect all writes before showing/closing.
            DataStore store = (DataStore)typeof(MainWindow).GetField("store", Private).GetValue(w);
            typeof(DataStore).GetProperty("DataDirectory").GetSetMethod(true).Invoke(store, new object[] { directory });
            typeof(DataStore).GetProperty("DataFile").GetSetMethod(true).Invoke(store, new object[] { Path.Combine(directory, "test.xml") });
            typeof(MainWindow).GetField("data", Private).SetValue(w, new AppData());
            typeof(MainWindow).GetMethod("RefreshAll", Private).Invoke(w, null);
            ((FrameworkElement)w.FindName("DashboardPage")).Visibility = Visibility.Collapsed;
            ((FrameworkElement)w.FindName("PurchasePage")).Visibility = Visibility.Visible;
            ((TextBlock)w.FindName("PageTitle")).Text = "Purchase & Investors";
            ((TextBlock)w.FindName("PageSubtitle")).Text = "Acquire property, plan houses and manage investor funding";
            w.Show(); w.UpdateLayout();
            foreach (Size size in new Size[] { new Size(1240, 760), new Size(1500, 900) })
            {
                w.Width = size.Width; w.Height = size.Height; w.UpdateLayout();
                FrameworkElement page = (FrameworkElement)w.FindName("PurchasePage");
                string[] fields = { "PlotNameBox", "PlotLocationBox", "PlotDatePicker", "PlotSellerBox", "PlotMarlaBox", "PlotRateBox", "PlotUnitsBox", "PlotTotalBox", "PlotWalletCombo", "PlotPaidBox", "PlotNotesBox", "BuyInvestorProjectCombo", "BuyInvestorNameBox", "BuyInvestorPhoneBox", "BuyInvestorDatePicker", "BuyInvestorAmountBox", "BuyInvestorWalletCombo", "BuyInvestorNotesBox", "SaveProjectButton", "SaveFundingButton", "BuyInvestorProfitText", "PlotGrid", "PurchaseInvestorGrid" };
                foreach (string field in fields)
                {
                    FrameworkElement element = (FrameworkElement)w.FindName(field);
                    Rect bounds = element.TransformToAncestor(page).TransformBounds(new Rect(element.RenderSize));
                    Check(bounds.Left >= -0.1 && bounds.Top >= -0.1 && bounds.Right <= page.ActualWidth + 0.1 && bounds.Bottom <= page.ActualHeight + 0.1, "Field offscreen at " + size + ": " + field);
                    Check(element.ActualHeight > 0 && element.ActualWidth > 0, "Field is hidden: " + field);
                }
                Check(((DataGrid)w.FindName("PlotGrid")).ActualHeight >= 100 && ((DataGrid)w.FindName("PurchaseInvestorGrid")).ActualHeight >= 100, "Record tables need room for a header and a full row");
                Check(w.FindName("PurchaseFormScroll") == null, "Purchase form must not scroll");
            }
            Console.WriteLine("All purchase/investor fields and buttons fit at 1240x760 and 1500x900 PASS");
            TextBox name = Box(w, "PlotNameBox");
            name.Text = "AgjpQy 1234567890"; name.Focus(); w.UpdateLayout();
            ScrollViewer host = (ScrollViewer)name.Template.FindName("PART_ContentHost", name);
            Rect glyph = name.GetRectFromCharacterIndex(0);
            Console.WriteLine("Text line height={0:F2}, viewport={1:F2}, field={2:F2}", glyph.Height, host.ViewportHeight, name.ActualHeight);
            bool fits = host.ViewportHeight >= glyph.Height;
            string fullName = "Project AgjpQy " + new string('W', 180) + " \u0627\u0644\u0639\u0631\u0628 END-NAME";
            string location = new string('L', 220) + " END-LOCATION";
            string seller = "Seller \u0639\u0644\u06cc " + new string('S', 180) + " END-SELLER";
            string notes = "First line AgjpQy\r\nSecond line \u0627\u0644\u0639\u0631\u0628\r\n" + new string('N', 250) + " END-NOTES";
            name.SelectAll(); name.SelectedText = fullName;
            Box(w, "PlotLocationBox").Text = location;
            Box(w, "PlotSellerBox").Text = seller;
            Box(w, "PlotNotesBox").Text = notes;
            Box(w, "PlotMarlaBox").Text = "12.75";
            Box(w, "PlotRateBox").Text = "123456.78";
            Box(w, "PlotUnitsBox").Text = "3";
            Box(w, "PlotPaidBox").Text = "0";
            Call(w, "SavePlot_Click");
            AppData loaded = store.Load();
            Check(loaded.Plots.Count == 1, "Project was not created");
            Plot p = loaded.Plots.Single();
            Check(p.Name == fullName && p.Location == location && p.Seller == seller && Lines(p.Notes) == Lines(notes), "Saved text differs");
            Check(p.TotalMarla == 12.75m && p.RatePerMarla == 123456.78m && p.PlannedUnits == 3, "Numeric values differ");
            typeof(MainWindow).GetField("data", Private).SetValue(w, loaded);
            typeof(MainWindow).GetMethod("RefreshAll", Private).Invoke(w, null);
            ((DataGrid)w.FindName("PlotGrid")).SelectedIndex = 0;
            Check(name.Text == fullName && Lines(Box(w, "PlotNotesBox").Text) == Lines(notes), "Reloaded form text differs");
            name.Text = "AgjpQy 1234567890 - fully visible";
            Box(w, "PlotLocationBox").Text = "Lahore - Block A";
            Box(w, "PlotSellerBox").Text = "Muhammad Ali";
            Box(w, "PlotNotesBox").Text = "First line AgjpQy\r\nSecond line 1234567890";
            w.UpdateLayout();
            RenderTargetBitmap bitmap = new RenderTargetBitmap((int)w.ActualWidth, (int)w.ActualHeight, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(w);
            PngBitmapEncoder encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using (FileStream stream = File.Create(Path.Combine(directory, "inputs.png"))) encoder.Save(stream);
            w.Width = 1240; w.Height = 760; w.UpdateLayout();
            RenderTargetBitmap compact = new RenderTargetBitmap((int)w.ActualWidth, (int)w.ActualHeight, 96, 96, PixelFormats.Pbgra32);
            compact.Render(w);
            PngBitmapEncoder compactEncoder = new PngBitmapEncoder(); compactEncoder.Frames.Add(BitmapFrame.Create(compact));
            using (FileStream stream = File.Create(Path.Combine(directory, "inputs-compact.png"))) compactEncoder.Save(stream);
            w.Width = 1500; w.Height = 900; w.UpdateLayout();
            string[] pages = { "PurchasePage", "ExpensePage", "SalePage", "InvestorPage", "WalletPage", "SettingsPage" };
            int checkedInputs = 0;
            foreach (string page in pages)
            {
                foreach (string other in pages) ((FrameworkElement)w.FindName(other)).Visibility = other == page ? Visibility.Visible : Visibility.Collapsed;
                w.UpdateLayout();
                foreach (TextBox input in Inputs((DependencyObject)w.FindName(page)).ToArray())
                {
                    if (string.IsNullOrEmpty(input.Name) || input.Name == "PART_TextBox") continue;
                    input.Text = "AgjpQy 0123456789";
                    input.Focus(); w.UpdateLayout();
                    ScrollViewer content = input.Template.FindName("PART_ContentHost", input) as ScrollViewer;
                    if (content == null) continue;
                    Rect line = input.GetRectFromCharacterIndex(0);
                    Check(content.ViewportHeight + 0.1 >= line.Height, "Clipped field: " + input.Name);
                    if (!input.AcceptsReturn && !line.IsEmpty)
                        Check(Math.Abs((line.Top + line.Bottom) / 2 - input.ActualHeight / 2) < 2, "Text not centered: " + input.Name);
                    checkedInputs++;
                }
            }
            Console.WriteLine("Checked layout in {0} named inputs across six forms", checkedInputs);
            w.Close(); app.Shutdown();
            Console.WriteLine("Full text and numeric create/save/reload PASS. Screenshot: " + Path.Combine(directory, "inputs.png"));
            Check(fits, "CLIPPED: text line exceeds input viewport");
            Console.WriteLine("Input layout PASS"); return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
