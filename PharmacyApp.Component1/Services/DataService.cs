using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using PharmacyApp.Component1.Interfaces;
using PharmacyApp.Component1.Models;

namespace PharmacyApp.Component1.Services
{
    public class DataService : IDataService
    {
        private readonly string _medicationsFile = "medications.json";
        private readonly string _stockRecordsFile = "stockrecords.json";

        // Fiksni GUID-ovi za default lekove
        private static readonly System.Guid BrufenId = new System.Guid("11111111-1111-1111-1111-111111111111");
        private static readonly System.Guid AmoksicilinId = new System.Guid("22222222-2222-2222-2222-222222222222");
        private static readonly System.Guid VitaminCId = new System.Guid("33333333-3333-3333-3333-333333333333");

        public List<Medication> LoadMedications()
        {
            if (!File.Exists(_medicationsFile))
                return GetDefaultMedications();

            string json = File.ReadAllText(_medicationsFile);
            List<Medication> medications = JsonConvert.DeserializeObject<List<Medication>>(json);

            if (medications == null || medications.Count == 0)
                return GetDefaultMedications();

            return medications;
        }

        public void SaveMedications(List<Medication> medications)
        {
            string json = JsonConvert.SerializeObject(medications, Formatting.Indented);
            File.WriteAllText(_medicationsFile, json);
        }

        public List<StockRecord> LoadStockRecords()
        {
            if (!File.Exists(_stockRecordsFile))
                return GetDefaultStockRecords();

            string json = File.ReadAllText(_stockRecordsFile);
            List<StockRecord> records = JsonConvert.DeserializeObject<List<StockRecord>>(json);

            if (records == null || records.Count == 0)
                return GetDefaultStockRecords();

            return records;
        }

        public void SaveStockRecords(List<StockRecord> stockRecords)
        {
            string json = JsonConvert.SerializeObject(stockRecords, Formatting.Indented);
            File.WriteAllText(_stockRecordsFile, json);
        }

        private List<Medication> GetDefaultMedications()
        {
            return new List<Medication>
            {
                new Medication { Id = BrufenId, Name = "Brufen", Manufacturer = "Abbott", ActiveIngredient = "Ibuprofen", Category = "Analgetik", RequiresPrescription = false },
                new Medication { Id = AmoksicilinId, Name = "Amoksicilin", Manufacturer = "Hemofarm", ActiveIngredient = "Amoxicillin", Category = "Antibiotik", RequiresPrescription = true },
                new Medication { Id = VitaminCId, Name = "Vitamin C", Manufacturer = "Galenika", ActiveIngredient = "Ascorbic Acid", Category = "Vitamin", RequiresPrescription = false }
            };
        }

        private List<StockRecord> GetDefaultStockRecords()
        {
            return new List<StockRecord>
            {
                new StockRecord { Id = new System.Guid("44444444-4444-4444-4444-444444444444"), MedicationId = BrufenId, QuantityAvailable = 100, PricePerUnit = 850.0, State = StockState.Sufficient },
                new StockRecord { Id = new System.Guid("55555555-5555-5555-5555-555555555555"), MedicationId = AmoksicilinId, QuantityAvailable = 8, PricePerUnit = 1200.0, State = StockState.Low },
                new StockRecord { Id = new System.Guid("66666666-6666-6666-6666-666666666666"), MedicationId = VitaminCId, QuantityAvailable = 3, PricePerUnit = 300.0, State = StockState.Critical }
            };
        }
    }
}