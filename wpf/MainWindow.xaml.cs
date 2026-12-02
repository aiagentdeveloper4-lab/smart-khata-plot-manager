using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;
using WinForms = System.Windows.Forms;

namespace SmartKhataPlotManager
{
    public partial class MainWindow : Window
    {
        private readonly DataStore store = new DataStore();
        private AppData data;
        private bool refreshing;
        private string editingPlotId, editingExpenseId, editingSaleId, editingInvestorId, editingBuyInvestorId;

        public MainWindow()
        {
            InitializeComponent();
            try { data = store.Load(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Data warning", MessageBoxButton.OK, MessageBoxImage.Warning); data = new AppData(); }
            data.Normalize();
            if (string.IsNullOrWhiteSpace(data.Settings.BusinessName) || string.Equals(data.Settings.BusinessName.Trim(), "Smart Khata", StringComparison.OrdinalIgnoreCase))
                data.Settings.BusinessName = "AL ARAB CONSTRUCTION";
            data.Settings.LogoPath = "";
            TodayText.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy").ToUpperInvariant();
            PlotDatePicker.SelectedDate = ExpenseDatePicker.SelectedDate = SaleDatePicker.SelectedDate = InvestorDatePicker.SelectedDate = BuyInvestorDatePicker.SelectedDate = EntryDatePicker.SelectedDate = DateTime.Today;
            PlotUnitsBox.Text = "1";
            ExpenseUnitCombo.ItemsSource = new string[] { "Nos", "Bag", "Kg", "Ton", "Foot", "Sq. Ft", "Meter", "Liter", "Day", "Job", "Other" }; ExpenseUnitCombo.SelectedIndex = 0;
            WalletTypeCombo.ItemsSource = new string[] { "Cash", "Bank", "Mobile Wallet", "Other" }; WalletTypeCombo.SelectedIndex = 0;
            EntryTypeCombo.ItemsSource = new string[] { "Deposit", "Withdrawal" }; EntryTypeCombo.SelectedIndex = 0;
            ReportTypeCombo.ItemsSource = new string[] { "Project & Houses", "Material Expenses", "House Sales", "Investor Profit", "Wallet Ledger" }; ReportTypeCombo.SelectedIndex = 0;
            DataPathText.Text = "Automatic local database: " + store.DataFile;
            ApplyTheme(); RefreshAll();
            SetStatus("Ready — " + data.Plots.Count + " project(s), " + data.Investors.Count + " investor record(s), local database connected");
            Closing += delegate { try { store.Save(data); } catch { } };
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        { if (e.ClickCount == 2) ToggleMaximize(); else DragMove(); }
        private void Minimize_Click(object sender, RoutedEventArgs e) { WindowState = WindowState.Minimized; }
        private void Maximize_Click(object sender, RoutedEventArgs e) { ToggleMaximize(); }
        private void ToggleMaximize() { WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized; }
        private void Close_Click(object sender, RoutedEventArgs e) { Close(); }

        private void Nav_Click(object sender, RoutedEventArgs e)
        {
            RadioButton selected = sender as RadioButton; if (selected == null) return;
            FrameworkElement[] pages = { DashboardPage, PurchasePage, ExpensePage, SalePage, InvestorPage, WalletPage, ReportsPage, SettingsPage };
            foreach (FrameworkElement page in pages) page.Visibility = page.Name == Convert.ToString(selected.Tag) ? Visibility.Visible : Visibility.Collapsed;
            string title = Convert.ToString(selected.Content).Trim(); while (title.Length > 0 && !char.IsLetter(title[0])) title = title.Substring(1).Trim(); PageTitle.Text = title;
            string tag = Convert.ToString(selected.Tag); PageSubtitle.Text = tag == "DashboardPage" ? "Business performance and portfolio overview" : tag == "PurchasePage" ? "Acquire property, plan houses and manage investor funding" : tag == "ExpensePage" ? "Track construction material, units, rates and project costs" : tag == "SalePage" ? "Sell completed houses with automatic no-loss protection" : tag == "InvestorPage" ? "Investment percentage, capital usage, returns and profit/loss" : tag == "WalletPage" ? "Connected cash, bank and mobile-wallet ledger" : tag == "ReportsPage" ? "Operational and financial reports ready for export" : "Business preferences, backups and local data controls";
            SetStatus(title + " module opened");
            if (ReportsPage.Visibility == Visibility.Visible) RefreshReport();
        }

        public void CaptureScreenshots(string directory)
        {
            FrameworkElement[] pages = { DashboardPage, PurchasePage, ExpensePage, SalePage, InvestorPage, WalletPage, ReportsPage, SettingsPage };
            string[] titles = { "Dashboard", "Purchase & Investors", "Material Expenses", "House Sales", "Investors", "Wallets", "Reports", "Settings" };
            string[] subtitles = { "Business performance and portfolio overview", "Acquire property, plan houses and manage investor funding", "Track construction material, units, rates and project costs", "Sell completed houses with automatic no-loss protection", "Investment percentage, capital usage, returns and profit/loss", "Connected cash, bank and mobile-wallet ledger", "Operational and financial reports ready for export", "Business preferences, backups and local data controls" };
            for (int index = 0; index < pages.Length; index++)
            {
                foreach (FrameworkElement page in pages) page.Visibility = Visibility.Collapsed;
                pages[index].Visibility = Visibility.Visible; PageTitle.Text = titles[index]; PageSubtitle.Text = subtitles[index]; UpdateLayout();
                RenderTargetBitmap bitmap = new RenderTargetBitmap((int)ActualWidth, (int)ActualHeight, 96, 96, PixelFormats.Pbgra32); bitmap.Render(this);
                PngBitmapEncoder encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
                using (FileStream stream = File.Create(Path.Combine(directory, "wpf-ui-" + index + ".png"))) encoder.Save(stream);
            }
        }

        private decimal Number(string text)
        { decimal value; string clean = (text ?? "").Replace(",", "").Replace("PKR", "").Trim(); return decimal.TryParse(clean, NumberStyles.Any, CultureInfo.InvariantCulture, out value) || decimal.TryParse(clean, out value) ? value : 0; }
        private string Money(decimal value) { return "PKR " + value.ToString("N2"); }
        private string Num(decimal value) { return value.ToString("0.##"); }
        private DateTime Date(DatePicker picker) { return picker.SelectedDate ?? DateTime.Today; }
        private string PlotName(string id) { Plot p = data.Plots.FirstOrDefault(x => x.Id == id); return p == null ? "Deleted plot" : p.Name; }
        private Plot SelectedPlot(ComboBox combo) { PlotChoice c = combo.SelectedItem as PlotChoice; return c == null ? null : data.Plots.FirstOrDefault(x => x.Id == c.Id); }
        private Wallet SelectedWallet(ComboBox combo) { PlotChoice c = combo.SelectedItem as PlotChoice; return c == null ? null : data.Wallets.FirstOrDefault(x => x.Id == c.Id); }
        private decimal SoldMarla(string plotId, string exceptId) { return data.Sales.Where(x => x.PlotId == plotId && x.Id != exceptId).Sum(x => x.MarlaSold); }
        private int Units(Plot plot) { return plot == null || plot.PlannedUnits <= 0 ? 1 : plot.PlannedUnits; }
        private int SoldUnits(string plotId, string exceptSaleId) { return data.Sales.Count(x => x.PlotId == plotId && x.Id != exceptSaleId); }
        private decimal ProjectExpenses(Plot plot) { return plot == null ? 0 : data.Expenses.Where(x => x.PlotId == plot.Id).Sum(x => x.Amount); }
        private decimal ProjectTotalInvestment(Plot plot) { return plot == null ? 0 : plot.TotalPrice + ProjectExpenses(plot); }
        private decimal GeneralExpenses(Plot plot) { return plot == null ? 0 : data.Expenses.Where(x => x.PlotId == plot.Id && string.IsNullOrWhiteSpace(x.UnitName)).Sum(x => x.Amount); }
        private decimal HouseSpecificExpenses(Plot plot, string unitName)
        { return plot == null || string.IsNullOrWhiteSpace(unitName) ? 0 : data.Expenses.Where(x => x.PlotId == plot.Id && !string.IsNullOrWhiteSpace(x.UnitName) && string.Equals(x.UnitName.Trim(), unitName.Trim(), StringComparison.OrdinalIgnoreCase)).Sum(x => x.Amount); }
        private decimal HouseBreakEven(Plot plot, string unitName)
        {
            if (plot == null) return 0;
            List<string> soldNames = data.Sales.Where(x => x.PlotId == plot.Id && !string.IsNullOrWhiteSpace(x.UnitName)).Select(x => x.UnitName.Trim()).ToList();
            bool alreadyRepresented = !string.IsNullOrWhiteSpace(unitName) && soldNames.Any(x => string.Equals(x, unitName.Trim(), StringComparison.OrdinalIgnoreCase));
            int representedHouses = SoldUnits(plot.Id, null) + (!string.IsNullOrWhiteSpace(unitName) && !alreadyRepresented ? 1 : 0);
            decimal unassigned = representedHouses >= Units(plot) ? data.Expenses.Where(x => x.PlotId == plot.Id && !string.IsNullOrWhiteSpace(x.UnitName) && !soldNames.Any(name => string.Equals(name, x.UnitName.Trim(), StringComparison.OrdinalIgnoreCase)) && !string.Equals((unitName ?? "").Trim(), x.UnitName.Trim(), StringComparison.OrdinalIgnoreCase)).Sum(x => x.Amount) : 0;
            return (plot.TotalPrice + GeneralExpenses(plot) + unassigned) / Units(plot) + HouseSpecificExpenses(plot, unitName);
        }
        private decimal HouseSaleProfit(Sale sale)
        {
            Plot plot = data.Plots.FirstOrDefault(x => x.Id == sale.PlotId); if (plot == null) return 0;
            return sale.TotalPrice - HouseBreakEven(plot, sale.UnitName);
        }
        private decimal PlotProfit(Plot plot)
        { if (plot == null) return 0; return SoldUnits(plot.Id, null) >= Units(plot) ? ProjectSales(plot) - ProjectTotalInvestment(plot) : data.Sales.Where(x => x.PlotId == plot.Id).Sum(x => HouseSaleProfit(x)); }
        private decimal ProjectInvestorFunding(Plot plot) { return plot == null ? 0 : data.Investors.Where(x => x.PlotId == plot.Id).Sum(x => x.Amount); }
        private void InvestorAllocation(Investor target, out decimal landUsed, out decimal expenseUsed)
        {
            landUsed = 0; expenseUsed = 0; if (target == null) return; Plot p = data.Plots.FirstOrDefault(x => x.Id == target.PlotId); if (p == null) return;
            decimal landRemaining = p.TotalPrice, expenseRemaining = ProjectExpenses(p);
            foreach (Investor current in data.Investors.Where(x => x.PlotId == p.Id).OrderBy(x => x.Date))
            {
                decimal currentLand = Math.Min(Math.Max(0, current.Amount), landRemaining); landRemaining -= currentLand;
                decimal currentExpense = Math.Min(Math.Max(0, current.Amount - currentLand), expenseRemaining); expenseRemaining -= currentExpense;
                if (current.Id == target.Id) { landUsed = currentLand; expenseUsed = currentExpense; return; }
            }
        }
        private decimal InvestorLandUsed(Investor i) { decimal land, expense; InvestorAllocation(i, out land, out expense); return land; }
        private decimal InvestorExpenseUsed(Investor i) { decimal land, expense; InvestorAllocation(i, out land, out expense); return expense; }
        private decimal InvestorUsed(Investor i) { return InvestorLandUsed(i) + InvestorExpenseUsed(i); }
        private decimal InvestorRemaining(Investor i) { return i == null ? 0 : Math.Max(0, i.Amount - InvestorUsed(i)); }
        private decimal InvestorShare(Investor i)
        { Plot p = data.Plots.FirstOrDefault(x => x.Id == i.PlotId); decimal cost = ProjectTotalInvestment(p); return p == null || cost <= 0 ? 0 : InvestorUsed(i) / cost; }
        private decimal InvestorProfit(Investor i) { Plot p = data.Plots.FirstOrDefault(x => x.Id == i.PlotId); return PlotProfit(p) * InvestorShare(i); }
        private string ProfitLoss(decimal value) { return value > 0 ? "PROFIT " + Money(value) : value < 0 ? "LOSS " + Money(Math.Abs(value)) : "BREAK-EVEN " + Money(0); }
        private string ProjectResult(Plot plot) { return plot == null ? "DELETED" : SoldUnits(plot.Id, null) <= 0 ? "PENDING - no house sold" : ProfitLoss(PlotProfit(plot)); }
        private string ProjectStatus(Plot plot)
        { if (plot == null) return "Deleted"; int sold = SoldUnits(plot.Id, null); return sold <= 0 ? "In progress" : sold >= Units(plot) ? "Sold" : "Partially sold"; }
        private decimal ProjectSales(Plot plot) { return plot == null ? 0 : data.Sales.Where(x => x.PlotId == plot.Id).Sum(x => x.TotalPrice); }
        private string PropertyDetails(Plot plot)
        {
            if (plot == null) return "Deleted property";
            List<string> details = data.Sales.Where(x => x.PlotId == plot.Id).OrderBy(x => x.Date).Select(x => (string.IsNullOrWhiteSpace(x.UnitName) ? "House" : x.UnitName) + " (sold " + Money(x.TotalPrice) + ")").ToList();
            int available = Math.Max(0, Units(plot) - SoldUnits(plot.Id, null)); if (available > 0) details.Add(available + " house(s) available");
            return plot.Name + (string.IsNullOrWhiteSpace(plot.Location) ? "" : " / " + plot.Location) + " / " + string.Join(", ", details.ToArray());
        }
        private decimal InvestorTotalByName(Investor investor)
        { return investor == null ? 0 : data.Investors.Where(x => string.Equals((x.Name ?? "").Trim(), (investor.Name ?? "").Trim(), StringComparison.OrdinalIgnoreCase)).Sum(x => x.Amount); }
        private decimal WalletBalance(Wallet w) { return w.OpeningBalance + data.WalletEntries.Where(x => x.WalletId == w.Id && x.EntryType == "Deposit").Sum(x => x.Amount) - data.WalletEntries.Where(x => x.WalletId == w.Id && x.EntryType == "Withdrawal").Sum(x => x.Amount); }
        private string UpsertWalletEntry(string entryId, string walletId, string type, decimal amount, DateTime date, string reference, string notes)
        {
            WalletEntry entry = data.WalletEntries.FirstOrDefault(x => x.Id == entryId);
            if (amount <= 0 || string.IsNullOrEmpty(walletId)) { if (entry != null) data.WalletEntries.Remove(entry); return ""; }
            if (entry == null) { entry = new WalletEntry(); data.WalletEntries.Add(entry); }
            entry.WalletId = walletId; entry.EntryType = type; entry.Amount = amount; entry.Date = date; entry.Reference = reference; entry.Notes = notes; return entry.Id;
        }
        private void RemoveWalletEntry(string entryId) { WalletEntry entry = data.WalletEntries.FirstOrDefault(x => x.Id == entryId); if (entry != null) data.WalletEntries.Remove(entry); }

        private DataView View(string[] columns, IEnumerable<object[]> rows)
        {
            DataTable table = new DataTable(); foreach (string c in columns) table.Columns.Add(c); foreach (object[] row in rows) table.Rows.Add(row); return table.DefaultView;
        }
        private string SelectedId(DataGrid grid)
        { DataRowView row = grid.SelectedItem as DataRowView; return row == null || !row.Row.Table.Columns.Contains("Id") ? null : Convert.ToString(row["Id"]); }
        private void Grid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == "Id") { e.Cancel = true; return; }
            string name = e.PropertyName ?? ""; e.Column.MinWidth = 92;
            if (name.IndexOf("detail", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("notes", StringComparison.OrdinalIgnoreCase) >= 0) e.Column.Width = new DataGridLength(210);
            else if (name.IndexOf("result", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("profit", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("loss", StringComparison.OrdinalIgnoreCase) >= 0) e.Column.Width = new DataGridLength(170);
            else if (name.IndexOf("project", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("property", StringComparison.OrdinalIgnoreCase) >= 0) e.Column.Width = new DataGridLength(145);
            else if (name.IndexOf("status", StringComparison.OrdinalIgnoreCase) >= 0) e.Column.Width = new DataGridLength(125);
            else if (name.IndexOf("date", StringComparison.OrdinalIgnoreCase) >= 0) e.Column.Width = new DataGridLength(110);
            else if (name.IndexOf("%", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("share", StringComparison.OrdinalIgnoreCase) >= 0) e.Column.Width = new DataGridLength(105);
            else e.Column.Width = new DataGridLength(1, DataGridLengthUnitType.Auto);
            DataGridTextColumn textColumn = e.Column as DataGridTextColumn;
            if (textColumn != null)
            {
                Style element = new Style(typeof(TextBlock)); element.Setters.Add(new Setter(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center));
                bool financial = name.IndexOf("price", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("cost", StringComparison.OrdinalIgnoreCase) >= 0 || (name.IndexOf("invest", StringComparison.OrdinalIgnoreCase) >= 0 && !string.Equals(name, "Investor", StringComparison.OrdinalIgnoreCase)) || name.IndexOf("used", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("remaining", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("sales", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("received", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("receivable", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("balance", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("amount", StringComparison.OrdinalIgnoreCase) >= 0;
                if (financial) element.Setters.Add(new Setter(TextBlock.TextAlignmentProperty, TextAlignment.Right));
                if (name.IndexOf("result", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("profit", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("loss", StringComparison.OrdinalIgnoreCase) >= 0) element.Setters.Add(new Setter(TextBlock.FontWeightProperty, FontWeights.SemiBold));
                textColumn.ElementStyle = element;
            }
        }
        private void SelectCombo(ComboBox combo, string id)
        { for (int n = 0; n < combo.Items.Count; n++) { PlotChoice c = combo.Items[n] as PlotChoice; if (c != null && c.Id == id) { combo.SelectedIndex = n; return; } } }
        private List<PlotChoice> PlotChoices(bool all)
        { List<PlotChoice> list = new List<PlotChoice>(); if (all) list.Add(new PlotChoice { Id = "", Name = "All plots" }); list.AddRange(data.Plots.OrderBy(x => x.Name).Select(x => new PlotChoice { Id = x.Id, Name = x.Name })); return list; }
        private List<PlotChoice> WalletChoices() { return data.Wallets.OrderBy(x => x.Name).Select(x => new PlotChoice { Id = x.Id, Name = x.Name }).ToList(); }
        private void SetStatus(string message) { if (AppStatusText != null) AppStatusText.Text = message + "  •  " + DateTime.Now.ToString("hh:mm tt"); }
        private void SaveRefresh(string message)
        { try { store.Save(data); RefreshAll(); SetStatus(message + " — saved successfully"); } catch (Exception ex) { MessageBox.Show("Could not save data:\n" + ex.Message, "Save error", MessageBoxButton.OK, MessageBoxImage.Error); SetStatus("Save failed — check the error message"); } }

        private void RefreshAll()
        {
            refreshing = true; RefreshCombos(); RefreshPlotGrid(); RefreshExpenseGrid(); RefreshSaleGrid(); RefreshInvestorGrid(); RefreshWallets(); RefreshDashboard(); RefreshReport(); RefreshSettings(); refreshing = false;
        }
        private void RefreshCombos()
        {
            string ep = SelectedPlot(ExpensePlotCombo) == null ? null : SelectedPlot(ExpensePlotCombo).Id, sp = SelectedPlot(SalePlotCombo) == null ? null : SelectedPlot(SalePlotCombo).Id, ip = SelectedPlot(InvestorPlotCombo) == null ? null : SelectedPlot(InvestorPlotCombo).Id, bp = SelectedPlot(BuyInvestorProjectCombo) == null ? null : SelectedPlot(BuyInvestorProjectCombo).Id;
            string pw = SelectedWallet(PlotWalletCombo) == null ? null : SelectedWallet(PlotWalletCombo).Id, ew = SelectedWallet(ExpenseWalletCombo) == null ? null : SelectedWallet(ExpenseWalletCombo).Id, sw = SelectedWallet(SaleWalletCombo) == null ? null : SelectedWallet(SaleWalletCombo).Id, iw = SelectedWallet(BuyInvestorWalletCombo) == null ? null : SelectedWallet(BuyInvestorWalletCombo).Id;
            ExpensePlotCombo.ItemsSource = PlotChoices(false); SalePlotCombo.ItemsSource = PlotChoices(false); InvestorPlotCombo.ItemsSource = PlotChoices(false); BuyInvestorProjectCombo.ItemsSource = PlotChoices(false); ExpenseFilterCombo.ItemsSource = PlotChoices(true);
            PlotWalletCombo.ItemsSource = WalletChoices(); ExpenseWalletCombo.ItemsSource = WalletChoices(); SaleWalletCombo.ItemsSource = WalletChoices(); BuyInvestorWalletCombo.ItemsSource = WalletChoices();
            SelectCombo(ExpensePlotCombo, ep); SelectCombo(SalePlotCombo, sp); SelectCombo(InvestorPlotCombo, ip); SelectCombo(BuyInvestorProjectCombo, bp);
            if (ExpensePlotCombo.SelectedIndex < 0 && ExpensePlotCombo.Items.Count > 0) ExpensePlotCombo.SelectedIndex = 0;
            if (SalePlotCombo.SelectedIndex < 0 && SalePlotCombo.Items.Count > 0) SalePlotCombo.SelectedIndex = 0;
            if (InvestorPlotCombo.SelectedIndex < 0 && InvestorPlotCombo.Items.Count > 0) InvestorPlotCombo.SelectedIndex = 0;
            if (BuyInvestorProjectCombo.SelectedIndex < 0 && BuyInvestorProjectCombo.Items.Count > 0) BuyInvestorProjectCombo.SelectedIndex = 0;
            if (ExpenseFilterCombo.SelectedIndex < 0) ExpenseFilterCombo.SelectedIndex = 0;
            SelectCombo(PlotWalletCombo, pw); SelectCombo(ExpenseWalletCombo, ew); SelectCombo(SaleWalletCombo, sw); SelectCombo(BuyInvestorWalletCombo, iw);
            if (PlotWalletCombo.SelectedIndex < 0 && PlotWalletCombo.Items.Count > 0) PlotWalletCombo.SelectedIndex = 0;
            if (ExpenseWalletCombo.SelectedIndex < 0 && ExpenseWalletCombo.Items.Count > 0) ExpenseWalletCombo.SelectedIndex = 0;
            if (SaleWalletCombo.SelectedIndex < 0 && SaleWalletCombo.Items.Count > 0) SaleWalletCombo.SelectedIndex = 0;
            if (BuyInvestorWalletCombo.SelectedIndex < 0 && BuyInvestorWalletCombo.Items.Count > 0) BuyInvestorWalletCombo.SelectedIndex = 0;
        }

        private void RefreshDashboard()
        {
            decimal purchase = data.Plots.Sum(x => x.TotalPrice), expense = data.Expenses.Sum(x => x.Amount), sales = data.Sales.Sum(x => x.TotalPrice);
            KpiPurchase.Text = Money(purchase); KpiExpense.Text = Money(expense); KpiSales.Text = Money(sales); KpiCash.Text = Money(data.Sales.Sum(x => Math.Max(0, x.TotalPrice - x.ReceivedAmount))); KpiInvestment.Text = Money(data.Investors.Sum(x => x.Amount)); KpiWallet.Text = Money(data.Wallets.Sum(x => WalletBalance(x)));
            decimal businessProfit = data.Plots.Sum(x => PlotProfit(x)), soldCost = sales - businessProfit;
            DashboardResultText.Text = data.Sales.Count <= 0 ? "PENDING - no house sold" : ProfitLoss(businessProfit); DashboardResultText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(businessProfit < 0 ? "#FF6B6B" : businessProfit > 0 ? "#40DDB9" : "#FFBF69"));
            DashboardResultDetailText.Text = "Sales " + Money(sales) + "  -  sold-house cost " + Money(soldCost) + "  =  " + Money(businessProfit);
            DashboardGrid.ItemsSource = View(new string[] { "Id", "Project", "Status", "Planned houses", "Sold houses", "Available", "Plot purchase", "Expenses", "Total project cost", "Investor capital", "House sales", "Project result" }, data.Plots.OrderBy(x => x.Name).Select(p => { decimal ex = ProjectExpenses(p), sale = ProjectSales(p); int sold = SoldUnits(p.Id, null); return new object[] { p.Id, p.Name, ProjectStatus(p), Units(p), sold, Math.Max(0, Units(p) - sold), Money(p.TotalPrice), Money(ex), Money(ProjectTotalInvestment(p)), Money(ProjectInvestorFunding(p)), Money(sale), ProjectResult(p) }; }));
            InvestorDashboardGrid.ItemsSource = View(new string[] { "Investor", "Project / property", "Invested", "Investment %", "Land used", "Expense used", "Total used", "Remaining", "Status", "Selling price", "Investor result", "Total return" }, data.Investors.OrderBy(x => x.Name).ThenBy(x => PlotName(x.PlotId)).Select(i => { Plot p = data.Plots.FirstOrDefault(x => x.Id == i.PlotId); decimal profit = InvestorProfit(i); return new object[] { i.Name, PlotName(i.PlotId), Money(i.Amount), (InvestorShare(i) * 100).ToString("0.##") + "%", Money(InvestorLandUsed(i)), Money(InvestorExpenseUsed(i)), Money(InvestorUsed(i)), Money(InvestorRemaining(i)), ProjectStatus(p), Money(ProjectSales(p)), data.Sales.Any(x => x.PlotId == i.PlotId) ? ProfitLoss(profit) : "PENDING", Money(i.Amount + profit) }; }));
        }

        private void PlotTotal_Changed(object sender, TextChangedEventArgs e) { if (PlotTotalBox != null) PlotTotalBox.Text = Money(Number(PlotMarlaBox.Text) * Number(PlotRateBox.Text)); }
        private void SavePlot_Click(object sender, RoutedEventArgs e)
        {
            decimal marla = Number(PlotMarlaBox.Text), rate = Number(PlotRateBox.Text), paid = Number(PlotPaidBox.Text); int units = (int)Number(PlotUnitsBox.Text); Wallet wallet = SelectedWallet(PlotWalletCombo);
            if (string.IsNullOrWhiteSpace(PlotNameBox.Text) || marla <= 0 || rate <= 0 || units <= 0) { MessageBox.Show("Enter project name, land marla, rate and planned houses."); return; }
            if (paid > 0 && wallet == null) { MessageBox.Show("Select the wallet used for purchase payment."); return; }
            if (paid > marla * rate) { MessageBox.Show("Paid amount cannot exceed the total land purchase price."); return; }
            Plot p = data.Plots.FirstOrDefault(x => x.Id == editingPlotId); if (p == null) { p = new Plot(); data.Plots.Add(p); }
            if (units < SoldUnits(p.Id, null)) { MessageBox.Show("Planned houses cannot be below houses already sold."); return; }
            p.Name = PlotNameBox.Text.Trim(); p.Location = PlotLocationBox.Text.Trim(); p.PurchaseDate = Date(PlotDatePicker); p.TotalMarla = marla; p.RatePerMarla = rate; p.TotalPrice = marla * rate; p.PlannedUnits = units; p.Seller = PlotSellerBox.Text.Trim(); p.Notes = PlotNotesBox.Text.Trim(); p.WalletId = wallet == null ? "" : wallet.Id; p.PaidAmount = paid;
            p.WalletEntryId = UpsertWalletEntry(p.WalletEntryId, p.WalletId, "Withdrawal", paid, p.PurchaseDate, "Land purchase: " + p.Name, p.Location);
            editingPlotId = p.Id; SaveRefresh("Project purchase saved. You can now add its investor below."); SelectCombo(BuyInvestorProjectCombo, p.Id); UpdateBuyInvestorCalc();
        }
        private void ClearPlot_Click(object sender, RoutedEventArgs e) { ClearPlot(); }
        private void ClearPlot() { editingPlotId = null; PlotNameBox.Clear(); PlotLocationBox.Clear(); PlotDatePicker.SelectedDate = DateTime.Today; PlotMarlaBox.Clear(); PlotRateBox.Clear(); PlotUnitsBox.Text = "1"; PlotSellerBox.Clear(); PlotPaidBox.Clear(); PlotNotesBox.Clear(); PlotGrid.SelectedItem = null; ClearBuyInvestor(); }
        private void DeletePlot_Click(object sender, RoutedEventArgs e)
        { Plot p = data.Plots.FirstOrDefault(x => x.Id == editingPlotId); if (p == null) { MessageBox.Show("Select a project first."); return; } if (MessageBox.Show("Delete project and all linked expenses, house sales and investors?", "Confirm delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return; RemoveWalletEntry(p.WalletEntryId); foreach (Expense x in data.Expenses.Where(x => x.PlotId == p.Id).ToList()) RemoveWalletEntry(x.WalletEntryId); foreach (Sale x in data.Sales.Where(x => x.PlotId == p.Id).ToList()) RemoveWalletEntry(x.WalletEntryId); foreach (Investor x in data.Investors.Where(x => x.PlotId == p.Id).ToList()) RemoveWalletEntry(x.WalletEntryId); data.Expenses.RemoveAll(x => x.PlotId == p.Id); data.Sales.RemoveAll(x => x.PlotId == p.Id); data.Investors.RemoveAll(x => x.PlotId == p.Id); data.Plots.Remove(p); ClearPlot(); SaveRefresh("Project deleted."); }
        private void RefreshPlotGrid() { PlotGrid.ItemsSource = View(new string[] { "Id", "Project", "Location", "Date", "Land marla", "Total purchase", "Planned houses", "Sold", "Available", "Paid", "Wallet" }, data.Plots.OrderByDescending(x => x.PurchaseDate).Select(p => { Wallet w = data.Wallets.FirstOrDefault(x => x.Id == p.WalletId); int sold = SoldUnits(p.Id, null); return new object[] { p.Id, p.Name, p.Location, p.PurchaseDate.ToString("dd-MMM-yyyy"), Num(p.TotalMarla), Money(p.TotalPrice), Units(p), sold, Math.Max(0, Units(p) - sold), Money(p.PaidAmount), w == null ? "—" : w.Name }; })); }
        private void PlotGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        { if (refreshing) return; Plot p = data.Plots.FirstOrDefault(x => x.Id == SelectedId(PlotGrid)); if (p == null) return; editingPlotId = p.Id; PlotNameBox.Text = p.Name; PlotLocationBox.Text = p.Location; PlotDatePicker.SelectedDate = p.PurchaseDate; PlotMarlaBox.Text = Num(p.TotalMarla); PlotRateBox.Text = Num(p.RatePerMarla); PlotUnitsBox.Text = Units(p).ToString(); PlotSellerBox.Text = p.Seller; PlotPaidBox.Text = Num(p.PaidAmount); SelectCombo(PlotWalletCombo, p.WalletId); PlotNotesBox.Text = p.Notes; ClearBuyInvestor(); SelectCombo(BuyInvestorProjectCombo, p.Id); UpdateBuyInvestorCalc(); }

        private void ExpenseTotal_Changed(object sender, TextChangedEventArgs e) { if (ExpenseTotalBox != null) ExpenseTotalBox.Text = Money(Number(ExpenseQtyBox.Text) * Number(ExpenseRateBox.Text)); }
        private void SaveExpense_Click(object sender, RoutedEventArgs e)
        { Plot p = SelectedPlot(ExpensePlotCombo); Wallet wallet = SelectedWallet(ExpenseWalletCombo); decimal qty = Number(ExpenseQtyBox.Text), rate = Number(ExpenseRateBox.Text); if (p == null || wallet == null || string.IsNullOrWhiteSpace(ExpenseMaterialBox.Text) || qty <= 0 || rate <= 0) { MessageBox.Show("Select project and payment wallet, then enter material, quantity and rate."); return; } Expense item = data.Expenses.FirstOrDefault(x => x.Id == editingExpenseId); if (item == null) { item = new Expense(); data.Expenses.Add(item); } item.PlotId = p.Id; item.Date = Date(ExpenseDatePicker); item.Category = "Material"; item.Material = ExpenseMaterialBox.Text.Trim(); item.UnitName = ExpenseHouseBox.Text.Trim(); item.Unit = Convert.ToString(ExpenseUnitCombo.SelectedItem); item.Quantity = qty; item.Rate = rate; item.Amount = qty * rate; item.Description = ExpenseDetailBox.Text.Trim(); item.WalletId = wallet.Id; item.WalletEntryId = UpsertWalletEntry(item.WalletEntryId, wallet.Id, "Withdrawal", item.Amount, item.Date, "Construction: " + item.Material, p.Name + (string.IsNullOrEmpty(item.UnitName) ? "" : " / " + item.UnitName)); ClearExpense(); SaveRefresh("Expense saved and posted to wallet."); }
        private void ClearExpense_Click(object sender, RoutedEventArgs e) { ClearExpense(); }
        private void ClearExpense() { editingExpenseId = null; ExpenseDatePicker.SelectedDate = DateTime.Today; ExpenseMaterialBox.Clear(); ExpenseHouseBox.Clear(); ExpenseUnitCombo.SelectedIndex = 0; ExpenseQtyBox.Clear(); ExpenseRateBox.Clear(); ExpenseDetailBox.Clear(); ExpenseGrid.SelectedItem = null; }
        private void DeleteExpense_Click(object sender, RoutedEventArgs e) { Expense item = data.Expenses.FirstOrDefault(x => x.Id == editingExpenseId); if (item == null) { MessageBox.Show("Select an expense first."); return; } if (MessageBox.Show("Delete selected expense and wallet entry?", "Confirm delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return; RemoveWalletEntry(item.WalletEntryId); data.Expenses.Remove(item); ClearExpense(); SaveRefresh("Expense deleted."); }
        private void ExpenseFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) { if (!refreshing) RefreshExpenseGrid(); }
        private void RefreshExpenseGrid()
        { string filter = ""; PlotChoice c = ExpenseFilterCombo.SelectedItem as PlotChoice; if (c != null) filter = c.Id; IEnumerable<Expense> list = data.Expenses; if (!string.IsNullOrEmpty(filter)) list = list.Where(x => x.PlotId == filter); ExpenseGrid.ItemsSource = View(new string[] { "Id", "Project", "House / unit", "Date", "Material / Expense", "Unit", "Quantity", "Rate", "Total", "Wallet", "Detail" }, list.OrderByDescending(x => x.Date).Select(i => { Wallet w = data.Wallets.FirstOrDefault(x => x.Id == i.WalletId); return new object[] { i.Id, PlotName(i.PlotId), string.IsNullOrEmpty(i.UnitName) ? "General" : i.UnitName, i.Date.ToString("dd-MMM-yyyy"), string.IsNullOrEmpty(i.Material) ? i.Category : i.Material, i.Unit, Num(i.Quantity <= 0 ? 1 : i.Quantity), Money(i.Rate <= 0 ? i.Amount : i.Rate), Money(i.Amount), w == null ? "—" : w.Name, i.Description }; })); }
        private void ExpenseGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        { if (refreshing) return; Expense i = data.Expenses.FirstOrDefault(x => x.Id == SelectedId(ExpenseGrid)); if (i == null) return; editingExpenseId = i.Id; SelectCombo(ExpensePlotCombo, i.PlotId); SelectCombo(ExpenseWalletCombo, i.WalletId); ExpenseDatePicker.SelectedDate = i.Date; ExpenseMaterialBox.Text = string.IsNullOrEmpty(i.Material) ? i.Category : i.Material; ExpenseHouseBox.Text = i.UnitName; ExpenseUnitCombo.SelectedItem = string.IsNullOrEmpty(i.Unit) ? "Other" : i.Unit; ExpenseQtyBox.Text = Num(i.Quantity <= 0 ? 1 : i.Quantity); ExpenseRateBox.Text = Num(i.Rate <= 0 ? i.Amount : i.Rate); ExpenseDetailBox.Text = i.Description; }

        private void HouseSaleTotal_Changed(object sender, TextChangedEventArgs e) { if (SaleReceivableBox != null) SaleReceivableBox.Text = Money(Math.Max(0, Number(SalePriceBox.Text) - Number(SaleReceivedBox.Text))); UpdateHouseSaleCostSummary(); }
        private void SalePlot_SelectionChanged(object sender, SelectionChangedEventArgs e) { UpdateSaleAvailable(); UpdateHouseSaleCostSummary(); }
        private void UpdateSaleAvailable() { if (SaleAvailableText == null) return; Plot p = SelectedPlot(SalePlotCombo); SaleAvailableText.Text = p == null ? "Houses available: —" : "Houses available: " + Math.Max(0, Units(p) - SoldUnits(p.Id, editingSaleId)) + " of " + Units(p); }
        private void UpdateHouseSaleCostSummary()
        {
            if (SaleProjectInvestmentText == null || SaleBreakEvenText == null || SaleProfitStatusText == null) return;
            Plot p = SelectedPlot(SalePlotCombo);
            if (p == null)
            {
                SaleProjectInvestmentText.Text = "Total project investment: select a project";
                SaleBreakEvenText.Text = "Minimum no-loss price: PKR 0.00";
                SaleCostDetailText.Text = "Land share + general expenses + house-specific expenses";
                SaleProfitStatusText.Text = "Enter sale price to calculate profit or loss.";
                SaleProfitStatusText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B5C2BE")); return;
            }
            string unit = SaleUnitBox == null ? "" : SaleUnitBox.Text.Trim();
            decimal landShare = p.TotalPrice / Units(p), generalShare = GeneralExpenses(p) / Units(p), specific = HouseSpecificExpenses(p, unit), minimum = HouseBreakEven(p, unit), otherProjectShare = Math.Max(0, minimum - landShare - generalShare - specific), price = Number(SalePriceBox.Text);
            SaleProjectInvestmentText.Text = "Total project investment: " + Money(ProjectTotalInvestment(p));
            SaleBreakEvenText.Text = "Minimum no-loss price for this house: " + Money(minimum);
            SaleCostDetailText.Text = "Land " + Money(landShare) + "  +  general expenses " + Money(generalShare) + "  +  house expenses " + Money(specific) + (otherProjectShare > 0 ? "  +  other allocated project expenses " + Money(otherProjectShare) : "");
            if (price <= 0) { SaleProfitStatusText.Text = "Enter sale price to calculate profit or loss."; SaleProfitStatusText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B5C2BE")); }
            else if (price < minimum) { SaleProfitStatusText.Text = "LOSS " + Money(minimum - price) + " - sale price is below minimum cost"; SaleProfitStatusText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF6B6B")); }
            else if (price == minimum) { SaleProfitStatusText.Text = "NO PROFIT / NO LOSS - price exactly covers cost"; SaleProfitStatusText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFBF69")); }
            else { SaleProfitStatusText.Text = "ESTIMATED PROFIT " + Money(price - minimum); SaleProfitStatusText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#40DDB9")); }
        }
        private void SaveSale_Click(object sender, RoutedEventArgs e)
        {
            Plot p = SelectedPlot(SalePlotCombo); Wallet wallet = SelectedWallet(SaleWalletCombo); decimal price = Number(SalePriceBox.Text), received = Number(SaleReceivedBox.Text); string unit = SaleUnitBox.Text.Trim();
            if (p == null || string.IsNullOrWhiteSpace(unit) || price <= 0) { MessageBox.Show("Select project and enter house/unit name and sale price."); return; }
            if (received > price) { MessageBox.Show("Received amount cannot exceed sale price."); return; }
            if (received > 0 && wallet == null) { MessageBox.Show("Select the wallet receiving this payment."); return; }
            if (SoldUnits(p.Id, editingSaleId) >= Units(p)) { MessageBox.Show("All planned houses in this project are already sold."); return; }
            if (data.Sales.Any(x => x.PlotId == p.Id && x.Id != editingSaleId && string.Equals((x.UnitName ?? "").Trim(), unit, StringComparison.OrdinalIgnoreCase))) { MessageBox.Show("This house/unit name is already sold in the selected project."); return; }
            decimal minimum = HouseBreakEven(p, unit);
            if (price < minimum && MessageBox.Show("This house is being sold below its calculated cost.\n\nMinimum no-loss price: " + Money(minimum) + "\nEntered sale price: " + Money(price) + "\nEstimated loss: " + Money(minimum - price) + "\n\nSave this loss-making sale anyway?", "Loss warning", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            Sale i = data.Sales.FirstOrDefault(x => x.Id == editingSaleId); if (i == null) { i = new Sale(); data.Sales.Add(i); }
            i.PlotId = p.Id; i.UnitName = unit; i.Date = Date(SaleDatePicker); i.Buyer = SaleBuyerBox.Text.Trim(); i.MarlaSold = 0; i.RatePerMarla = 0; i.TotalPrice = price; i.ReceivedAmount = received; i.WalletId = wallet == null ? "" : wallet.Id; i.Notes = SaleNotesBox.Text.Trim();
            i.WalletEntryId = UpsertWalletEntry(i.WalletEntryId, i.WalletId, "Deposit", received, i.Date, "House sale receipt: " + unit, p.Name + " / " + i.Buyer); ClearSale(); SaveRefresh("House sale saved and receipt posted to wallet.");
        }
        private void ClearSale_Click(object sender, RoutedEventArgs e) { ClearSale(); }
        private void ClearSale() { editingSaleId = null; SaleDatePicker.SelectedDate = DateTime.Today; SaleUnitBox.Clear(); SaleBuyerBox.Clear(); SalePriceBox.Clear(); SaleReceivedBox.Clear(); SaleNotesBox.Clear(); SaleGrid.SelectedItem = null; UpdateSaleAvailable(); UpdateHouseSaleCostSummary(); }
        private void DeleteSale_Click(object sender, RoutedEventArgs e) { Sale i = data.Sales.FirstOrDefault(x => x.Id == editingSaleId); if (i == null) { MessageBox.Show("Select a house sale first."); return; } if (MessageBox.Show("Delete selected house sale and wallet receipt?", "Confirm delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return; RemoveWalletEntry(i.WalletEntryId); data.Sales.Remove(i); ClearSale(); SaveRefresh("House sale deleted."); }
        private void RefreshSaleGrid() { SaleGrid.ItemsSource = View(new string[] { "Id", "Project", "House / unit", "Date", "Buyer", "Minimum no-loss", "Sale price", "Received", "Receivable", "Wallet", "Profit / loss", "Notes" }, data.Sales.OrderByDescending(x => x.Date).Select(i => { Wallet w = data.Wallets.FirstOrDefault(x => x.Id == i.WalletId); Plot p = data.Plots.FirstOrDefault(x => x.Id == i.PlotId); return new object[] { i.Id, PlotName(i.PlotId), string.IsNullOrEmpty(i.UnitName) ? "Legacy sale" : i.UnitName, i.Date.ToString("dd-MMM-yyyy"), i.Buyer, Money(HouseBreakEven(p, i.UnitName)), Money(i.TotalPrice), Money(i.ReceivedAmount), Money(Math.Max(0, i.TotalPrice - i.ReceivedAmount)), w == null ? "—" : w.Name, ProfitLoss(HouseSaleProfit(i)), i.Notes }; })); }
        private void SaleGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) { if (refreshing) return; Sale i = data.Sales.FirstOrDefault(x => x.Id == SelectedId(SaleGrid)); if (i == null) return; editingSaleId = i.Id; SelectCombo(SalePlotCombo, i.PlotId); SelectCombo(SaleWalletCombo, i.WalletId); SaleDatePicker.SelectedDate = i.Date; SaleUnitBox.Text = string.IsNullOrEmpty(i.UnitName) ? "Legacy sale" : i.UnitName; SaleBuyerBox.Text = i.Buyer; SalePriceBox.Text = Num(i.TotalPrice); SaleReceivedBox.Text = Num(i.ReceivedAmount); SaleNotesBox.Text = i.Notes; UpdateSaleAvailable(); }

        private void BuyInvestorCalc_Changed(object sender, TextChangedEventArgs e) { UpdateBuyInvestorCalc(); }
        private void BuyInvestorProject_SelectionChanged(object sender, SelectionChangedEventArgs e) { if (!refreshing) UpdateBuyInvestorCalc(); }
        private void UpdateBuyInvestorCalc()
        {
            if (BuyInvestorShareText == null) return; Plot p = SelectedPlot(BuyInvestorProjectCombo); decimal amount = Number(BuyInvestorAmountBox.Text);
            decimal cost = ProjectTotalInvestment(p), landUsed = 0, expenseUsed = 0;
            Investor existing = data.Investors.FirstOrDefault(x => x.Id == editingBuyInvestorId);
            if (p != null && amount > 0 && existing != null)
            {
                string oldPlot = existing.PlotId; decimal oldAmount = existing.Amount; DateTime oldDate = existing.Date; existing.PlotId = p.Id; existing.Amount = amount; existing.Date = Date(BuyInvestorDatePicker); InvestorAllocation(existing, out landUsed, out expenseUsed); existing.PlotId = oldPlot; existing.Amount = oldAmount; existing.Date = oldDate;
            }
            else if (p != null && amount > 0)
            {
                decimal earlierFunding = data.Investors.Where(x => x.PlotId == p.Id).Sum(x => x.Amount), landAvailable = Math.Max(0, p.TotalPrice - Math.Min(p.TotalPrice, earlierFunding));
                decimal earlierExpenseFunding = Math.Max(0, earlierFunding - p.TotalPrice), expenseAvailable = Math.Max(0, ProjectExpenses(p) - earlierExpenseFunding);
                landUsed = Math.Min(amount, landAvailable); expenseUsed = Math.Min(Math.Max(0, amount - landUsed), expenseAvailable);
            }
            decimal used = landUsed + expenseUsed, share = cost <= 0 ? 0 : used / cost;
            BuyInvestorShareText.Text = "Project share from used investment: " + (share * 100).ToString("0.##") + "%";
            BuyInvestorUseText.Text = "Used: land " + Money(landUsed) + " + expenses " + Money(expenseUsed) + " = " + Money(used);
            BuyInvestorRemainingText.Text = "Remaining investment: " + Money(Math.Max(0, amount - used));
            BuyInvestorProfitText.Text = p == null || !data.Sales.Any(x => x.PlotId == p.Id) ? "Investor result: PENDING - no house sold" : "Investor result: " + ProfitLoss(PlotProfit(p) * share);
        }
        private void SaveBuyInvestor_Click(object sender, RoutedEventArgs e)
        {
            Plot p = SelectedPlot(BuyInvestorProjectCombo); Wallet wallet = SelectedWallet(BuyInvestorWalletCombo); decimal amount = Number(BuyInvestorAmountBox.Text);
            if (p == null) { MessageBox.Show("Select the investment project."); return; }
            if (string.IsNullOrWhiteSpace(BuyInvestorNameBox.Text) || amount <= 0) { MessageBox.Show("Enter investor name and investment amount."); return; }
            if (wallet == null) { wallet = data.Wallets.FirstOrDefault(x => string.Equals(x.Name, "Investor Capital", StringComparison.OrdinalIgnoreCase)); if (wallet == null) { wallet = new Wallet { Name = "Investor Capital", Type = "Cash" }; data.Wallets.Add(wallet); } }
            Investor duplicate = data.Investors.FirstOrDefault(x => x.PlotId == p.Id && x.Id != editingBuyInvestorId && string.Equals((x.Name ?? "").Trim(), BuyInvestorNameBox.Text.Trim(), StringComparison.OrdinalIgnoreCase));
            if (duplicate != null) { MessageBox.Show("This investor is already linked to this project. Select the existing investor row to update the saved investment instead of creating a duplicate."); return; }
            Investor i = data.Investors.FirstOrDefault(x => x.Id == editingBuyInvestorId); if (i == null) { i = new Investor(); data.Investors.Add(i); }
            i.PlotId = p.Id; i.Name = BuyInvestorNameBox.Text.Trim(); i.Phone = BuyInvestorPhoneBox.Text.Trim(); i.Notes = BuyInvestorNotesBox.Text.Trim(); i.Date = Date(BuyInvestorDatePicker); i.Amount = amount; i.WalletId = wallet.Id;
            i.WalletEntryId = UpsertWalletEntry(i.WalletEntryId, wallet.Id, "Deposit", amount, i.Date, "Investor capital: " + i.Name, p.Name);
            ClearBuyInvestor(); SaveRefresh("Investor investment saved. It is now allocated automatically across plot purchase and project expenses.");
        }
        private void ClearBuyInvestor_Click(object sender, RoutedEventArgs e) { ClearBuyInvestor(); }
        private void ClearBuyInvestor() { editingBuyInvestorId = null; BuyInvestorNameBox.Clear(); BuyInvestorPhoneBox.Clear(); BuyInvestorNotesBox.Clear(); BuyInvestorDatePicker.SelectedDate = DateTime.Today; BuyInvestorAmountBox.Clear(); PurchaseInvestorGrid.SelectedItem = null; UpdateBuyInvestorCalc(); }
        private void DeleteBuyInvestor_Click(object sender, RoutedEventArgs e)
        { Investor i = data.Investors.FirstOrDefault(x => x.Id == editingBuyInvestorId); if (i == null) { MessageBox.Show("Select an investor from the project investor table."); return; } if (MessageBox.Show("Delete investor and its wallet receipt?", "Confirm delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return; RemoveWalletEntry(i.WalletEntryId); data.Investors.Remove(i); ClearBuyInvestor(); SaveRefresh("Investor deleted."); }
        private void PurchaseInvestorGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        { if (refreshing) return; Investor i = data.Investors.FirstOrDefault(x => x.Id == SelectedId(PurchaseInvestorGrid)); if (i == null) return; editingBuyInvestorId = i.Id; editingPlotId = i.PlotId; SelectCombo(BuyInvestorProjectCombo, i.PlotId); Plot p = data.Plots.FirstOrDefault(x => x.Id == i.PlotId); if (p != null) { PlotNameBox.Text = p.Name; PlotLocationBox.Text = p.Location; PlotDatePicker.SelectedDate = p.PurchaseDate; PlotMarlaBox.Text = Num(p.TotalMarla); PlotRateBox.Text = Num(p.RatePerMarla); PlotUnitsBox.Text = Units(p).ToString(); PlotSellerBox.Text = p.Seller; PlotPaidBox.Text = Num(p.PaidAmount); SelectCombo(PlotWalletCombo, p.WalletId); PlotNotesBox.Text = p.Notes; } BuyInvestorNameBox.Text = i.Name; BuyInvestorPhoneBox.Text = i.Phone; BuyInvestorNotesBox.Text = i.Notes; BuyInvestorDatePicker.SelectedDate = i.Date; BuyInvestorAmountBox.Text = Num(i.Amount); SelectCombo(BuyInvestorWalletCombo, i.WalletId); UpdateBuyInvestorCalc(); }

        private void InvestorCalc_Changed(object sender, EventArgs e) { UpdateInvestorCalc(); }
        private void UpdateInvestorCalc() { if (InvestorShareText == null) return; Plot p = SelectedPlot(InvestorPlotCombo); decimal amount = Number(InvestorAmountBox.Text), share = p == null || p.TotalPrice <= 0 ? 0 : amount / p.TotalPrice; InvestorShareText.Text = "Ownership: " + (share * 100).ToString("0.##") + "%"; InvestorProfitText.Text = "Realized profit: " + Money(PlotProfit(p) * share); }
        private void SaveInvestor_Click(object sender, RoutedEventArgs e) { MessageBox.Show("Investors are now managed inside Purchase & Investors."); }
        private void ClearInvestor_Click(object sender, RoutedEventArgs e) { ClearInvestor(); }
        private void ClearInvestor() { editingInvestorId = null; InvestorNameBox.Clear(); InvestorPhoneBox.Clear(); InvestorDatePicker.SelectedDate = DateTime.Today; InvestorAmountBox.Clear(); InvestorNotesBox.Clear(); InvestorGrid.SelectedItem = null; UpdateInvestorCalc(); }
        private void DeleteInvestor_Click(object sender, RoutedEventArgs e) { Investor i = data.Investors.FirstOrDefault(x => x.Id == editingInvestorId); if (i == null) { MessageBox.Show("Select an investor first."); return; } if (MessageBox.Show("Delete investor record?", "Confirm delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return; data.Investors.Remove(i); ClearInvestor(); SaveRefresh("Investor deleted."); }
        private void InvestorSearch_Changed(object sender, TextChangedEventArgs e) { if (!refreshing && data != null) RefreshInvestorGrid(); }
        private void RefreshInvestorGrid()
        {
            string search = InvestorSearchBox == null ? "" : InvestorSearchBox.Text.Trim();
            List<Investor> all = data.Investors.OrderBy(x => x.Name).ThenByDescending(x => x.Date).ToList();
            List<Investor> filtered = string.IsNullOrWhiteSpace(search) ? all : all.Where(i => (i.Name ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 || (i.Phone ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 || PlotName(i.PlotId).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            List<Plot> linkedProjects = string.IsNullOrWhiteSpace(search) ? data.Plots.OrderBy(p => p.Name).ToList() : filtered.Select(i => data.Plots.FirstOrDefault(p => p.Id == i.PlotId)).Where(p => p != null).GroupBy(p => p.Id).Select(g => g.First()).OrderBy(p => p.Name).ToList();
            InvestorProjectGrid.ItemsSource = View(new string[] { "Project / property", "Status", "Plot purchase", "Expenses", "Total project cost", "Investor capital", "Investor funding %", "Capital used", "Capital remaining", "House sales", "Project profit / loss" }, linkedProjects.Select(p => { decimal cost = ProjectTotalInvestment(p), used = data.Investors.Where(i => i.PlotId == p.Id).Sum(i => InvestorUsed(i)); return new object[] { p.Name, ProjectStatus(p), Money(p.TotalPrice), Money(ProjectExpenses(p)), Money(cost), Money(ProjectInvestorFunding(p)), (cost <= 0 ? 0 : used / cost * 100).ToString("0.##") + "%", Money(used), Money(data.Investors.Where(i => i.PlotId == p.Id).Sum(i => InvestorRemaining(i))), Money(ProjectSales(p)), ProjectResult(p) }; }));

            InvestorGrid.ItemsSource = View(new string[] { "Id", "Investor", "Phone", "Details / notes", "Investment date", "Project / property", "Invested", "Investment %", "Project status", "Project cost", "House sales", "Project result", "Land used", "Expense used", "Total used", "Remaining", "Investor result", "Total return", "Wallet" }, filtered.Select(i =>
            {
                Plot p = data.Plots.FirstOrDefault(x => x.Id == i.PlotId); Wallet w = data.Wallets.FirstOrDefault(x => x.Id == i.WalletId); decimal profit = InvestorProfit(i); int sold = p == null ? 0 : SoldUnits(p.Id, null);
                return new object[] { i.Id, i.Name, i.Phone, i.Notes, i.Date.ToString("dd-MMM-yyyy"), PlotName(i.PlotId), Money(i.Amount), (InvestorShare(i) * 100).ToString("0.##") + "%", ProjectStatus(p) + " / " + sold + " of " + Units(p) + " sold", Money(ProjectTotalInvestment(p)), Money(ProjectSales(p)), ProjectResult(p), Money(InvestorLandUsed(i)), Money(InvestorExpenseUsed(i)), Money(InvestorUsed(i)), Money(InvestorRemaining(i)), data.Sales.Any(x => x.PlotId == i.PlotId) ? ProfitLoss(profit) : "PENDING", Money(i.Amount + profit), w == null ? "—" : w.Name };
            }));

            List<object[]> history = new List<object[]>();
            foreach (Investor i in filtered)
            {
                Plot p = data.Plots.FirstOrDefault(x => x.Id == i.PlotId); decimal share = InvestorShare(i);
                history.Add(new object[] { i.Date.ToString("dd-MMM-yyyy"), i.Name, i.Phone, PlotName(i.PlotId), "Investment received / capital allocated", "—", Money(i.Amount), Money(InvestorLandUsed(i)), Money(InvestorExpenseUsed(i)), Money(InvestorRemaining(i)), "—", Money(0), ProjectStatus(p) });
                foreach (Sale sale in data.Sales.Where(x => x.PlotId == i.PlotId).OrderBy(x => x.Date))
                    history.Add(new object[] { sale.Date.ToString("dd-MMM-yyyy"), i.Name, i.Phone, PlotName(i.PlotId), "House sold / result updated", string.IsNullOrWhiteSpace(sale.UnitName) ? "House" : sale.UnitName, "—", Money(InvestorLandUsed(i)), Money(InvestorExpenseUsed(i)), Money(InvestorRemaining(i)), Money(sale.TotalPrice), ProfitLoss(HouseSaleProfit(sale) * share), ProjectStatus(p) });
            }
            InvestorHistoryGrid.ItemsSource = View(new string[] { "Date", "Investor", "Phone", "Project / property", "Event", "House / unit", "Investment", "Land used", "Expense used", "Remaining", "Sale price", "Investor profit", "Current status" }, history.OrderByDescending(x => DateTime.Parse(Convert.ToString(x[0]), CultureInfo.CurrentCulture)));

            decimal invested = filtered.Sum(x => x.Amount), usedCapital = filtered.Sum(x => InvestorUsed(x)), profitTotal = filtered.Sum(x => InvestorProfit(x)), projectCost = linkedProjects.Sum(x => ProjectTotalInvestment(x)), projectProfit = linkedProjects.Sum(x => PlotProfit(x)); bool anySale = linkedProjects.Any(p => data.Sales.Any(s => s.PlotId == p.Id));
            InvestorPanelInvested.Text = Money(invested); InvestorPanelShare.Text = (projectCost <= 0 ? 0 : usedCapital / projectCost * 100).ToString("0.##") + "%"; InvestorPanelProjectCost.Text = Money(projectCost); InvestorPanelProjectProfit.Text = anySale ? ProfitLoss(projectProfit) : "PENDING"; InvestorPanelProfit.Text = anySale ? ProfitLoss(profitTotal) : "PENDING";
            InvestorPanelProjectProfit.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(projectProfit < 0 ? "#FF6B6B" : projectProfit > 0 ? "#40DDB9" : "#FFBF69")); InvestorPanelProfit.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(profitTotal < 0 ? "#FF6B6B" : profitTotal > 0 ? "#40DDB9" : "#FFBF69"));
            InvestorPanelResultText.Text = (string.IsNullOrWhiteSpace(search) ? filtered.Count + " linked investment record(s)" : filtered.Count + " result(s) for '" + search + "'") + " / " + linkedProjects.Count + " project(s)";

            PurchaseInvestorGrid.ItemsSource = View(new string[] { "Id", "Project", "Investor", "Invested", "Investment %", "Land used", "Expense used", "Total used", "Remaining", "Project status", "Project result", "Investor result", "Total return", "Wallet" }, all.Select(i => { Plot p = data.Plots.FirstOrDefault(x => x.Id == i.PlotId); Wallet w = data.Wallets.FirstOrDefault(x => x.Id == i.WalletId); decimal profit = InvestorProfit(i); bool sold = data.Sales.Any(x => x.PlotId == i.PlotId); return new object[] { i.Id, PlotName(i.PlotId), i.Name, Money(i.Amount), (InvestorShare(i) * 100).ToString("0.##") + "%", Money(InvestorLandUsed(i)), Money(InvestorExpenseUsed(i)), Money(InvestorUsed(i)), Money(InvestorRemaining(i)), ProjectStatus(p), ProjectResult(p), sold ? ProfitLoss(profit) : "PENDING", Money(i.Amount + profit), w == null ? "—" : w.Name }; }));
            UpdateBuyInvestorCalc();
        }
        private void InvestorGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) { if (refreshing) return; Investor i = data.Investors.FirstOrDefault(x => x.Id == SelectedId(InvestorGrid)); if (i == null) return; editingInvestorId = i.Id; SelectCombo(InvestorPlotCombo, i.PlotId); InvestorNameBox.Text = i.Name; InvestorPhoneBox.Text = i.Phone; InvestorDatePicker.SelectedDate = i.Date; InvestorAmountBox.Text = Num(i.Amount); InvestorNotesBox.Text = i.Notes; UpdateInvestorCalc(); }

        private void SaveWallet_Click(object sender, RoutedEventArgs e) { if (string.IsNullOrWhiteSpace(WalletNameBox.Text)) { MessageBox.Show("Enter wallet name."); return; } data.Wallets.Add(new Wallet { Name = WalletNameBox.Text.Trim(), Type = Convert.ToString(WalletTypeCombo.SelectedItem), OpeningBalance = Number(WalletOpeningBox.Text) }); WalletNameBox.Clear(); WalletOpeningBox.Clear(); SaveRefresh("Wallet created."); }
        private void SaveEntry_Click(object sender, RoutedEventArgs e) { Wallet w = SelectedWallet(EntryWalletCombo); decimal amount = Number(EntryAmountBox.Text); if (w == null || amount <= 0) { MessageBox.Show("Select wallet and enter amount."); return; } data.WalletEntries.Add(new WalletEntry { WalletId = w.Id, Date = Date(EntryDatePicker), EntryType = Convert.ToString(EntryTypeCombo.SelectedItem), Amount = amount, Reference = EntryReferenceBox.Text.Trim() }); EntryAmountBox.Clear(); EntryReferenceBox.Clear(); SaveRefresh("Wallet entry saved."); }
        private void DeleteWallet_Click(object sender, RoutedEventArgs e) { Wallet w = data.Wallets.FirstOrDefault(x => x.Id == SelectedId(WalletGrid)); if (w == null) { MessageBox.Show("Select a wallet first."); return; } bool linked = data.Plots.Any(x => x.WalletId == w.Id) || data.Expenses.Any(x => x.WalletId == w.Id) || data.Sales.Any(x => x.WalletId == w.Id) || data.Investors.Any(x => x.WalletId == w.Id); if (linked) { MessageBox.Show("This wallet is connected to purchase, expense, investor or house-sale records and cannot be deleted."); return; } if (MessageBox.Show("Delete wallet and manual ledger entries?", "Confirm delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return; data.WalletEntries.RemoveAll(x => x.WalletId == w.Id); data.Wallets.Remove(w); SaveRefresh("Wallet deleted."); }
        private void DeleteEntry_Click(object sender, RoutedEventArgs e) { WalletEntry i = data.WalletEntries.FirstOrDefault(x => x.Id == SelectedId(WalletEntryGrid)); if (i == null) { MessageBox.Show("Select an entry first."); return; } bool automatic = data.Plots.Any(x => x.WalletEntryId == i.Id) || data.Expenses.Any(x => x.WalletEntryId == i.Id) || data.Sales.Any(x => x.WalletEntryId == i.Id) || data.Investors.Any(x => x.WalletEntryId == i.Id); if (automatic) { MessageBox.Show("This is an automatic linked entry. Edit or delete it from Purchase, Expense, Investor or House Sales."); return; } if (MessageBox.Show("Delete selected manual entry?", "Confirm delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return; data.WalletEntries.Remove(i); SaveRefresh("Entry deleted."); }
        private void RefreshWallets()
        { string selected = SelectedWallet(EntryWalletCombo) == null ? null : SelectedWallet(EntryWalletCombo).Id; EntryWalletCombo.ItemsSource = data.Wallets.OrderBy(x => x.Name).Select(x => new PlotChoice { Id = x.Id, Name = x.Name }).ToList(); SelectCombo(EntryWalletCombo, selected); if (EntryWalletCombo.SelectedIndex < 0 && EntryWalletCombo.Items.Count > 0) EntryWalletCombo.SelectedIndex = 0; WalletGrid.ItemsSource = View(new string[] { "Id", "Wallet", "Type", "Opening", "Current balance" }, data.Wallets.OrderBy(x => x.Name).Select(w => new object[] { w.Id, w.Name, w.Type, Money(w.OpeningBalance), Money(WalletBalance(w)) })); WalletEntryGrid.ItemsSource = View(new string[] { "Id", "Wallet", "Date", "Type", "Amount", "Reference" }, data.WalletEntries.OrderByDescending(x => x.Date).Select(i => { Wallet w = data.Wallets.FirstOrDefault(x => x.Id == i.WalletId); return new object[] { i.Id, w == null ? "Deleted" : w.Name, i.Date.ToString("dd-MMM-yyyy"), i.EntryType, Money(i.Amount), i.Reference }; })); }

        private void ReportType_SelectionChanged(object sender, SelectionChangedEventArgs e) { if (!refreshing) RefreshReport(); }
        private void RefreshReport()
        {
            if (ReportGrid == null || ReportTypeCombo.SelectedItem == null) return; string type = Convert.ToString(ReportTypeCombo.SelectedItem); decimal total = 0;
            if (type == "Project & Houses") { ReportGrid.ItemsSource = View(new string[] { "Project", "Status", "Land marla", "Planned houses", "Sold", "Available", "Plot purchase", "Expenses", "Total project cost", "Investor capital", "House sales", "Project profit / loss" }, data.Plots.Select(p => { decimal e = ProjectExpenses(p), sales = ProjectSales(p), profit = PlotProfit(p); int sold = SoldUnits(p.Id, null); total += profit; return new object[] { p.Name, ProjectStatus(p), Num(p.TotalMarla), Units(p), sold, Math.Max(0, Units(p) - sold), Money(p.TotalPrice), Money(e), Money(ProjectTotalInvestment(p)), Money(ProjectInvestorFunding(p)), Money(sales), ProjectResult(p) }; })); ReportTotalText.Text = data.Sales.Count <= 0 ? "PROJECT RESULT  PENDING" : "PROJECT RESULT  " + ProfitLoss(total); }
            else if (type == "Material Expenses") { ReportGrid.ItemsSource = View(new string[] { "Project", "House / unit", "Date", "Material", "Unit", "Quantity", "Rate", "Total", "Wallet", "Detail" }, data.Expenses.Select(i => { total += i.Amount; Wallet w = data.Wallets.FirstOrDefault(x => x.Id == i.WalletId); return new object[] { PlotName(i.PlotId), string.IsNullOrEmpty(i.UnitName) ? "General" : i.UnitName, i.Date.ToString("dd-MMM-yyyy"), string.IsNullOrEmpty(i.Material) ? i.Category : i.Material, i.Unit, Num(i.Quantity <= 0 ? 1 : i.Quantity), Money(i.Rate <= 0 ? i.Amount : i.Rate), Money(i.Amount), w == null ? "—" : w.Name, i.Description }; })); ReportTotalText.Text = "TOTAL EXPENSE  " + Money(total); }
            else if (type == "House Sales") { ReportGrid.ItemsSource = View(new string[] { "Project", "House / unit", "Date", "Buyer", "Minimum no-loss", "Sale price", "Received", "Receivable", "House profit / loss", "Wallet" }, data.Sales.Select(i => { total += i.TotalPrice; Wallet w = data.Wallets.FirstOrDefault(x => x.Id == i.WalletId); Plot p = data.Plots.FirstOrDefault(x => x.Id == i.PlotId); return new object[] { PlotName(i.PlotId), string.IsNullOrEmpty(i.UnitName) ? "Legacy sale" : i.UnitName, i.Date.ToString("dd-MMM-yyyy"), i.Buyer, Money(HouseBreakEven(p, i.UnitName)), Money(i.TotalPrice), Money(i.ReceivedAmount), Money(Math.Max(0, i.TotalPrice - i.ReceivedAmount)), ProfitLoss(HouseSaleProfit(i)), w == null ? "—" : w.Name }; })); ReportTotalText.Text = "TOTAL HOUSE SALES  " + Money(total); }
            else if (type == "Investor Profit") { ReportGrid.ItemsSource = View(new string[] { "Investor", "Phone", "Project / property", "Project status", "Project cost", "Project result", "Invested", "Investment %", "Land used", "Expense used", "Total used", "Remaining", "Investor result", "Total return" }, data.Investors.Select(i => { Plot p = data.Plots.FirstOrDefault(x => x.Id == i.PlotId); decimal profit = InvestorProfit(i); total += profit; bool sold = data.Sales.Any(x => x.PlotId == i.PlotId); return new object[] { i.Name, i.Phone, PlotName(i.PlotId), ProjectStatus(p), Money(ProjectTotalInvestment(p)), ProjectResult(p), Money(i.Amount), (InvestorShare(i) * 100).ToString("0.##") + "%", Money(InvestorLandUsed(i)), Money(InvestorExpenseUsed(i)), Money(InvestorUsed(i)), Money(InvestorRemaining(i)), sold ? ProfitLoss(profit) : "PENDING", Money(i.Amount + profit) }; })); ReportTotalText.Text = data.Sales.Count <= 0 ? "INVESTOR RESULT  PENDING" : "INVESTOR RESULT  " + ProfitLoss(total); }
            else { ReportGrid.ItemsSource = View(new string[] { "Wallet", "Date", "Type", "Amount", "Reference" }, data.WalletEntries.Select(i => { Wallet w = data.Wallets.FirstOrDefault(x => x.Id == i.WalletId); return new object[] { w == null ? "Deleted" : w.Name, i.Date.ToString("dd-MMM-yyyy"), i.EntryType, Money(i.Amount), i.Reference }; })); ReportTotalText.Text = "WALLET BALANCE  " + Money(data.Wallets.Sum(x => WalletBalance(x))); }
        }
        private void ExportReport_Click(object sender, RoutedEventArgs e)
        { SaveFileDialog dialog = new SaveFileDialog { Filter = "CSV File|*.csv", FileName = "AL_ARAB_" + Convert.ToString(ReportTypeCombo.SelectedItem).Replace(" ", "_") + ".csv" }; if (dialog.ShowDialog() != true) return; DataView view = ReportGrid.ItemsSource as DataView; if (view == null) return; StringBuilder csv = new StringBuilder(); csv.AppendLine(string.Join(",", view.Table.Columns.Cast<DataColumn>().Select(c => DataStore.Csv(c.ColumnName)).ToArray())); foreach (DataRow row in view.Table.Rows) csv.AppendLine(string.Join(",", row.ItemArray.Select(x => DataStore.Csv(Convert.ToString(x))).ToArray())); File.WriteAllText(dialog.FileName, csv.ToString(), new UTF8Encoding(true)); MessageBox.Show("Report exported successfully."); }

        private void RefreshSettings() { BusinessNameBox.Text = data.Settings.BusinessName; SidebarBusiness.Text = string.IsNullOrWhiteSpace(data.Settings.BusinessName) ? "AL ARAB CONSTRUCTION" : data.Settings.BusinessName; }
        private void SaveSettings_Click(object sender, RoutedEventArgs e) { data.Settings.BusinessName = string.IsNullOrWhiteSpace(BusinessNameBox.Text) ? "AL ARAB CONSTRUCTION" : BusinessNameBox.Text.Trim(); data.Settings.Theme = "Green & White"; data.Settings.LogoPath = ""; store.Save(data); RefreshSettings(); SetStatus("Business name saved successfully"); }
        private void ApplyTheme()
        {
            data.Settings.Theme = "Green & White";
            data.Settings.LogoPath = "";
            SetBrush("AppBg", "#F3F8F5"); SetBrush("SidebarBg", "#075E46"); SetBrush("Surface", "#FFFFFF"); SetBrush("Surface2", "#EAF5F0"); SetBrush("InputBg", "#FFFFFF"); SetBrush("Line", "#D5E5DE"); SetBrush("TextMain", "#15342B"); SetBrush("TextMuted", "#61766E"); SetBrush("AltRow", "#F5FAF7"); SetBrush("HeaderBg", "#E7F3EE");
        }
        private void SetBrush(string key, string color) { Application.Current.Resources[key] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color)); }
        private void Backup_Click(object sender, RoutedEventArgs e) { try { store.Save(data); SaveFileDialog d = new SaveFileDialog { Filter = "AL ARAB Backup|*.xml", FileName = "AL_ARAB_Backup_" + DateTime.Now.ToString("yyyyMMdd") + ".xml" }; if (d.ShowDialog() == true) { store.Backup(d.FileName); MessageBox.Show("Backup created successfully."); } } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        private void Restore_Click(object sender, RoutedEventArgs e) { OpenFileDialog d = new OpenFileDialog { Filter = "AL ARAB Backup|*.xml" }; if (d.ShowDialog() != true || MessageBox.Show("Replace current data with this backup?", "Restore", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return; try { data = store.Restore(d.FileName); ApplyTheme(); RefreshAll(); MessageBox.Show("Backup restored."); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        private void CopyData_Click(object sender, RoutedEventArgs e) { WinForms.FolderBrowserDialog d = new WinForms.FolderBrowserDialog(); if (d.ShowDialog() != WinForms.DialogResult.OK) return; try { store.Save(data); string target = Path.Combine(d.SelectedPath, "AL_ARAB_DataCopy_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xml"); File.Copy(store.DataFile, target, true); MessageBox.Show("Data copied to:\n" + target); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        private void ResetData_Click(object sender, RoutedEventArgs e) { if (MessageBox.Show("Reset all plots, expenses, sales, investors and wallets?", "Danger", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes || MessageBox.Show("This cannot be undone without a backup. Continue?", "Final confirmation", MessageBoxButton.YesNo, MessageBoxImage.Stop) != MessageBoxResult.Yes) return; UserSettings settings = data.Settings; data = new AppData(); data.Settings = settings; store.Save(data); RefreshAll(); MessageBox.Show("Business data reset."); }
    }
}
