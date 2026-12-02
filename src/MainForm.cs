using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SmartKhataPlotManager
{
    public partial class MainForm : Form
    {
        private readonly DataStore store;
        private AppData data;

        private DataGridView dashboardGrid, plotGrid, expenseGrid, saleGrid;
        private Label purchaseCard, expenseCard, saleCard, balanceCard, investorCard, walletCard;

        private TextBox plotName, plotLocation, plotMarla, plotRate, plotTotal, plotSeller, plotNotes;
        private DateTimePicker plotDate;
        private string editingPlotId;

        private ComboBox expensePlot, expenseFilter, expenseCategory;
        private TextBox expenseDescription, expenseAmount, expenseMaterial, expenseQuantity, expenseRate;
        private ComboBox expenseUnit;
        private DateTimePicker expenseDate;
        private string editingExpenseId;

        private ComboBox salePlot;
        private TextBox saleBuyer, saleMarla, saleRate, saleTotal, saleNotes;
        private DateTimePicker saleDate;
        private Label saleAvailable;
        private string editingSaleId;

        private readonly Color navy = Color.FromArgb(25, 43, 69);
        private readonly Color accent = Color.FromArgb(25, 118, 210);
        private readonly Color background = Color.FromArgb(244, 247, 251);

        public MainForm()
        {
            store = new DataStore();
            try { data = store.Load(); }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Smart Khata - Data Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                data = new AppData();
            }

            data.Normalize();
            Text = "Smart Khata - Plot Sale & Purchase Manager";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(1050, 650);
            Size = new Size(1280, 760);
            Padding = new Padding(0);
            BackColor = background;
            Font = new Font("Segoe UI", 9.5f);

            BuildShell();
            RefreshEverything();
            ApplyTheme();

            FormClosing += delegate { TrySave(); };
        }

        private void BuildMenu()
        {
            MenuStrip menu = new MenuStrip();
            ToolStripMenuItem file = new ToolStripMenuItem("File");
            file.DropDownItems.Add("Backup Data", null, delegate { BackupData(); });
            file.DropDownItems.Add("Restore Backup", null, delegate { RestoreData(); });
            file.DropDownItems.Add("Export All to CSV", null, delegate { ExportCsv(); });
            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add("Open Data Folder", null, delegate
            {
                System.Diagnostics.Process.Start("explorer.exe", store.DataDirectory);
            });
            file.DropDownItems.Add("Exit", null, delegate { Close(); });
            menu.Items.Add(file);
            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        private void BuildHeader()
        {
            Panel header = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = navy };
            Label title = new Label
            {
                Text = "SMART KHATA",
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 20, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 8)
            };
            Label subtitle = new Label
            {
                Text = "Plot Purchase  •  Expenses  •  Sales  •  Profit Summary",
                ForeColor = Color.FromArgb(190, 215, 240),
                AutoSize = true,
                Location = new Point(23, 44)
            };
            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            Controls.Add(header);
        }

        private TabControl CreateTabs()
        {
            TabControl tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 10),
                Appearance = TabAppearance.FlatButtons,
                SizeMode = TabSizeMode.Fixed,
                ItemSize = new Size(0, 1),
                Padding = new Point(0, 0)
            };
            tabs.TabPages.Add(BuildDashboardTab());
            tabs.TabPages.Add(BuildPurchaseTab());
            tabs.TabPages.Add(BuildExpenseTab());
            tabs.TabPages.Add(BuildSaleTab());
            tabs.TabPages.Add(BuildInvestorTab());
            tabs.TabPages.Add(BuildWalletTab());
            tabs.TabPages.Add(BuildReportsTab());
            tabs.TabPages.Add(BuildSettingsTab());
            return tabs;
        }

        private TabPage BuildDashboardTab()
        {
            TabPage tab = NewTab("Dashboard");
            TableLayoutPanel cards = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 200,
                ColumnCount = 3,
                RowCount = 2,
                Padding = new Padding(8)
            };
            for (int i = 0; i < 3; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            cards.RowStyles.Add(new RowStyle(SizeType.Percent, 50)); cards.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            purchaseCard = Card("TOTAL PURCHASE", Color.FromArgb(63, 81, 181));
            expenseCard = Card("TOTAL EXPENSE", Color.FromArgb(239, 108, 0));
            saleCard = Card("TOTAL SALES", Color.FromArgb(0, 137, 123));
            balanceCard = Card("NET CASH POSITION", Color.FromArgb(123, 31, 162));
            investorCard = Card("TOTAL INVESTMENT", Color.FromArgb(57, 73, 171));
            walletCard = Card("WALLET BALANCE", Color.FromArgb(46, 125, 50));
            cards.Controls.Add(purchaseCard, 0, 0);
            cards.Controls.Add(expenseCard, 1, 0);
            cards.Controls.Add(saleCard, 2, 0);
            cards.Controls.Add(balanceCard, 0, 1);
            cards.Controls.Add(investorCard, 1, 1);
            cards.Controls.Add(walletCard, 2, 1);

            dashboardGrid = NewGrid();
            AddColumn(dashboardGrid, "Plot", 170);
            AddColumn(dashboardGrid, "Total Marla", 95);
            AddColumn(dashboardGrid, "Purchase", 120);
            AddColumn(dashboardGrid, "Expenses", 110);
            AddColumn(dashboardGrid, "Sold Marla", 95);
            AddColumn(dashboardGrid, "Sales", 120);
            AddColumn(dashboardGrid, "Remaining", 95);
            AddColumn(dashboardGrid, "Cash Position", 125);
            tab.Controls.Add(dashboardGrid);
            tab.Controls.Add(cards);
            return tab;
        }

        private TabPage BuildPurchaseTab()
        {
            TabPage tab = NewTab("Plot Purchase");
            SplitContainer split = NewSplit();
            Panel form = FormPanel("Add / Edit Purchased Plot");
            int y = 52;
            plotName = Input(); AddField(form, "Plot / Project Name *", plotName, ref y);
            plotLocation = Input(); AddField(form, "Location", plotLocation, ref y);
            plotDate = DateInput(); AddField(form, "Purchase Date", plotDate, ref y);
            plotMarla = Input(); AddField(form, "Total Marla *", plotMarla, ref y);
            plotRate = Input(); AddField(form, "Purchase Rate Per Marla *", plotRate, ref y);
            plotTotal = Input(); plotTotal.ReadOnly = true; plotTotal.BackColor = Color.FromArgb(232, 240, 254);
            AddField(form, "Total Purchase Price (Auto)", plotTotal, ref y);
            plotSeller = Input(); AddField(form, "Seller Name", plotSeller, ref y);
            plotNotes = Input(); plotNotes.Multiline = true; AddField(form, "Notes", plotNotes, ref y, 55);
            form.Controls.Add(ActionBar(y, SavePlot, ClearPlotForm, DeletePlot));
            plotMarla.TextChanged += delegate { UpdatePlotTotal(); };
            plotRate.TextChanged += delegate { UpdatePlotTotal(); };

            plotGrid = NewGrid();
            AddColumn(plotGrid, "Plot / Project", 155);
            AddColumn(plotGrid, "Location", 130);
            AddColumn(plotGrid, "Date", 90);
            AddColumn(plotGrid, "Marla", 75);
            AddColumn(plotGrid, "Rate / Marla", 105);
            AddColumn(plotGrid, "Total Purchase", 120);
            AddColumn(plotGrid, "Seller", 110);
            AddColumn(plotGrid, "Notes", 170);
            plotGrid.CellClick += delegate { LoadSelectedPlot(); };
            split.Panel1.Controls.Add(form);
            split.Panel2.Controls.Add(plotGrid);
            tab.Controls.Add(split);
            return tab;
        }

        private TabPage BuildExpenseTab()
        {
            TabPage tab = NewTab("Expenses");
            SplitContainer split = NewSplit();
            Panel form = FormPanel("Material / Expense Detail");
            int y = 52;
            expensePlot = Choice(); AddField(form, "Select Plot *", expensePlot, ref y);
            expenseDate = DateInput(); AddField(form, "Expense Date", expenseDate, ref y);
            expenseCategory = Choice(); expenseCategory.Items.Add("Material"); expenseCategory.SelectedIndex = 0;
            expenseMaterial = Input(); AddField(form, "Material / Expense *", expenseMaterial, ref y);
            expenseUnit = Choice(); expenseUnit.Items.AddRange(new object[] { "Nos", "Bag", "Kg", "Ton", "Foot", "Sq. Ft", "Meter", "Liter", "Day", "Job", "Other" }); expenseUnit.SelectedIndex = 0;
            AddField(form, "Unit", expenseUnit, ref y);
            expenseQuantity = Input(); AddField(form, "Quantity *", expenseQuantity, ref y);
            expenseRate = Input(); AddField(form, "Rate Per Unit *", expenseRate, ref y);
            expenseAmount = Input(); expenseAmount.ReadOnly = true; expenseAmount.BackColor = Color.FromArgb(232, 240, 254);
            AddField(form, "Total (Auto)", expenseAmount, ref y);
            expenseDescription = Input(); expenseDescription.Multiline = true;
            AddField(form, "Extra Detail", expenseDescription, ref y, 55);
            form.Controls.Add(ActionBar(y, SaveExpense, ClearExpenseForm, DeleteExpense));
            expenseQuantity.TextChanged += delegate { UpdateExpenseTotal(); };
            expenseRate.TextChanged += delegate { UpdateExpenseTotal(); };

            Panel right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };
            Panel filter = new Panel { Dock = DockStyle.Top, Height = 48 };
            Label filterLabel = new Label { Text = "Show expenses for:", AutoSize = true, Location = new Point(4, 13) };
            expenseFilter = Choice(); expenseFilter.Location = new Point(135, 8); expenseFilter.Width = 260;
            expenseFilter.SelectedIndexChanged += delegate { RefreshExpenseGrid(); };
            filter.Controls.Add(filterLabel); filter.Controls.Add(expenseFilter);
            expenseGrid = NewGrid();
            AddColumn(expenseGrid, "Plot", 150);
            AddColumn(expenseGrid, "Date", 90);
            AddColumn(expenseGrid, "Material / Expense", 160);
            AddColumn(expenseGrid, "Unit", 70);
            AddColumn(expenseGrid, "Qty", 70);
            AddColumn(expenseGrid, "Rate", 105);
            AddColumn(expenseGrid, "Total", 115);
            AddColumn(expenseGrid, "Detail", 180);
            expenseGrid.CellClick += delegate { LoadSelectedExpense(); };
            right.Controls.Add(expenseGrid); right.Controls.Add(filter);
            split.Panel1.Controls.Add(form); split.Panel2.Controls.Add(right);
            tab.Controls.Add(split);
            return tab;
        }

        private TabPage BuildSaleTab()
        {
            TabPage tab = NewTab("Plot Sales");
            SplitContainer split = NewSplit();
            Panel form = FormPanel("Add / Edit Plot Sale");
            int y = 52;
            salePlot = Choice(); AddField(form, "Select Plot *", salePlot, ref y);
            saleAvailable = new Label { Text = "Available: -", ForeColor = accent, AutoSize = true, Location = new Point(180, y - 8) };
            form.Controls.Add(saleAvailable); y += 23;
            saleDate = DateInput(); AddField(form, "Sale Date", saleDate, ref y);
            saleBuyer = Input(); AddField(form, "Buyer Name", saleBuyer, ref y);
            saleMarla = Input(); AddField(form, "Marla Sold *", saleMarla, ref y);
            saleRate = Input(); AddField(form, "Sale Rate Per Marla *", saleRate, ref y);
            saleTotal = Input(); saleTotal.ReadOnly = true; saleTotal.BackColor = Color.FromArgb(232, 240, 254);
            AddField(form, "Total Sale Price (Auto)", saleTotal, ref y);
            saleNotes = Input(); saleNotes.Multiline = true; AddField(form, "Notes", saleNotes, ref y, 55);
            form.Controls.Add(ActionBar(y, SaveSale, ClearSaleForm, DeleteSale));
            salePlot.SelectedIndexChanged += delegate { UpdateSaleAvailable(); };
            saleMarla.TextChanged += delegate { UpdateSaleTotal(); };
            saleRate.TextChanged += delegate { UpdateSaleTotal(); };

            saleGrid = NewGrid();
            AddColumn(saleGrid, "Plot", 140);
            AddColumn(saleGrid, "Date", 90);
            AddColumn(saleGrid, "Buyer", 130);
            AddColumn(saleGrid, "Marla Sold", 90);
            AddColumn(saleGrid, "Rate / Marla", 110);
            AddColumn(saleGrid, "Total Sale", 120);
            AddColumn(saleGrid, "Notes", 170);
            saleGrid.CellClick += delegate { LoadSelectedSale(); };
            split.Panel1.Controls.Add(form); split.Panel2.Controls.Add(saleGrid);
            tab.Controls.Add(split);
            return tab;
        }

        private TabPage NewTab(string text) { return new TabPage(text) { BackColor = background, Padding = new Padding(6) }; }
        private SplitContainer NewSplit()
        {
            return new SplitContainer
            {
                Size = new Size(1100, 600), Dock = DockStyle.Fill,
                SplitterDistance = 390, Panel1MinSize = 380,
                SplitterWidth = 8, FixedPanel = FixedPanel.Panel1, BackColor = background
            };
        }
        private Panel FormPanel(string heading)
        {
            Panel p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, AutoScroll = true, Padding = new Padding(12) };
            p.Controls.Add(new Label { Text = heading, Font = new Font("Segoe UI Semibold", 14, FontStyle.Bold), ForeColor = navy, AutoSize = true, Location = new Point(14, 13) });
            return p;
        }
        private TextBox Input() { return new TextBox { Width = 215, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle }; }
        private ComboBox Choice() { return new ComboBox { Width = 215, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10) }; }
        private DateTimePicker DateInput() { return new DateTimePicker { Width = 215, Format = DateTimePickerFormat.Custom, CustomFormat = "dd MMM yyyy", Font = new Font("Segoe UI", 10) }; }
        private void AddField(Panel p, string name, Control input, ref int y, int height)
        {
            Label label = new Label { Text = name, AutoSize = true, Location = new Point(14, y + 6), ForeColor = Color.FromArgb(55, 65, 81) };
            input.Location = new Point(180, y); input.Height = height; input.Width = 185;
            p.Controls.Add(label); p.Controls.Add(input); y += height + 12;
        }
        private void AddField(Panel p, string name, Control input, ref int y) { AddField(p, name, input, ref y, 28); }
        private Panel ActionBar(int y, EventHandler save, EventHandler clear, EventHandler delete)
        {
            Panel bar = new Panel { Location = new Point(12, y + 3), Size = new Size(355, 48) };
            Button saveButton = Button("Save", accent, save); saveButton.Location = new Point(2, 5);
            Button clearButton = Button("New / Clear", Color.FromArgb(84, 110, 122), clear); clearButton.Location = new Point(112, 5);
            Button deleteButton = Button("Delete", Color.FromArgb(198, 40, 40), delete); deleteButton.Location = new Point(237, 5);
            bar.Controls.Add(saveButton); bar.Controls.Add(clearButton); bar.Controls.Add(deleteButton);
            return bar;
        }
        private Button Button(string text, Color color, EventHandler click)
        {
            RoundedButton b = new RoundedButton { Text = text, Width = 103, Height = 36, BackColor = color, HoverBackColor = ControlPaint.Light(color, 0.12f), ForeColor = Color.White, Radius = 9 };
            b.Click += click; return b;
        }
        private Label Card(string heading, Color color)
        {
            KpiCard l = new KpiCard { Dock = DockStyle.Fill, Margin = new Padding(8), BackColor = Color.FromArgb(21, 31, 28), AccentColor = color, ForeColor = Color.White, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(16, 0, 5, 0), Font = new Font("Segoe UI Semibold", 11), Text = heading + "\r\nPKR 0", Tag = "card" };
            return l;
        }
        private DataGridView NewGrid()
        {
            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                RowHeadersVisible = false, AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                ColumnHeadersHeight = 42, RowTemplate = { Height = 36 }, EnableHeadersVisualStyles = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(187, 222, 251);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            return grid;
        }
        private void AddColumn(DataGridView grid, string name, int width)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = name, Width = width, SortMode = DataGridViewColumnSortMode.Automatic });
        }

        private decimal Number(string text)
        {
            decimal value;
            string cleaned = (text ?? "").Replace(",", "").Trim();
            if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out value)) return value;
            if (decimal.TryParse(cleaned, out value)) return value;
            return 0;
        }
        private string Money(decimal value) { return "PKR " + value.ToString("N2"); }
        private string Num(decimal value) { return value.ToString("0.##"); }
        private Plot SelectedPlot(ComboBox combo)
        {
            PlotChoice choice = combo.SelectedItem as PlotChoice;
            return choice == null ? null : data.Plots.FirstOrDefault(p => p.Id == choice.Id);
        }
        private string PlotName(string id)
        {
            Plot p = data.Plots.FirstOrDefault(x => x.Id == id);
            return p == null ? "(Deleted plot)" : p.Name;
        }
        private decimal SoldMarla(string plotId, string exceptSaleId)
        {
            return data.Sales.Where(s => s.PlotId == plotId && s.Id != exceptSaleId).Sum(s => s.MarlaSold);
        }
        private void UpdatePlotTotal() { plotTotal.Text = Money(Number(plotMarla.Text) * Number(plotRate.Text)); }
        private void UpdateExpenseTotal() { expenseAmount.Text = Money(Number(expenseQuantity.Text) * Number(expenseRate.Text)); }
        private void UpdateSaleTotal() { saleTotal.Text = Money(Number(saleMarla.Text) * Number(saleRate.Text)); UpdateSaleAvailable(); }
        private void UpdateSaleAvailable()
        {
            if (saleAvailable == null) return;
            Plot p = SelectedPlot(salePlot);
            if (p == null) { saleAvailable.Text = "Available: -"; return; }
            decimal available = p.TotalMarla - SoldMarla(p.Id, editingSaleId);
            saleAvailable.Text = "Available: " + Num(available) + " marla";
            saleAvailable.ForeColor = Number(saleMarla.Text) > available ? Color.Red : accent;
        }

        private void SavePlot(object sender, EventArgs e)
        {
            decimal marla = Number(plotMarla.Text), rate = Number(plotRate.Text);
            if (string.IsNullOrWhiteSpace(plotName.Text) || marla <= 0 || rate < 0)
            { MessageBox.Show("Plot name, total marla and a valid rate are required.", "Check Details", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            Plot p = data.Plots.FirstOrDefault(x => x.Id == editingPlotId);
            if (p == null) { p = new Plot(); data.Plots.Add(p); }
            decimal alreadySold = SoldMarla(p.Id, null);
            if (marla < alreadySold)
            { MessageBox.Show("Total marla cannot be less than already sold marla (" + Num(alreadySold) + ").", "Check Marla", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            p.Name = plotName.Text.Trim(); p.Location = plotLocation.Text.Trim(); p.PurchaseDate = plotDate.Value.Date;
            p.TotalMarla = marla; p.RatePerMarla = rate; p.TotalPrice = marla * rate;
            p.Seller = plotSeller.Text.Trim(); p.Notes = plotNotes.Text.Trim();
            SaveAndRefresh("Plot saved successfully."); ClearPlotForm(null, null);
        }

        private void SaveExpense(object sender, EventArgs e)
        {
            Plot p = SelectedPlot(expensePlot); decimal quantity = Number(expenseQuantity.Text), rate = Number(expenseRate.Text), amount = quantity * rate;
            if (p == null || string.IsNullOrWhiteSpace(expenseMaterial.Text) || quantity <= 0 || rate <= 0)
            { MessageBox.Show("Please select a plot and enter material, quantity and a valid rate.", "Check Details", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            Expense item = data.Expenses.FirstOrDefault(x => x.Id == editingExpenseId);
            if (item == null) { item = new Expense(); data.Expenses.Add(item); }
            item.PlotId = p.Id; item.Date = expenseDate.Value.Date;
            item.Category = "Material"; item.Material = expenseMaterial.Text.Trim(); item.Unit = Convert.ToString(expenseUnit.SelectedItem);
            item.Quantity = quantity; item.Rate = rate; item.Description = expenseDescription.Text.Trim(); item.Amount = amount;
            SaveAndRefresh("Expense saved successfully."); ClearExpenseForm(null, null);
        }

        private void SaveSale(object sender, EventArgs e)
        {
            Plot p = SelectedPlot(salePlot); decimal marla = Number(saleMarla.Text), rate = Number(saleRate.Text);
            if (p == null || marla <= 0 || rate < 0)
            { MessageBox.Show("Please select a plot and enter valid marla and sale rate.", "Check Details", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            decimal available = p.TotalMarla - SoldMarla(p.Id, editingSaleId);
            if (marla > available)
            { MessageBox.Show("Only " + Num(available) + " marla is available in this plot.", "Not Enough Marla", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            Sale item = data.Sales.FirstOrDefault(x => x.Id == editingSaleId);
            if (item == null) { item = new Sale(); data.Sales.Add(item); }
            item.PlotId = p.Id; item.Date = saleDate.Value.Date; item.Buyer = saleBuyer.Text.Trim();
            item.MarlaSold = marla; item.RatePerMarla = rate; item.TotalPrice = marla * rate; item.Notes = saleNotes.Text.Trim();
            SaveAndRefresh("Sale saved successfully."); ClearSaleForm(null, null);
        }

        private void DeletePlot(object sender, EventArgs e)
        {
            Plot p = data.Plots.FirstOrDefault(x => x.Id == editingPlotId);
            if (p == null) { MessageBox.Show("Select a plot from the table first."); return; }
            int expenses = data.Expenses.Count(x => x.PlotId == p.Id), sales = data.Sales.Count(x => x.PlotId == p.Id);
            string warning = "Delete plot '" + p.Name + "'?\n\nThis will also delete " + expenses + " expense(s) and " + sales + " sale(s).";
            if (MessageBox.Show(warning, "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            data.Expenses.RemoveAll(x => x.PlotId == p.Id); data.Sales.RemoveAll(x => x.PlotId == p.Id);
            data.Investors.RemoveAll(x => x.PlotId == p.Id); data.Plots.Remove(p);
            SaveAndRefresh("Plot deleted."); ClearPlotForm(null, null);
        }
        private void DeleteExpense(object sender, EventArgs e)
        {
            Expense item = data.Expenses.FirstOrDefault(x => x.Id == editingExpenseId);
            if (item == null) { MessageBox.Show("Select an expense from the table first."); return; }
            if (MessageBox.Show("Delete this expense?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            data.Expenses.Remove(item); SaveAndRefresh("Expense deleted."); ClearExpenseForm(null, null);
        }
        private void DeleteSale(object sender, EventArgs e)
        {
            Sale item = data.Sales.FirstOrDefault(x => x.Id == editingSaleId);
            if (item == null) { MessageBox.Show("Select a sale from the table first."); return; }
            if (MessageBox.Show("Delete this sale?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            data.Sales.Remove(item); SaveAndRefresh("Sale deleted."); ClearSaleForm(null, null);
        }

        private void LoadSelectedPlot()
        {
            if (plotGrid.CurrentRow == null) return;
            Plot p = data.Plots.FirstOrDefault(x => x.Id == Convert.ToString(plotGrid.CurrentRow.Tag)); if (p == null) return;
            editingPlotId = p.Id; plotName.Text = p.Name; plotLocation.Text = p.Location; plotDate.Value = p.PurchaseDate;
            plotMarla.Text = Num(p.TotalMarla); plotRate.Text = Num(p.RatePerMarla); plotSeller.Text = p.Seller; plotNotes.Text = p.Notes;
        }
        private void LoadSelectedExpense()
        {
            if (expenseGrid.CurrentRow == null) return;
            Expense item = data.Expenses.FirstOrDefault(x => x.Id == Convert.ToString(expenseGrid.CurrentRow.Tag)); if (item == null) return;
            editingExpenseId = item.Id; SelectChoice(expensePlot, item.PlotId); expenseDate.Value = item.Date;
            expenseMaterial.Text = string.IsNullOrEmpty(item.Material) ? item.Category : item.Material;
            expenseUnit.SelectedItem = string.IsNullOrEmpty(item.Unit) ? "Other" : item.Unit; if (expenseUnit.SelectedIndex < 0) expenseUnit.SelectedIndex = expenseUnit.Items.Count - 1;
            expenseQuantity.Text = Num(item.Quantity <= 0 ? 1 : item.Quantity); expenseRate.Text = Num(item.Rate <= 0 ? item.Amount : item.Rate);
            expenseDescription.Text = item.Description; UpdateExpenseTotal();
        }
        private void LoadSelectedSale()
        {
            if (saleGrid.CurrentRow == null) return;
            Sale item = data.Sales.FirstOrDefault(x => x.Id == Convert.ToString(saleGrid.CurrentRow.Tag)); if (item == null) return;
            editingSaleId = item.Id; SelectChoice(salePlot, item.PlotId); saleDate.Value = item.Date; saleBuyer.Text = item.Buyer;
            saleMarla.Text = Num(item.MarlaSold); saleRate.Text = Num(item.RatePerMarla); saleNotes.Text = item.Notes; UpdateSaleAvailable();
        }
        private void SelectChoice(ComboBox combo, string id)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                PlotChoice choice = combo.Items[i] as PlotChoice;
                if (choice != null && choice.Id == id) { combo.SelectedIndex = i; return; }
            }
        }

        private void ClearPlotForm(object sender, EventArgs e)
        { editingPlotId = null; plotName.Clear(); plotLocation.Clear(); plotDate.Value = DateTime.Today; plotMarla.Clear(); plotRate.Clear(); plotSeller.Clear(); plotNotes.Clear(); plotTotal.Text = Money(0); plotGrid.ClearSelection(); }
        private void ClearExpenseForm(object sender, EventArgs e)
        { editingExpenseId = null; if (expensePlot.Items.Count > 0) expensePlot.SelectedIndex = 0; expenseDate.Value = DateTime.Today; expenseMaterial.Clear(); expenseUnit.SelectedIndex = 0; expenseQuantity.Clear(); expenseRate.Clear(); expenseDescription.Clear(); expenseAmount.Text = Money(0); expenseGrid.ClearSelection(); }
        private void ClearSaleForm(object sender, EventArgs e)
        { editingSaleId = null; if (salePlot.Items.Count > 0) salePlot.SelectedIndex = 0; saleDate.Value = DateTime.Today; saleBuyer.Clear(); saleMarla.Clear(); saleRate.Clear(); saleNotes.Clear(); saleTotal.Text = Money(0); saleGrid.ClearSelection(); UpdateSaleAvailable(); }

        private void SaveAndRefresh(string message)
        {
            try { store.Save(data); RefreshEverything(); }
            catch (Exception ex) { MessageBox.Show("Could not save data:\n" + ex.Message, "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!string.IsNullOrEmpty(message)) MessageBox.Show(message, "Smart Khata", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void TrySave()
        {
            try { store.Save(data); } catch (Exception ex) { MessageBox.Show("Could not save data:\n" + ex.Message, "Save Error"); }
        }

        private void RefreshEverything()
        {
            RefreshChoices(); RefreshPlotGrid(); RefreshExpenseGrid(); RefreshSaleGrid();
            RefreshInvestorModule(); RefreshWalletModule(); RefreshDashboard(); RefreshReport(); RefreshSettingsScreen(); UpdateSaleAvailable();
        }
        private void RefreshChoices()
        {
            string expenseId = (expensePlot == null || expensePlot.SelectedItem == null) ? null : ((PlotChoice)expensePlot.SelectedItem).Id;
            string saleId = (salePlot == null || salePlot.SelectedItem == null) ? null : ((PlotChoice)salePlot.SelectedItem).Id;
            string filterId = (expenseFilter == null || expenseFilter.SelectedItem == null) ? "" : ((PlotChoice)expenseFilter.SelectedItem).Id;
            if (expensePlot != null) expensePlot.Items.Clear(); if (salePlot != null) salePlot.Items.Clear(); if (expenseFilter != null) expenseFilter.Items.Clear();
            if (expenseFilter != null) expenseFilter.Items.Add(new PlotChoice { Id = "", Name = "All Plots" });
            foreach (Plot p in data.Plots.OrderBy(x => x.Name))
            {
                if (expensePlot != null) expensePlot.Items.Add(new PlotChoice { Id = p.Id, Name = p.Name });
                if (salePlot != null) salePlot.Items.Add(new PlotChoice { Id = p.Id, Name = p.Name });
                if (expenseFilter != null) expenseFilter.Items.Add(new PlotChoice { Id = p.Id, Name = p.Name });
            }
            if (expensePlot != null) { SelectChoice(expensePlot, expenseId); if (expensePlot.SelectedIndex < 0 && expensePlot.Items.Count > 0) expensePlot.SelectedIndex = 0; }
            if (salePlot != null) { SelectChoice(salePlot, saleId); if (salePlot.SelectedIndex < 0 && salePlot.Items.Count > 0) salePlot.SelectedIndex = 0; }
            if (expenseFilter != null) { SelectChoice(expenseFilter, filterId); if (expenseFilter.SelectedIndex < 0) expenseFilter.SelectedIndex = 0; }
        }
        private void RefreshPlotGrid()
        {
            plotGrid.Rows.Clear();
            foreach (Plot p in data.Plots.OrderByDescending(x => x.PurchaseDate))
            {
                int i = plotGrid.Rows.Add(p.Name, p.Location, p.PurchaseDate.ToString("dd-MMM-yyyy"), Num(p.TotalMarla), Money(p.RatePerMarla), Money(p.TotalPrice), p.Seller, p.Notes);
                plotGrid.Rows[i].Tag = p.Id;
            }
            plotGrid.ClearSelection();
        }
        private void RefreshExpenseGrid()
        {
            if (expenseGrid == null) return;
            string id = ""; PlotChoice c = expenseFilter == null ? null : expenseFilter.SelectedItem as PlotChoice; if (c != null) id = c.Id;
            expenseGrid.Rows.Clear();
            IEnumerable<Expense> list = data.Expenses; if (!string.IsNullOrEmpty(id)) list = list.Where(x => x.PlotId == id);
            foreach (Expense item in list.OrderByDescending(x => x.Date))
            {
                string material = string.IsNullOrEmpty(item.Material) ? item.Category : item.Material;
                decimal qty = item.Quantity <= 0 ? 1 : item.Quantity; decimal rate = item.Rate <= 0 ? item.Amount : item.Rate;
                int i = expenseGrid.Rows.Add(PlotName(item.PlotId), item.Date.ToString("dd-MMM-yyyy"), material, item.Unit, Num(qty), Money(rate), Money(item.Amount), item.Description);
                expenseGrid.Rows[i].Tag = item.Id;
            }
            expenseGrid.ClearSelection();
        }
        private void RefreshSaleGrid()
        {
            saleGrid.Rows.Clear();
            foreach (Sale item in data.Sales.OrderByDescending(x => x.Date))
            {
                int i = saleGrid.Rows.Add(PlotName(item.PlotId), item.Date.ToString("dd-MMM-yyyy"), item.Buyer, Num(item.MarlaSold), Money(item.RatePerMarla), Money(item.TotalPrice), item.Notes);
                saleGrid.Rows[i].Tag = item.Id;
            }
            saleGrid.ClearSelection();
        }
        private void RefreshDashboard()
        {
            decimal purchases = data.Plots.Sum(x => x.TotalPrice), expenses = data.Expenses.Sum(x => x.Amount), sales = data.Sales.Sum(x => x.TotalPrice);
            purchaseCard.Text = "TOTAL PURCHASE\r\n" + Money(purchases); expenseCard.Text = "TOTAL EXPENSE\r\n" + Money(expenses);
            saleCard.Text = "TOTAL SALES\r\n" + Money(sales); balanceCard.Text = "NET CASH POSITION\r\n" + Money(sales - purchases - expenses);
            investorCard.Text = "TOTAL INVESTMENT\r\n" + Money(data.Investors.Sum(x => x.Amount));
            walletCard.Text = "WALLET BALANCE\r\n" + Money(TotalWalletBalance());
            dashboardGrid.Rows.Clear();
            foreach (Plot p in data.Plots.OrderBy(x => x.Name))
            {
                decimal exp = data.Expenses.Where(x => x.PlotId == p.Id).Sum(x => x.Amount);
                decimal sold = data.Sales.Where(x => x.PlotId == p.Id).Sum(x => x.MarlaSold);
                decimal sale = data.Sales.Where(x => x.PlotId == p.Id).Sum(x => x.TotalPrice);
                dashboardGrid.Rows.Add(p.Name, Num(p.TotalMarla), Money(p.TotalPrice), Money(exp), Num(sold), Money(sale), Num(p.TotalMarla - sold), Money(sale - p.TotalPrice - exp));
            }
            dashboardGrid.ClearSelection();
        }

        private void BackupData()
        {
            TrySave(); SaveFileDialog dialog = new SaveFileDialog { Filter = "Smart Khata Backup (*.xml)|*.xml", FileName = "SmartKhata_Backup_" + DateTime.Now.ToString("yyyyMMdd") + ".xml" };
            if (dialog.ShowDialog() != DialogResult.OK) return;
            try { store.Backup(dialog.FileName); MessageBox.Show("Backup created successfully."); }
            catch (Exception ex) { MessageBox.Show("Backup failed:\n" + ex.Message, "Backup Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void RestoreData()
        {
            OpenFileDialog dialog = new OpenFileDialog { Filter = "Smart Khata Backup (*.xml)|*.xml" };
            if (dialog.ShowDialog() != DialogResult.OK) return;
            if (MessageBox.Show("Replace current data with this backup?", "Restore Backup", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { data = store.Restore(dialog.FileName); RefreshEverything(); ClearPlotForm(null, null); ClearExpenseForm(null, null); ClearSaleForm(null, null); ApplyTheme(); MessageBox.Show("Backup restored successfully."); }
            catch (Exception ex) { MessageBox.Show("Restore failed:\n" + ex.Message, "Restore Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void ExportCsv()
        {
            SaveFileDialog dialog = new SaveFileDialog { Filter = "CSV File (*.csv)|*.csv", FileName = "SmartKhata_Report_" + DateTime.Now.ToString("yyyyMMdd") + ".csv" };
            if (dialog.ShowDialog() != DialogResult.OK) return;
            try { store.ExportCsv(data, dialog.FileName, PlotName); MessageBox.Show("CSV report exported successfully."); }
            catch (Exception ex) { MessageBox.Show("Export failed:\n" + ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
