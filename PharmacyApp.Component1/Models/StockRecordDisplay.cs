using System;

namespace PharmacyApp.Component1.Models
{
    public class StockRecordDisplay
    {
        public Guid Id { get; set; }
        public Guid MedicationId { get; set; }
        public string MedicationName { get; set; }
        public DateTime RecordedAt { get; set; }
        public int QuantityAvailable { get; set; }
        public double PricePerUnit { get; set; }
        public StockState State { get; set; }
    }
}