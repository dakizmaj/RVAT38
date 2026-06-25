using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Threading.Tasks;
using PharmacyApp.Component1.Interfaces;
using PharmacyApp.Component1.Models;
using PharmacyApp.WcfService.Contracts;

namespace PharmacyApp.Component1.Services
{
    public class WcfSyncService : IWcfSyncService
    {
        private readonly ILogService _logService;
        private readonly Uri _serviceUri;

        public WcfSyncService(ILogService logService)
        {
            _logService = logService;
            _serviceUri = new Uri("net.tcp://localhost:8523/PharmacyService");
        }

        public void SyncData(List<Medication> medications, List<StockRecord> stockRecords)
        {
            List<Medication> medicationsCopy = medications.ToList();
            List<StockRecord> stockRecordsCopy = stockRecords.ToList();

            Task.Run(() =>
            {
                try
                {
                    NetTcpBinding binding = new NetTcpBinding();
                    EndpointAddress address = new EndpointAddress(_serviceUri);
                    ChannelFactory<IPharmacyService> factory = new ChannelFactory<IPharmacyService>(binding, address);
                    IPharmacyService channel = factory.CreateChannel();

                    List<WcfService.Models.Medication> wcfMedications = medicationsCopy.Select(m => new WcfService.Models.Medication
                    {
                        Id = m.Id,
                        Name = m.Name,
                        Manufacturer = m.Manufacturer,
                        ActiveIngredient = m.ActiveIngredient,
                        Category = m.Category,
                        RequiresPrescription = m.RequiresPrescription
                    }).ToList();

                    List<WcfService.Models.StockRecord> wcfStockRecords = stockRecordsCopy.Select(r => new WcfService.Models.StockRecord
                    {
                        Id = r.Id,
                        MedicationId = r.MedicationId,
                        RecordedAt = r.RecordedAt,
                        QuantityAvailable = r.QuantityAvailable,
                        PricePerUnit = r.PricePerUnit,
                        State = (WcfService.Models.StockState)(int)r.State
                    }).ToList();

                    channel.UpdateData(wcfMedications, wcfStockRecords);
                    factory.Close();

                    _logService.Log("Podaci sinhronizovani sa WCF servisom.");
                }
                catch (Exception ex)
                {
                    _logService.Log(string.Format("Greška pri sinhronizaciji: {0}", ex.Message));
                }
            });
        }
    }
}