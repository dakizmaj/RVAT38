using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using PharmacyApp.WcfService.Contracts;
using PharmacyApp.WcfService.Models;

namespace PharmacyApp.WcfService.Services
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.Single)]
    public class PharmacyService : IPharmacyService
    {
        private List<Medication> _medications;
        private List<StockRecord> _stockRecords;

        public PharmacyService()
        {
            _medications = GetDefaultMedications();
            _stockRecords = GetDefaultStockRecords();
        }

        public List<Medication> GetAllMedications()
        {
            return _medications;
        }

        public List<StockRecord> GetAllStockRecords()
        {
            return _stockRecords;
        }

        public List<StockRecord> GetStockRecordsByMedicationAndMonth(Guid medicationId, int month, int year)
        {
            return _stockRecords
                .Where(r => r.MedicationId == medicationId
                    && r.RecordedAt.Month == month
                    && r.RecordedAt.Year == year)
                .ToList();
        }

        public void UpdateData(List<Medication> medications, List<StockRecord> stockRecords)
        {
            _medications = medications;
            _stockRecords = stockRecords;
        }

        private List<Medication> GetDefaultMedications()
        {
            return new List<Medication>
            {
                new Medication { Id = Guid.NewGuid(), Name = "Brufen", Manufacturer = "Abbott", ActiveIngredient = "Ibuprofen", Category = "Analgetik", RequiresPrescription = false },
                new Medication { Id = Guid.NewGuid(), Name = "Amoksicilin", Manufacturer = "Hemofarm", ActiveIngredient = "Amoxicillin", Category = "Antibiotik", RequiresPrescription = true },
                new Medication { Id = Guid.NewGuid(), Name = "Vitamin C", Manufacturer = "Galenika", ActiveIngredient = "Ascorbic Acid", Category = "Vitamin", RequiresPrescription = false }
            };
        }

        private List<StockRecord> GetDefaultStockRecords()
        {
            List<Medication> meds = _medications;
            return new List<StockRecord>
            {
                new StockRecord { Id = Guid.NewGuid(), MedicationId = meds[0].Id, RecordedAt = DateTime.Now, QuantityAvailable = 100, PricePerUnit = 850.0, State = StockState.Sufficient },
                new StockRecord { Id = Guid.NewGuid(), MedicationId = meds[1].Id, RecordedAt = DateTime.Now, QuantityAvailable = 8, PricePerUnit = 1200.0, State = StockState.Low },
                new StockRecord { Id = Guid.NewGuid(), MedicationId = meds[2].Id, RecordedAt = DateTime.Now, QuantityAvailable = 3, PricePerUnit = 300.0, State = StockState.Critical }
            };
        }
    }
}