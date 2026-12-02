using System;
using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace SmartKhataPlotManager
{
    public class DataStore
    {
        private readonly XmlSerializer serializer = new XmlSerializer(typeof(AppData));
        public string DataDirectory { get; private set; }
        public string DataFile { get; private set; }

        public DataStore()
        {
            DataDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SmartKhataPlotManager");
            DataFile = Path.Combine(DataDirectory, "smart_khata_data.xml");
            Directory.CreateDirectory(DataDirectory);
        }

        public AppData Load()
        {
            if (!File.Exists(DataFile)) return new AppData();
            try
            {
                using (FileStream stream = File.OpenRead(DataFile))
                {
                    AppData loaded = (AppData)serializer.Deserialize(stream);
                    loaded.Normalize();
                    return loaded;
                }
            }
            catch (Exception ex)
            {
                string broken = Path.Combine(DataDirectory,
                    "smart_khata_data_broken_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xml");
                try { File.Copy(DataFile, broken, true); } catch { }
                throw new InvalidOperationException(
                    "Data file could not be opened. A safety copy was created.\n\n" + ex.Message, ex);
            }
        }

        public void Save(AppData data)
        {
            Directory.CreateDirectory(DataDirectory);
            string temporary = DataFile + ".tmp";
            using (FileStream stream = File.Create(temporary))
                serializer.Serialize(stream, data);

            if (File.Exists(DataFile))
            {
                string backup = DataFile + ".bak";
                File.Copy(DataFile, backup, true);
                File.Delete(DataFile);
            }
            File.Move(temporary, DataFile);
        }

        public void Backup(string destination)
        {
            if (!File.Exists(DataFile)) Save(new AppData());
            File.Copy(DataFile, destination, true);
        }

        public AppData Restore(string source)
        {
            AppData restored;
            using (FileStream stream = File.OpenRead(source))
                restored = (AppData)serializer.Deserialize(stream);
            restored.Normalize();
            Save(restored);
            return restored;
        }

        public static string Csv(string value)
        {
            value = value ?? "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        public void ExportCsv(AppData data, string destination, Func<string, string> plotName)
        {
            StringBuilder text = new StringBuilder();
            text.AppendLine("AL ARAB CONSTRUCTION - PLOT PURCHASES");
            text.AppendLine("Plot,Location,Purchase Date,Marla,Rate Per Marla,Total Price,Seller,Notes");
            foreach (Plot p in data.Plots)
                text.AppendLine(string.Join(",", new string[] {
                    Csv(p.Name), Csv(p.Location), Csv(p.PurchaseDate.ToString("yyyy-MM-dd")),
                    p.TotalMarla.ToString(), p.RatePerMarla.ToString(), p.TotalPrice.ToString(),
                    Csv(p.Seller), Csv(p.Notes) }));

            text.AppendLine();
            text.AppendLine("EXPENSES");
            text.AppendLine("Plot,Date,Category,Description,Amount");
            foreach (Expense e in data.Expenses)
                text.AppendLine(string.Join(",", new string[] {
                    Csv(plotName(e.PlotId)), Csv(e.Date.ToString("yyyy-MM-dd")), Csv(e.Category),
                    Csv(e.Description), e.Amount.ToString() }));

            text.AppendLine();
            text.AppendLine("SALES");
            text.AppendLine("Plot,Date,Buyer,Marla Sold,Rate Per Marla,Total Price,Notes");
            foreach (Sale s in data.Sales)
                text.AppendLine(string.Join(",", new string[] {
                    Csv(plotName(s.PlotId)), Csv(s.Date.ToString("yyyy-MM-dd")), Csv(s.Buyer),
                    s.MarlaSold.ToString(), s.RatePerMarla.ToString(), s.TotalPrice.ToString(), Csv(s.Notes) }));

            text.AppendLine();
            text.AppendLine("INVESTORS");
            text.AppendLine("Plot,Investor,Phone,Date,Amount,Notes");
            foreach (Investor i in data.Investors)
                text.AppendLine(string.Join(",", new string[] { Csv(plotName(i.PlotId)), Csv(i.Name), Csv(i.Phone), Csv(i.Date.ToString("yyyy-MM-dd")), i.Amount.ToString(), Csv(i.Notes) }));

            text.AppendLine();
            text.AppendLine("WALLETS");
            text.AppendLine("Wallet,Type,Opening Balance");
            foreach (Wallet w in data.Wallets)
                text.AppendLine(string.Join(",", new string[] { Csv(w.Name), Csv(w.Type), w.OpeningBalance.ToString() }));

            text.AppendLine();
            text.AppendLine("WALLET LEDGER");
            text.AppendLine("Wallet,Date,Type,Amount,Reference,Notes");
            foreach (WalletEntry entry in data.WalletEntries)
            {
                Wallet wallet = data.Wallets.Find(w => w.Id == entry.WalletId);
                text.AppendLine(string.Join(",", new string[] { Csv(wallet == null ? "Deleted" : wallet.Name), Csv(entry.Date.ToString("yyyy-MM-dd")), Csv(entry.EntryType), entry.Amount.ToString(), Csv(entry.Reference), Csv(entry.Notes) }));
            }

            File.WriteAllText(destination, text.ToString(), new UTF8Encoding(true));
        }
    }
}
