using System;

namespace PharmacyApp.Component2.Models
{
    public class Medication
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public string ActiveIngredient { get; set; }
        public string Category { get; set; }
        public bool RequiresPrescription { get; set; }
    }
}