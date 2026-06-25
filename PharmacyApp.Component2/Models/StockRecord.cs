using System;

namespace PharmacyApp.Component2.Models
{
    public class StockRecord
    {
        public Guid Id { get; set; }
        public Guid MedicationId { get; set; }
        public DateTime RecordedAt { get; set; }
        public int QuantityAvailable { get; set; }
        public double PricePerUnit { get; set; }
        public StockState State { get; set; }
    }
}