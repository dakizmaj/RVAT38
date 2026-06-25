using System;
using System.Collections.Generic;
using System.ServiceModel;
using PharmacyApp.WcfService.Models;

namespace PharmacyApp.WcfService.Contracts
{
    [ServiceContract]
    public interface IPharmacyService
    {
        [OperationContract]
        List<Medication> GetAllMedications();

        [OperationContract]
        List<StockRecord> GetAllStockRecords();

        [OperationContract]
        List<StockRecord> GetStockRecordsByMedicationAndMonth(Guid medicationId, int month, int year);

        [OperationContract]
        void UpdateData(List<Medication> medications, List<StockRecord> stockRecords);
    }
}