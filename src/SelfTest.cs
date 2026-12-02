using System;
using System.IO;
using System.Xml.Serialization;

namespace SmartKhataPlotManager
{
    public static class SelfTest
    {
        public static int Run()
        {
            Plot plot = new Plot { Name = "Test Project", TotalMarla = 10.5m, RatePerMarla = 200000m, PlannedUnits = 2, PaidAmount = 1500000m };
            plot.TotalPrice = plot.TotalMarla * plot.RatePerMarla;
            Sale sale = new Sale { PlotId = plot.Id, UnitName = "House A", MarlaSold = 2.5m, RatePerMarla = 250000m, ReceivedAmount = 500000m };
            sale.TotalPrice = sale.MarlaSold * sale.RatePerMarla;
            Expense expense = new Expense { PlotId = plot.Id, UnitName = "House A", Material = "Cement", Unit = "Bag", Quantity = 25m, Rate = 2000m, Amount = 50000m };
            Investor investor = new Investor { PlotId = plot.Id, Name = "Test Investor", Amount = 1050000m };
            Wallet wallet = new Wallet { Name = "Cash", OpeningBalance = 100000m };
            WalletEntry deposit = new WalletEntry { WalletId = wallet.Id, EntryType = "Deposit", Amount = 25000m };
            WalletEntry withdrawal = new WalletEntry { WalletId = wallet.Id, EntryType = "Withdrawal", Amount = 10000m };
            AppData data = new AppData(); data.Plots.Add(plot); data.Sales.Add(sale); data.Expenses.Add(expense);
            data.Investors.Add(investor); data.Wallets.Add(wallet); data.WalletEntries.Add(deposit); data.WalletEntries.Add(withdrawal);
            if (plot.TotalPrice != 2100000m) return 10;
            if (sale.TotalPrice != 625000m) return 11;
            if (plot.TotalMarla - sale.MarlaSold != 8m) return 12;
            if (sale.TotalPrice - plot.TotalPrice - expense.Amount != -1525000m) return 13;
            if (expense.Quantity * expense.Rate != expense.Amount) return 16;
            decimal totalProjectCost = plot.TotalPrice + expense.Amount;
            decimal fundingShare = investor.Amount / totalProjectCost;
            if (fundingShare <= 0.48m || fundingShare >= 0.49m) return 17;
            if (wallet.OpeningBalance + deposit.Amount - withdrawal.Amount != 115000m) return 18;
            if (plot.PlannedUnits != 2 || sale.UnitName != "House A" || sale.TotalPrice - sale.ReceivedAmount != 125000m) return 20;
            decimal projectInvestment = plot.TotalPrice + expense.Amount;
            decimal houseMinimum = plot.TotalPrice / plot.PlannedUnits + expense.Amount;
            if (projectInvestment != 2150000m) return 22;
            if (houseMinimum != 1100000m || sale.TotalPrice - houseMinimum != -475000m) return 23;
            decimal investorUsed = Math.Min(investor.Amount, totalProjectCost);
            decimal investorLandUsed = Math.Min(investorUsed, plot.TotalPrice);
            decimal investorExpenseUsed = Math.Min(Math.Max(0, investorUsed - investorLandUsed), expense.Amount);
            decimal investorProfit = (sale.TotalPrice - houseMinimum) * fundingShare;
            if (investorUsed != investor.Amount || investor.Amount - investorUsed != 0 || Math.Abs(investorLandUsed + investorExpenseUsed - investorUsed) > 0.01m) return 24;
            if (investorProfit < -232100m || investorProfit > -231900m) return 25;
            decimal largerInvestment = 2125000m, largerLandUsed = Math.Min(largerInvestment, plot.TotalPrice), largerExpenseUsed = Math.Min(largerInvestment - largerLandUsed, expense.Amount);
            if (largerLandUsed != 2100000m || largerExpenseUsed != 25000m) return 26;
            string file = Path.Combine(Path.GetTempPath(), "SmartKhata_self_test.xml");
            XmlSerializer serializer = new XmlSerializer(typeof(AppData));
            using (FileStream stream = File.Create(file)) serializer.Serialize(stream, data);
            AppData loaded; using (FileStream stream = File.OpenRead(file)) loaded = (AppData)serializer.Deserialize(stream);
            try { File.Delete(file); } catch { }
            if (loaded.Plots.Count != 1 || loaded.Sales.Count != 1 || loaded.Expenses.Count != 1) return 14;
            if (loaded.Plots[0].TotalPrice != 2100000m) return 15;
            if (loaded.Investors.Count != 1 || loaded.Investors[0].Amount != 1050000m || loaded.Wallets.Count != 1 || loaded.WalletEntries.Count != 2) return 19;
            if (loaded.Plots[0].PlannedUnits != 2 || loaded.Sales[0].UnitName != "House A" || loaded.Expenses[0].UnitName != "House A") return 21;
            return 0;
        }
    }
}
