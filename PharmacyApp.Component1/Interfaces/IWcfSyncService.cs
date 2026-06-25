using System.Collections.Generic;
using PharmacyApp.Component1.Models;

namespace PharmacyApp.Component1.Interfaces
{
    public interface IWcfSyncService
    {
        void SyncData(List<Medication> medications, List<StockRecord> stockRecords);
    }
}