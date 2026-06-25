using System;
using System.Collections.Generic;
using System.Linq;

namespace PharmacyApp.Component2.Services
{
    public class PharmacyClientService
    {
        private readonly PharmacyServiceReference.PharmacyServiceClient _client;

        public PharmacyClientService()
        {
            _client = new PharmacyServiceReference.PharmacyServiceClient();
        }

        public List<Models.Medication> GetAllMedications()
        {
            PharmacyServiceReference.Medication[] result = _client.GetAllMedications();
            return result.Select(m => new Models.Medication
            {
                Id = m.Id,
                Name = m.Name,
                Manufacturer = m.Manufacturer,
                ActiveIngredient = m.ActiveIngredient,
                Category = m.Category,
                RequiresPrescription = m.RequiresPrescription
            }).ToList();
        }

        public List<Models.StockRecord> GetAllStockRecords()
        {
            PharmacyServiceReference.StockRecord[] result = _client.GetAllStockRecords();
            return result.Select(r => new Models.StockRecord
            {
                Id = r.Id,
                MedicationId = r.MedicationId,
                RecordedAt = r.RecordedAt,
                QuantityAvailable = r.QuantityAvailable,
                PricePerUnit = r.PricePerUnit,
                State = (Models.StockState)(int)r.State
            }).ToList();
        }

        public List<Models.StockRecord> GetStockRecordsByMedicationAndMonth(Guid medicationId, int month, int year)
        {
            PharmacyServiceReference.StockRecord[] result = _client.GetStockRecordsByMedicationAndMonth(medicationId, month, year);
            return result.Select(r => new Models.StockRecord
            {
                Id = r.Id,
                MedicationId = r.MedicationId,
                RecordedAt = r.RecordedAt,
                QuantityAvailable = r.QuantityAvailable,
                PricePerUnit = r.PricePerUnit,
                State = (Models.StockState)(int)r.State
            }).ToList();
        }
    }
}