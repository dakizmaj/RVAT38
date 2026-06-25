using System;
using System.Globalization;
using System.Windows.Data;
using PharmacyApp.Component1.Models;

namespace PharmacyApp.Component1.Helpers
{
    public class DisplayToRecordConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            StockRecordDisplay display = value as StockRecordDisplay;
            if (display == null) return null;

            return new StockRecord
            {
                Id = display.Id,
                MedicationId = display.MedicationId,
                RecordedAt = display.RecordedAt,
                QuantityAvailable = display.QuantityAvailable,
                PricePerUnit = display.PricePerUnit,
                State = display.State
            };
        }
    }
}