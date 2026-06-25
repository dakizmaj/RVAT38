using System;
using System.Runtime.Serialization;

namespace PharmacyApp.WcfService.Models
{
    [DataContract]
    public class StockRecord
    {
        [DataMember]
        public Guid Id { get; set; }
        [DataMember]
        public Guid MedicationId { get; set; }
        [DataMember]
        public DateTime RecordedAt { get; set; }
        [DataMember]
        public int QuantityAvailable { get; set; }
        [DataMember]
        public double PricePerUnit { get; set; }
        [DataMember]
        public StockState State { get; set; }
    }
}