using System.Collections.Generic;
using System.IO;
using System.Text;
using PharmacyApp.Component2.Models;

namespace PharmacyApp.Component2.Services
{
    public class CsvExportService
    {
        public void Export(string filePath, Dictionary<string, List<StockRecord>> data)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Kljuc,MedicationId,RecordedAt,Quantity,Price,State");

            foreach (KeyValuePair<string, List<StockRecord>> entry in data)
            {
                foreach (StockRecord record in entry.Value)
                {
                    sb.AppendLine(string.Format("{0},{1},{2},{3},{4},{5}",
                        entry.Key,
                        record.MedicationId,
                        record.RecordedAt.ToString("dd.MM.yyyy HH:mm"),
                        record.QuantityAvailable,
                        record.PricePerUnit,
                        record.State));
                }
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }
    }
}