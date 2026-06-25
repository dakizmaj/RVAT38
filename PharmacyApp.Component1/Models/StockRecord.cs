using System;
using System.ComponentModel;

namespace PharmacyApp.Component1.Models
{
    public class StockRecord : IDataErrorInfo
    {
        public Guid Id { get; set; }
        public Guid MedicationId { get; set; }
        public DateTime RecordedAt { get; set; }
        public int QuantityAvailable { get; set; }
        public double PricePerUnit { get; set; }
        public StockState State { get; set; }

        public StockRecord()
        {
            Id = Guid.NewGuid();
            RecordedAt = DateTime.Now;
        }

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case "MedicationId":
                        if (MedicationId == Guid.Empty)
                            return "Medication ID ne sme biti prazan.";
                        break;
                    case "QuantityAvailable":
                        if (QuantityAvailable < 0)
                            return "Količina ne sme biti negativna.";
                        break;
                    case "PricePerUnit":
                        if (PricePerUnit <= 0)
                            return "Cena mora biti veća od 0.";
                        break;
                }
                return null;
            }
        }

        public string Error
        {
            get
            {
                if (MedicationId == Guid.Empty) return "Medication ID ne sme biti prazan.";
                if (QuantityAvailable < 0) return "Količina ne sme biti negativna.";
                if (PricePerUnit <= 0) return "Cena mora biti veća od 0.";
                return null;
            }
        }

        public bool IsValid
        {
            get { return string.IsNullOrEmpty(Error); }
        }
    }
}