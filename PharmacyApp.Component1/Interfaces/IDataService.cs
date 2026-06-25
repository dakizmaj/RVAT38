using System.Collections.Generic;
using PharmacyApp.Component1.Models;

namespace PharmacyApp.Component1.Interfaces
{
    public interface IDataService
    {
        List<Medication> LoadMedications();
        void SaveMedications(List<Medication> medications);
        List<StockRecord> LoadStockRecords();
        void SaveStockRecords(List<StockRecord> stockRecords);
    }
}