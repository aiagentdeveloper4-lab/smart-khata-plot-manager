using System;
using System.Collections.Generic;

namespace SmartKhataPlotManager
{
    [Serializable]
    public class Plot
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal TotalMarla { get; set; }
        public decimal RatePerMarla { get; set; }
        public decimal TotalPrice { get; set; }
        public int PlannedUnits { get; set; }
        public string WalletId { get; set; }
        public decimal PaidAmount { get; set; }
        public string WalletEntryId { get; set; }
        public string Seller { get; set; }
        public string Notes { get; set; }

        public Plot()
        {
            Id = Guid.NewGuid().ToString("N");
            Name = "";
            Location = "";
            PurchaseDate = DateTime.Today;
            Seller = "";
            Notes = "";
            PlannedUnits = 1;
            WalletId = "";
            WalletEntryId = "";
        }
    }

    [Serializable]
    public class Expense
    {
        public string Id { get; set; }
        public string PlotId { get; set; }
        public DateTime Date { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string Material { get; set; }
        public string Unit { get; set; }
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
        public string UnitName { get; set; }
        public string WalletId { get; set; }
        public string WalletEntryId { get; set; }

        public Expense()
        {
            Id = Guid.NewGuid().ToString("N");
            PlotId = "";
            Date = DateTime.Today;
            Category = "Other";
            Description = "";
            Material = "";
            Unit = "Nos";
            UnitName = "";
            WalletId = "";
            WalletEntryId = "";
        }
    }

    [Serializable]
    public class Investor
    {
        public string Id { get; set; }
        public string PlotId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Notes { get; set; }
        public string WalletId { get; set; }
        public string WalletEntryId { get; set; }

        public Investor()
        {
            Id = Guid.NewGuid().ToString("N"); PlotId = ""; Name = ""; Phone = "";
            Date = DateTime.Today; Notes = ""; WalletId = ""; WalletEntryId = "";
        }
    }

    [Serializable]
    public class Wallet
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public decimal OpeningBalance { get; set; }

        public Wallet()
        {
            Id = Guid.NewGuid().ToString("N"); Name = ""; Type = "Cash";
        }
    }

    [Serializable]
    public class WalletEntry
    {
        public string Id { get; set; }
        public string WalletId { get; set; }
        public DateTime Date { get; set; }
        public string EntryType { get; set; }
        public decimal Amount { get; set; }
        public string Reference { get; set; }
        public string Notes { get; set; }

        public WalletEntry()
        {
            Id = Guid.NewGuid().ToString("N"); WalletId = ""; Date = DateTime.Today;
            EntryType = "Deposit"; Reference = ""; Notes = "";
        }
    }

    [Serializable]
    public class UserSettings
    {
        public string Theme { get; set; }
        public string LogoPath { get; set; }
        public string BusinessName { get; set; }

        public UserSettings() { Theme = "Green & White"; LogoPath = ""; BusinessName = "AL ARAB CONSTRUCTION"; }
    }

    [Serializable]
    public class Sale
    {
        public string Id { get; set; }
        public string PlotId { get; set; }
        public DateTime Date { get; set; }
        public string Buyer { get; set; }
        public decimal MarlaSold { get; set; }
        public decimal RatePerMarla { get; set; }
        public decimal TotalPrice { get; set; }
        public string Notes { get; set; }
        public string UnitName { get; set; }
        public decimal ReceivedAmount { get; set; }
        public string WalletId { get; set; }
        public string WalletEntryId { get; set; }

        public Sale()
        {
            Id = Guid.NewGuid().ToString("N");
            PlotId = "";
            Date = DateTime.Today;
            Buyer = "";
            Notes = "";
            UnitName = "";
            WalletId = "";
            WalletEntryId = "";
        }
    }

    [Serializable]
    public class AppData
    {
        public List<Plot> Plots { get; set; }
        public List<Expense> Expenses { get; set; }
        public List<Sale> Sales { get; set; }
        public List<Investor> Investors { get; set; }
        public List<Wallet> Wallets { get; set; }
        public List<WalletEntry> WalletEntries { get; set; }
        public UserSettings Settings { get; set; }

        public AppData()
        {
            Plots = new List<Plot>();
            Expenses = new List<Expense>();
            Sales = new List<Sale>();
            Investors = new List<Investor>();
            Wallets = new List<Wallet>();
            WalletEntries = new List<WalletEntry>();
            Settings = new UserSettings();
        }

        public void Normalize()
        {
            if (Plots == null) Plots = new List<Plot>();
            if (Expenses == null) Expenses = new List<Expense>();
            if (Sales == null) Sales = new List<Sale>();
            if (Investors == null) Investors = new List<Investor>();
            if (Wallets == null) Wallets = new List<Wallet>();
            if (WalletEntries == null) WalletEntries = new List<WalletEntry>();
            if (Settings == null) Settings = new UserSettings();
        }
    }

    public class PlotChoice
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public override string ToString() { return Name; }
    }
}
