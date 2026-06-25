using System;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.Windows;
using PharmacyApp.Component1.Services;
using PharmacyApp.Component1.ViewModels;
using PharmacyApp.WcfService.Services;

namespace PharmacyApp.Component1
{
    public partial class App : Application
    {
        private ServiceHost _serviceHost;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            Uri baseAddress = new Uri("net.tcp://localhost:8523/PharmacyService");
            _serviceHost = new ServiceHost(typeof(PharmacyService), baseAddress);

            _serviceHost.AddServiceEndpoint(
                typeof(PharmacyApp.WcfService.Contracts.IPharmacyService),
                new NetTcpBinding(),
                ""
            );

            ServiceMetadataBehavior metadataBehavior = new ServiceMetadataBehavior();
            _serviceHost.Description.Behaviors.Add(metadataBehavior);

            _serviceHost.AddServiceEndpoint(
                typeof(IMetadataExchange),
                MetadataExchangeBindings.CreateMexTcpBinding(),
                "mex"
            );

            _serviceHost.Open();

            LogService logService = new LogService();
            DataService dataService = new DataService();
            WcfSyncService wcfSyncService = new WcfSyncService(logService);

            MedicationViewModel medicationViewModel = new MedicationViewModel(dataService, logService, wcfSyncService);
            StockRecordViewModel stockRecordViewModel = new StockRecordViewModel(dataService, logService, wcfSyncService);

            MainWindow mainWindow = new MainWindow(medicationViewModel, stockRecordViewModel);
            mainWindow.Show();

            // Sinhronizacija tek nakon sto se prozor prikaze
            mainWindow.Loaded += (s, args) =>
            {
                DataService tempDataService = new DataService();
                wcfSyncService.SyncData(
                    tempDataService.LoadMedications(),
                    tempDataService.LoadStockRecords()
                );
            };
        }

        protected override void OnExit(ExitEventArgs e)
        {
            if (_serviceHost != null)
                _serviceHost.Close();
            base.OnExit(e);
        }
    }
}