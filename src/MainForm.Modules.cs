using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SmartKhataPlotManager
{
    public partial class MainForm
    {
        private TabControl mainTabs;
        private Label pageTitle, sidebarBusiness;
        private PictureBox sidebarLogo, settingsLogo;
        private readonly List<Button> navButtons = new List<Button>();
        private int activePage;

        private ComboBox investorPlot;
        private TextBox investorName, investorPhone, investorAmount, investorNotes;
        private DateTimePicker investorDate;
        private Label investorShare, investorProfit;
        private DataGridView investorGrid;
        private string editingInvestorId;

        private TextBox walletName, walletOpening, walletEntryAmount, walletReference, walletEntryNotes;
        private ComboBox walletType, walletEntryWallet, walletEntryType;
        private DateTimePicker walletEntryDate;
        private DataGridView walletGrid, walletEntryGrid;
        private string selectedWalletId, selectedWalletEntryId;

        private ComboBox reportType;
        private DataGridView reportGrid;
        private Label reportTotal;

        private TextBox settingBusinessName;
        private ComboBox settingTheme;

        private void BuildShell()
        {
            TableLayoutPanel root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = new Padding(0), Padding = new Padding(0) };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Panel titleBar = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(10, 17, 16), Tag = "titlebar" };
            Label mark = new Label { Text = "S", Size = new Size(24, 24), Location = new Point(12, 7), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.FromArgb(0, 166, 153), ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold), Tag = "titlebarText" };
            Label appTitle = new Label { Text = "SMART KHATA  •  BUSINESS OS", AutoSize = true, Location = new Point(44, 10), ForeColor = Color.FromArgb(210, 222, 218), Font = new Font("Segoe UI Semibold", 9), Tag = "titlebarText" };
            Label secure = new Label { Text = "●  LOCAL & SECURE", AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(965, 10), ForeColor = Color.FromArgb(68, 201, 162), Font = new Font("Segoe UI", 8), Tag = "titlebarText" };
            RoundedButton minimize = new RoundedButton { Text = "—", Dock = DockStyle.Right, Width = 46, Radius = 0, BackColor = Color.FromArgb(10, 17, 16), HoverBackColor = Color.FromArgb(40, 55, 51), ForeColor = Color.White };
            RoundedButton maximize = new RoundedButton { Text = "□", Dock = DockStyle.Right, Width = 46, Radius = 0, BackColor = Color.FromArgb(10, 17, 16), HoverBackColor = Color.FromArgb(40, 55, 51), ForeColor = Color.White };
            RoundedButton close = new RoundedButton { Text = "×", Dock = DockStyle.Right, Width = 48, Radius = 0, BackColor = Color.FromArgb(10, 17, 16), HoverBackColor = Color.FromArgb(196, 43, 52), ForeColor = Color.White, Font = new Font("Segoe UI", 13) };
            minimize.Click += delegate { WindowState = FormWindowState.Minimized; }; maximize.Click += ToggleMaximize; close.Click += delegate { Close(); };
            titleBar.Controls.Add(mark); titleBar.Controls.Add(appTitle); titleBar.Controls.Add(secure); titleBar.Controls.Add(minimize); titleBar.Controls.Add(maximize); titleBar.Controls.Add(close);
            titleBar.MouseDown += DragWindow; appTitle.MouseDown += DragWindow; titleBar.DoubleClick += ToggleMaximize;

            TableLayoutPanel shell = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0), Padding = new Padding(0) };
            shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 245)); shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Panel side = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(13, 22, 20), Tag = "sidebar" };
            sidebarLogo = new PictureBox { Size = new Size(178, 92), Location = new Point(32, 22), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White };
            sidebarBusiness = new Label { Text = "Smart Khata", AutoSize = false, Size = new Size(220, 30), Location = new Point(12, 120), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold), ForeColor = Color.White };
            side.Controls.Add(sidebarLogo); side.Controls.Add(sidebarBusiness);
            string[] names = { "▦   Dashboard", "⌂   Plot Purchase", "▤   Material Expenses", "↗   Plot Sales", "♟   Investors", "▣   Wallets", "▥   Reports", "⚙   Settings" };
            for (int i = 0; i < names.Length; i++)
            {
                int index = i;
                RoundedButton button = new RoundedButton
                {
                    Text = names[i], Size = new Size(219, 45), Location = new Point(13, 165 + i * 51), Radius = 12,
                    TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(20, 0, 0, 0), FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.FromArgb(215, 224, 221), BackColor = Color.Transparent, Font = new Font("Segoe UI Semibold", 10),
                    Cursor = Cursors.Hand, Tag = "nav", HoverBackColor = Color.FromArgb(31, 52, 47)
                };
                button.FlatAppearance.BorderSize = 0; button.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 62, 55);
                button.Click += delegate { SelectPage(index); };
                navButtons.Add(button); side.Controls.Add(button);
            }
            Label autoSave = new Label { Text = "●  AUTO-SAVED\r\n     OFFLINE DATABASE", AutoSize = true, Location = new Point(26, 590), ForeColor = Color.FromArgb(93, 145, 132), Font = new Font("Segoe UI", 8) };
            side.Controls.Add(autoSave);

            TableLayoutPanel content = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Margin = new Padding(0), Padding = new Padding(0) };
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 70)); content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Panel header = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(15, 26, 23), Tag = "header" };
            pageTitle = new Label { Text = "Dashboard", Location = new Point(22, 15), AutoSize = true, Font = new Font("Segoe UI Light", 22), ForeColor = Color.White };
            Label version = new Label { Text = DateTime.Now.ToString("ddd, dd MMM yyyy").ToUpperInvariant() + "   •   LIVE", Dock = DockStyle.Right, Width = 260, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.FromArgb(79, 198, 165), Font = new Font("Segoe UI Semibold", 9) };
            header.Controls.Add(pageTitle); header.Controls.Add(version);
            mainTabs = CreateTabs();
            mainTabs.SelectedIndexChanged += delegate { if (mainTabs.SelectedIndex != activePage) SelectPage(mainTabs.SelectedIndex); };
            content.Controls.Add(header, 0, 0); content.Controls.Add(mainTabs, 0, 1);
            shell.Controls.Add(side, 0, 0); shell.Controls.Add(content, 1, 0);
            root.Controls.Add(titleBar, 0, 0); root.Controls.Add(shell, 0, 1); Controls.Add(root);
            SelectPage(0); LoadLogo();
        }

        private void SelectPage(int index)
        {
            if (mainTabs == null || index < 0 || index >= mainTabs.TabPages.Count) return;
            activePage = index; mainTabs.SelectedIndex = index;
            string[] titles = { "Dashboard", "Plot Purchase", "Material Expenses", "Plot Sales", "Investors & Profit", "Wallets", "Reports", "Settings" };
            pageTitle.Text = titles[index];
            bool dark = data.Settings == null || data.Settings.Theme != "Light";
            for (int i = 0; i < navButtons.Count; i++)
            {
                navButtons[i].BackColor = i == index ? Color.FromArgb(54, 92, 82) : Color.Transparent;
                navButtons[i].ForeColor = i == index ? Color.White : (dark ? Color.FromArgb(205, 216, 212) : Color.FromArgb(52, 70, 76));
            }
            if (index == 6) RefreshReport();
        }

        private TabPage BuildInvestorTab()
        {
            TabPage tab = NewTab("Investors"); SplitContainer split = NewSplit(); Panel form = FormPanel("Investor Investment"); int y = 52;
            investorPlot = Choice(); AddField(form, "Select Plot *", investorPlot, ref y);
            investorName = Input(); AddField(form, "Investor Name *", investorName, ref y);
            investorPhone = Input(); AddField(form, "Phone", investorPhone, ref y);
            investorDate = DateInput(); AddField(form, "Investment Date", investorDate, ref y);
            investorAmount = Input(); AddField(form, "Amount Invested *", investorAmount, ref y);
            investorShare = new Label { Text = "Ownership: 0%", AutoSize = true, Location = new Point(180, y), ForeColor = accent }; form.Controls.Add(investorShare); y += 28;
            investorProfit = new Label { Text = "Profit after sales: Rs. 0", AutoSize = true, Location = new Point(180, y), ForeColor = Color.FromArgb(0, 137, 123) }; form.Controls.Add(investorProfit); y += 34;
            investorNotes = Input(); investorNotes.Multiline = true; AddField(form, "Notes", investorNotes, ref y, 55);
            form.Controls.Add(ActionBar(y, SaveInvestor, ClearInvestor, DeleteInvestor));
            investorPlot.SelectedIndexChanged += delegate { UpdateInvestorCalculation(); }; investorAmount.TextChanged += delegate { UpdateInvestorCalculation(); };

            investorGrid = NewGrid();
            AddColumn(investorGrid, "Plot", 145); AddColumn(investorGrid, "Investor", 140); AddColumn(investorGrid, "Phone", 105);
            AddColumn(investorGrid, "Date", 90); AddColumn(investorGrid, "Invested", 120); AddColumn(investorGrid, "Ownership", 90);
            AddColumn(investorGrid, "Profit After Sale", 135); AddColumn(investorGrid, "Total Value", 125);
            investorGrid.CellClick += delegate { LoadInvestor(); };
            split.Panel1.Controls.Add(form); split.Panel2.Controls.Add(investorGrid); tab.Controls.Add(split); return tab;
        }

        private decimal PlotRealizedProfit(Plot plot)
        {
            if (plot == null || plot.TotalMarla <= 0) return 0;
            decimal sold = data.Sales.Where(x => x.PlotId == plot.Id).Sum(x => x.MarlaSold);
            decimal revenue = data.Sales.Where(x => x.PlotId == plot.Id).Sum(x => x.TotalPrice);
            decimal expenses = data.Expenses.Where(x => x.PlotId == plot.Id).Sum(x => x.Amount);
            decimal soldRatio = Math.Min(1m, sold / plot.TotalMarla);
            return revenue - ((plot.TotalPrice + expenses) * soldRatio);
        }
        private decimal InvestorOwnership(Investor item)
        { Plot p = data.Plots.FirstOrDefault(x => x.Id == item.PlotId); return p == null || p.TotalPrice <= 0 ? 0 : item.Amount / p.TotalPrice; }
        private decimal InvestorCalculatedProfit(Investor item)
        { Plot p = data.Plots.FirstOrDefault(x => x.Id == item.PlotId); return PlotRealizedProfit(p) * InvestorOwnership(item); }
        private void UpdateInvestorCalculation()
        {
            if (investorShare == null) return; Plot p = SelectedPlot(investorPlot); decimal amount = Number(investorAmount.Text);
            decimal share = p == null || p.TotalPrice <= 0 ? 0 : amount / p.TotalPrice;
            investorShare.Text = "Ownership: " + (share * 100).ToString("0.##") + "%";
            investorProfit.Text = "Profit after sales: " + Money(PlotRealizedProfit(p) * share);
        }
        private void SaveInvestor(object sender, EventArgs e)
        {
            Plot p = SelectedPlot(investorPlot); decimal amount = Number(investorAmount.Text);
            if (p == null || string.IsNullOrWhiteSpace(investorName.Text) || amount <= 0) { MessageBox.Show("Select a plot and enter investor name and investment amount."); return; }
            Investor item = data.Investors.FirstOrDefault(x => x.Id == editingInvestorId); if (item == null) { item = new Investor(); data.Investors.Add(item); }
            item.PlotId = p.Id; item.Name = investorName.Text.Trim(); item.Phone = investorPhone.Text.Trim(); item.Date = investorDate.Value.Date; item.Amount = amount; item.Notes = investorNotes.Text.Trim();
            SaveAndRefresh("Investor saved successfully."); ClearInvestor(null, null);
        }
        private void DeleteInvestor(object sender, EventArgs e)
        {
            Investor item = data.Investors.FirstOrDefault(x => x.Id == editingInvestorId); if (item == null) { MessageBox.Show("Select an investor first."); return; }
            if (MessageBox.Show("Delete this investor record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            data.Investors.Remove(item); SaveAndRefresh("Investor deleted."); ClearInvestor(null, null);
        }
        private void ClearInvestor(object sender, EventArgs e)
        { editingInvestorId = null; if (investorPlot.Items.Count > 0) investorPlot.SelectedIndex = 0; investorName.Clear(); investorPhone.Clear(); investorDate.Value = DateTime.Today; investorAmount.Clear(); investorNotes.Clear(); investorGrid.ClearSelection(); UpdateInvestorCalculation(); }
        private void LoadInvestor()
        {
            if (investorGrid.CurrentRow == null) return; Investor item = data.Investors.FirstOrDefault(x => x.Id == Convert.ToString(investorGrid.CurrentRow.Tag)); if (item == null) return;
            editingInvestorId = item.Id; SelectChoice(investorPlot, item.PlotId); investorName.Text = item.Name; investorPhone.Text = item.Phone; investorDate.Value = item.Date; investorAmount.Text = Num(item.Amount); investorNotes.Text = item.Notes; UpdateInvestorCalculation();
        }
        private void RefreshInvestorModule()
        {
            if (investorPlot == null) return; string selected = SelectedPlot(investorPlot) == null ? null : SelectedPlot(investorPlot).Id;
            investorPlot.Items.Clear(); foreach (Plot p in data.Plots.OrderBy(x => x.Name)) investorPlot.Items.Add(new PlotChoice { Id = p.Id, Name = p.Name });
            SelectChoice(investorPlot, selected); if (investorPlot.SelectedIndex < 0 && investorPlot.Items.Count > 0) investorPlot.SelectedIndex = 0;
            investorGrid.Rows.Clear(); foreach (Investor item in data.Investors.OrderByDescending(x => x.Date))
            {
                decimal share = InvestorOwnership(item), profit = InvestorCalculatedProfit(item);
                int row = investorGrid.Rows.Add(PlotName(item.PlotId), item.Name, item.Phone, item.Date.ToString("dd-MMM-yyyy"), Money(item.Amount), (share * 100).ToString("0.##") + "%", Money(profit), Money(item.Amount + profit)); investorGrid.Rows[row].Tag = item.Id;
            }
            investorGrid.ClearSelection(); UpdateInvestorCalculation();
        }

        private TabPage BuildWalletTab()
        {
            TabPage tab = NewTab("Wallets"); SplitContainer split = NewSplit(); Panel form = FormPanel("Wallet & Cash Entry"); int y = 52;
            Label walletHead = new Label { Text = "Create Wallet", AutoSize = true, Location = new Point(14, y), Font = new Font("Segoe UI Semibold", 11), ForeColor = accent }; form.Controls.Add(walletHead); y += 32;
            walletName = Input(); AddField(form, "Wallet Name *", walletName, ref y); walletType = Choice(); walletType.Items.AddRange(new object[] { "Cash", "Bank", "Mobile Wallet", "Other" }); walletType.SelectedIndex = 0; AddField(form, "Wallet Type", walletType, ref y);
            walletOpening = Input(); AddField(form, "Opening Balance", walletOpening, ref y);
            Button addWallet = Button("Save Wallet", Color.FromArgb(46, 125, 50), SaveWallet); addWallet.Location = new Point(180, y); form.Controls.Add(addWallet); y += 52;
            Label entryHead = new Label { Text = "Deposit / Withdrawal", AutoSize = true, Location = new Point(14, y), Font = new Font("Segoe UI Semibold", 11), ForeColor = accent }; form.Controls.Add(entryHead); y += 32;
            walletEntryWallet = Choice(); AddField(form, "Select Wallet *", walletEntryWallet, ref y); walletEntryDate = DateInput(); AddField(form, "Date", walletEntryDate, ref y);
            walletEntryType = Choice(); walletEntryType.Items.AddRange(new object[] { "Deposit", "Withdrawal" }); walletEntryType.SelectedIndex = 0; AddField(form, "Entry Type", walletEntryType, ref y);
            walletEntryAmount = Input(); AddField(form, "Amount *", walletEntryAmount, ref y); walletReference = Input(); AddField(form, "Reference", walletReference, ref y);
            walletEntryNotes = Input(); AddField(form, "Notes", walletEntryNotes, ref y);
            Button addEntry = Button("Add Entry", accent, SaveWalletEntry); addEntry.Location = new Point(180, y); form.Controls.Add(addEntry);

            SplitContainer right = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, Size = new Size(800, 600), SplitterDistance = 210 };
            walletGrid = NewGrid(); AddColumn(walletGrid, "Wallet", 180); AddColumn(walletGrid, "Type", 130); AddColumn(walletGrid, "Opening", 130); AddColumn(walletGrid, "Current Balance", 150);
            walletGrid.CellClick += delegate { if (walletGrid.CurrentRow != null) selectedWalletId = Convert.ToString(walletGrid.CurrentRow.Tag); };
            Panel walletTop = new Panel { Dock = DockStyle.Fill }; Button deleteWallet = Button("Delete Wallet", Color.FromArgb(198, 40, 40), DeleteWallet); deleteWallet.Dock = DockStyle.Bottom; walletTop.Controls.Add(walletGrid); walletTop.Controls.Add(deleteWallet);
            walletEntryGrid = NewGrid(); AddColumn(walletEntryGrid, "Wallet", 140); AddColumn(walletEntryGrid, "Date", 90); AddColumn(walletEntryGrid, "Type", 100); AddColumn(walletEntryGrid, "Amount", 120); AddColumn(walletEntryGrid, "Reference", 150); AddColumn(walletEntryGrid, "Notes", 170);
            walletEntryGrid.CellClick += delegate { if (walletEntryGrid.CurrentRow != null) selectedWalletEntryId = Convert.ToString(walletEntryGrid.CurrentRow.Tag); };
            Panel entryBottom = new Panel { Dock = DockStyle.Fill }; Button deleteEntry = Button("Delete Entry", Color.FromArgb(198, 40, 40), DeleteWalletEntry); deleteEntry.Dock = DockStyle.Bottom; entryBottom.Controls.Add(walletEntryGrid); entryBottom.Controls.Add(deleteEntry);
            right.Panel1.Controls.Add(walletTop); right.Panel2.Controls.Add(entryBottom); split.Panel1.Controls.Add(form); split.Panel2.Controls.Add(right); tab.Controls.Add(split); return tab;
        }
        private decimal WalletBalance(Wallet wallet)
        {
            if (wallet == null) return 0; decimal deposits = data.WalletEntries.Where(x => x.WalletId == wallet.Id && x.EntryType == "Deposit").Sum(x => x.Amount);
            decimal withdrawals = data.WalletEntries.Where(x => x.WalletId == wallet.Id && x.EntryType == "Withdrawal").Sum(x => x.Amount); return wallet.OpeningBalance + deposits - withdrawals;
        }
        private decimal TotalWalletBalance() { return data.Wallets.Sum(x => WalletBalance(x)); }
        private Wallet SelectedWallet(ComboBox combo) { PlotChoice c = combo.SelectedItem as PlotChoice; return c == null ? null : data.Wallets.FirstOrDefault(x => x.Id == c.Id); }
        private void SaveWallet(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(walletName.Text)) { MessageBox.Show("Enter wallet name."); return; }
            Wallet item = new Wallet { Name = walletName.Text.Trim(), Type = Convert.ToString(walletType.SelectedItem), OpeningBalance = Number(walletOpening.Text) }; data.Wallets.Add(item);
            SaveAndRefresh("Wallet created."); walletName.Clear(); walletOpening.Clear();
        }
        private void SaveWalletEntry(object sender, EventArgs e)
        {
            Wallet wallet = SelectedWallet(walletEntryWallet); decimal amount = Number(walletEntryAmount.Text); if (wallet == null || amount <= 0) { MessageBox.Show("Select a wallet and enter amount."); return; }
            WalletEntry item = new WalletEntry { WalletId = wallet.Id, Date = walletEntryDate.Value.Date, EntryType = Convert.ToString(walletEntryType.SelectedItem), Amount = amount, Reference = walletReference.Text.Trim(), Notes = walletEntryNotes.Text.Trim() };
            data.WalletEntries.Add(item); SaveAndRefresh("Wallet entry saved."); walletEntryAmount.Clear(); walletReference.Clear(); walletEntryNotes.Clear();
        }
        private void DeleteWallet(object sender, EventArgs e)
        {
            Wallet wallet = data.Wallets.FirstOrDefault(x => x.Id == selectedWalletId); if (wallet == null) { MessageBox.Show("Select a wallet first."); return; }
            if (MessageBox.Show("Delete wallet and its entries?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            data.WalletEntries.RemoveAll(x => x.WalletId == wallet.Id); data.Wallets.Remove(wallet); selectedWalletId = null; SaveAndRefresh("Wallet deleted.");
        }
        private void DeleteWalletEntry(object sender, EventArgs e)
        {
            WalletEntry item = data.WalletEntries.FirstOrDefault(x => x.Id == selectedWalletEntryId); if (item == null) { MessageBox.Show("Select an entry first."); return; }
            if (MessageBox.Show("Delete selected wallet entry?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            data.WalletEntries.Remove(item); selectedWalletEntryId = null; SaveAndRefresh("Entry deleted.");
        }
        private void RefreshWalletModule()
        {
            if (walletEntryWallet == null) return; string selected = SelectedWallet(walletEntryWallet) == null ? null : SelectedWallet(walletEntryWallet).Id;
            walletEntryWallet.Items.Clear(); foreach (Wallet wallet in data.Wallets.OrderBy(x => x.Name)) walletEntryWallet.Items.Add(new PlotChoice { Id = wallet.Id, Name = wallet.Name });
            SelectChoice(walletEntryWallet, selected); if (walletEntryWallet.SelectedIndex < 0 && walletEntryWallet.Items.Count > 0) walletEntryWallet.SelectedIndex = 0;
            walletGrid.Rows.Clear(); foreach (Wallet wallet in data.Wallets.OrderBy(x => x.Name)) { int row = walletGrid.Rows.Add(wallet.Name, wallet.Type, Money(wallet.OpeningBalance), Money(WalletBalance(wallet))); walletGrid.Rows[row].Tag = wallet.Id; }
            walletEntryGrid.Rows.Clear(); foreach (WalletEntry item in data.WalletEntries.OrderByDescending(x => x.Date)) { Wallet w = data.Wallets.FirstOrDefault(x => x.Id == item.WalletId); int row = walletEntryGrid.Rows.Add(w == null ? "Deleted" : w.Name, item.Date.ToString("dd-MMM-yyyy"), item.EntryType, Money(item.Amount), item.Reference, item.Notes); walletEntryGrid.Rows[row].Tag = item.Id; }
            walletGrid.ClearSelection(); walletEntryGrid.ClearSelection();
        }

        private TabPage BuildReportsTab()
        {
            TabPage tab = NewTab("Reports"); Panel top = new Panel { Dock = DockStyle.Top, Height = 62, Padding = new Padding(8) };
            Label label = new Label { Text = "Report:", AutoSize = true, Location = new Point(12, 19) }; reportType = Choice(); reportType.Location = new Point(75, 13); reportType.Width = 240;
            reportType.Items.AddRange(new object[] { "Plot Summary", "Material Expenses", "Sales", "Investor Profit", "Wallet Ledger" }); reportType.SelectedIndex = 0; reportType.SelectedIndexChanged += delegate { RefreshReport(); };
            Button export = Button("Export CSV", Color.FromArgb(0, 121, 107), ExportCurrentReport); export.Location = new Point(330, 10);
            reportTotal = new Label { Text = "", AutoSize = true, Location = new Point(455, 18), Font = new Font("Segoe UI Semibold", 11), ForeColor = accent };
            top.Controls.Add(label); top.Controls.Add(reportType); top.Controls.Add(export); top.Controls.Add(reportTotal);
            reportGrid = NewGrid(); tab.Controls.Add(reportGrid); tab.Controls.Add(top); return tab;
        }
        private void ReportColumns(params string[] columns) { reportGrid.Columns.Clear(); foreach (string column in columns) AddColumn(reportGrid, column, 135); }
        private void RefreshReport()
        {
            if (reportGrid == null || reportType.SelectedItem == null) return; string type = Convert.ToString(reportType.SelectedItem); reportGrid.Rows.Clear(); decimal total = 0;
            if (type == "Plot Summary") { ReportColumns("Plot", "Total Marla", "Purchase", "Expenses", "Sold Marla", "Sales", "Remaining", "Realized Profit"); foreach (Plot p in data.Plots) { decimal e = data.Expenses.Where(x => x.PlotId == p.Id).Sum(x => x.Amount), sold = data.Sales.Where(x => x.PlotId == p.Id).Sum(x => x.MarlaSold), sales = data.Sales.Where(x => x.PlotId == p.Id).Sum(x => x.TotalPrice), profit = PlotRealizedProfit(p); reportGrid.Rows.Add(p.Name, Num(p.TotalMarla), Money(p.TotalPrice), Money(e), Num(sold), Money(sales), Num(p.TotalMarla - sold), Money(profit)); total += profit; } reportTotal.Text = "Realized profit: " + Money(total); }
            else if (type == "Material Expenses") { ReportColumns("Plot", "Date", "Material", "Unit", "Quantity", "Rate", "Total", "Detail"); foreach (Expense e in data.Expenses) { reportGrid.Rows.Add(PlotName(e.PlotId), e.Date.ToString("dd-MMM-yyyy"), string.IsNullOrEmpty(e.Material) ? e.Category : e.Material, e.Unit, Num(e.Quantity <= 0 ? 1 : e.Quantity), Money(e.Rate <= 0 ? e.Amount : e.Rate), Money(e.Amount), e.Description); total += e.Amount; } reportTotal.Text = "Total expenses: " + Money(total); }
            else if (type == "Sales") { ReportColumns("Plot", "Date", "Buyer", "Marla", "Rate / Marla", "Total", "Notes"); foreach (Sale s in data.Sales) { reportGrid.Rows.Add(PlotName(s.PlotId), s.Date.ToString("dd-MMM-yyyy"), s.Buyer, Num(s.MarlaSold), Money(s.RatePerMarla), Money(s.TotalPrice), s.Notes); total += s.TotalPrice; } reportTotal.Text = "Total sales: " + Money(total); }
            else if (type == "Investor Profit") { ReportColumns("Plot", "Investor", "Phone", "Invested", "Ownership", "Profit", "Total Value"); foreach (Investor i in data.Investors) { decimal share = InvestorOwnership(i), profit = InvestorCalculatedProfit(i); reportGrid.Rows.Add(PlotName(i.PlotId), i.Name, i.Phone, Money(i.Amount), (share * 100).ToString("0.##") + "%", Money(profit), Money(i.Amount + profit)); total += profit; } reportTotal.Text = "Investor profit: " + Money(total); }
            else { ReportColumns("Wallet", "Date", "Type", "Amount", "Reference", "Notes"); foreach (WalletEntry e in data.WalletEntries) { Wallet w = data.Wallets.FirstOrDefault(x => x.Id == e.WalletId); reportGrid.Rows.Add(w == null ? "Deleted" : w.Name, e.Date.ToString("dd-MMM-yyyy"), e.EntryType, Money(e.Amount), e.Reference, e.Notes); } reportTotal.Text = "Wallet balance: " + Money(TotalWalletBalance()); }
            reportGrid.ClearSelection();
        }
        private void ExportCurrentReport(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog { Filter = "CSV File (*.csv)|*.csv", FileName = "SmartKhata_" + Convert.ToString(reportType.SelectedItem).Replace(" ", "_") + "_" + DateTime.Now.ToString("yyyyMMdd") + ".csv" }; if (dialog.ShowDialog() != DialogResult.OK) return;
            StringBuilder csv = new StringBuilder(); List<string> headers = new List<string>(); foreach (DataGridViewColumn c in reportGrid.Columns) headers.Add(DataStore.Csv(c.HeaderText)); csv.AppendLine(string.Join(",", headers.ToArray()));
            foreach (DataGridViewRow row in reportGrid.Rows) { List<string> cells = new List<string>(); foreach (DataGridViewCell cell in row.Cells) cells.Add(DataStore.Csv(Convert.ToString(cell.Value))); csv.AppendLine(string.Join(",", cells.ToArray())); }
            File.WriteAllText(dialog.FileName, csv.ToString(), new UTF8Encoding(true)); MessageBox.Show("Report exported successfully.");
        }

        private TabPage BuildSettingsTab()
        {
            TabPage tab = NewTab("Settings"); Panel panel = FormPanel("Business & Data Settings"); panel.AutoScroll = true; int y = 58;
            settingsLogo = new PictureBox { Size = new Size(220, 110), Location = new Point(180, y), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White }; panel.Controls.Add(settingsLogo);
            Label fixedLogo = new Label { Text = "Official AL ARAB logo (fixed)", AutoSize = true, Location = new Point(420, y + 45), ForeColor = Color.FromArgb(0, 121, 107), Font = new Font("Segoe UI Semibold", 10) }; panel.Controls.Add(fixedLogo); y += 130;
            settingBusinessName = Input(); settingBusinessName.Width = 260; AddField(panel, "Business Name", settingBusinessName, ref y);
            settingTheme = Choice(); settingTheme.Items.AddRange(new object[] { "Dark", "Light" }); AddField(panel, "Theme", settingTheme, ref y);
            Button save = Button("Save Settings", accent, SaveSettings); save.Location = new Point(180, y); panel.Controls.Add(save); y += 60;
            Label dataHead = new Label { Text = "Backup & Data", AutoSize = true, Location = new Point(18, y), Font = new Font("Segoe UI Semibold", 14), ForeColor = accent }; panel.Controls.Add(dataHead); y += 42;
            Button backup = Button("Backup", Color.FromArgb(46, 125, 50), delegate { BackupData(); }); backup.Location = new Point(18, y);
            Button restore = Button("Restore", Color.FromArgb(2, 119, 189), delegate { RestoreData(); }); restore.Location = new Point(132, y);
            Button copy = Button("Copy Data", Color.FromArgb(94, 53, 177), CopyData); copy.Location = new Point(246, y);
            Button reset = Button("Reset Data", Color.FromArgb(198, 40, 40), ResetData); reset.Location = new Point(360, y);
            panel.Controls.Add(backup); panel.Controls.Add(restore); panel.Controls.Add(copy); panel.Controls.Add(reset); y += 55;
            Label path = new Label { Text = "Automatic data location: " + store.DataFile, AutoSize = true, Location = new Point(18, y), ForeColor = Color.Gray }; panel.Controls.Add(path);
            tab.Controls.Add(panel); return tab;
        }
        private void RefreshSettingsScreen()
        {
            if (settingBusinessName == null) return; settingBusinessName.Text = data.Settings.BusinessName; settingTheme.SelectedItem = data.Settings.Theme; if (settingTheme.SelectedIndex < 0) settingTheme.SelectedIndex = 0;
            sidebarBusiness.Text = string.IsNullOrWhiteSpace(data.Settings.BusinessName) ? "AL ARAB CONSTRUCTION" : data.Settings.BusinessName; LoadLogo();
        }
        private void SaveSettings(object sender, EventArgs e)
        {
            data.Settings.BusinessName = string.IsNullOrWhiteSpace(settingBusinessName.Text) ? "AL ARAB CONSTRUCTION" : settingBusinessName.Text.Trim(); data.Settings.Theme = Convert.ToString(settingTheme.SelectedItem); data.Settings.LogoPath = "";
            store.Save(data); sidebarBusiness.Text = data.Settings.BusinessName; ApplyTheme(); MessageBox.Show("Settings saved.");
        }
        private void LoadLogo()
        {
            if (sidebarLogo == null) return; Image image = null;
            try { string fixedPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "al_arab_logo.png"); if (File.Exists(fixedPath)) { using (Image source = Image.FromFile(fixedPath)) image = new Bitmap(source); } } catch { }
            if (sidebarLogo.Image != null) sidebarLogo.Image.Dispose(); sidebarLogo.Image = image;
            if (settingsLogo != null) { if (settingsLogo.Image != null) settingsLogo.Image.Dispose(); settingsLogo.Image = image == null ? null : new Bitmap(image); }
        }
        private void CopyData(object sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog { Description = "Select folder for Smart Khata data copy" }; if (dialog.ShowDialog() != DialogResult.OK) return;
            try { store.Save(data); string target = Path.Combine(dialog.SelectedPath, "SmartKhata_DataCopy_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xml"); File.Copy(store.DataFile, target, true); MessageBox.Show("Data copy created:\n" + target); }
            catch (Exception ex) { MessageBox.Show("Copy failed:\n" + ex.Message); }
        }
        private void ResetData(object sender, EventArgs e)
        {
            if (MessageBox.Show("Reset ALL plots, expenses, sales, investors and wallets?", "Danger: Reset Data", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            if (MessageBox.Show("This cannot be undone unless you have a backup. Continue?", "Final Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Stop) != DialogResult.Yes) return;
            UserSettings keep = data.Settings; data = new AppData(); data.Settings = keep; store.Save(data); ClearPlotForm(null, null); ClearExpenseForm(null, null); ClearSaleForm(null, null); ClearInvestor(null, null); RefreshEverything(); MessageBox.Show("Business data has been reset.");
        }

        private void ApplyTheme()
        {
            bool dark = data.Settings == null || data.Settings.Theme != "Light"; BackColor = dark ? Color.FromArgb(10, 18, 16) : Color.FromArgb(244, 247, 251); ApplyThemeTo(Controls, dark); SelectPage(activePage);
        }
        private void ApplyThemeTo(Control.ControlCollection controls, bool dark)
        {
            Color surface = dark ? Color.FromArgb(20, 29, 27) : Color.White; Color canvas = dark ? Color.FromArgb(10, 18, 16) : Color.FromArgb(244, 247, 251); Color text = dark ? Color.FromArgb(224, 231, 229) : Color.FromArgb(35, 45, 55);
            foreach (Control control in controls)
            {
                string tag = Convert.ToString(control.Tag);
                if (control is TabPage) control.BackColor = canvas;
                else if (control is Panel || control is TableLayoutPanel || control is SplitContainer) { if (tag == "titlebar") control.BackColor = Color.FromArgb(10, 17, 16); else if (tag == "sidebar" || tag == "header") control.BackColor = dark ? Color.FromArgb(13, 22, 20) : Color.FromArgb(232, 238, 242); else control.BackColor = surface; }
                Label label = control as Label; if (label != null && tag != "card" && tag != "titlebarText") label.ForeColor = text;
                TextBox box = control as TextBox; if (box != null) { box.BackColor = dark ? Color.FromArgb(28, 40, 36) : Color.White; box.ForeColor = text; box.BorderStyle = BorderStyle.FixedSingle; }
                ComboBox combo = control as ComboBox; if (combo != null) { combo.BackColor = dark ? Color.FromArgb(28, 40, 36) : Color.White; combo.ForeColor = text; }
                DateTimePicker date = control as DateTimePicker; if (date != null) { date.CalendarMonthBackground = surface; date.CalendarForeColor = text; }
                DataGridView grid = control as DataGridView; if (grid != null) { grid.BackgroundColor = surface; grid.GridColor = dark ? Color.FromArgb(58, 72, 67) : Color.LightGray; grid.DefaultCellStyle.BackColor = surface; grid.DefaultCellStyle.ForeColor = text; grid.AlternatingRowsDefaultCellStyle.BackColor = dark ? Color.FromArgb(25, 37, 33) : Color.FromArgb(245, 248, 252); grid.DefaultCellStyle.SelectionBackColor = dark ? Color.FromArgb(54, 92, 82) : Color.FromArgb(187, 222, 251); grid.DefaultCellStyle.SelectionForeColor = Color.White; grid.ColumnHeadersDefaultCellStyle.BackColor = dark ? Color.FromArgb(33, 53, 48) : navy; }
                if (control.Controls.Count > 0) ApplyThemeTo(control.Controls, dark);
            }
        }
    }
}
