using System.ComponentModel;

namespace PharmacyApp.Component1.Models
{
    public class Medication : IDataErrorInfo
    {
        public System.Guid Id { get; set; }
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public string ActiveIngredient { get; set; }
        public string Category { get; set; }
        public bool RequiresPrescription { get; set; }

        public Medication()
        {
            Id = System.Guid.NewGuid();
        }

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case "Name":
                        if (string.IsNullOrWhiteSpace(Name))
                            return "Naziv ne sme biti prazan.";
                        if (Name.Length < 2)
                            return "Naziv mora imati najmanje 2 karaktera.";
                        break;
                    case "Manufacturer":
                        if (string.IsNullOrWhiteSpace(Manufacturer))
                            return "Proizvođač ne sme biti prazan.";
                        break;
                    case "ActiveIngredient":
                        if (string.IsNullOrWhiteSpace(ActiveIngredient))
                            return "Aktivna supstanca ne sme biti prazna.";
                        break;
                    case "Category":
                        if (string.IsNullOrWhiteSpace(Category))
                            return "Kategorija ne sme biti prazna.";
                        break;
                }
                return null;
            }
        }

        public string Error
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Name)) return "Naziv ne sme biti prazan.";
                if (string.IsNullOrWhiteSpace(Manufacturer)) return "Proizvođač ne sme biti prazan.";
                if (string.IsNullOrWhiteSpace(ActiveIngredient)) return "Aktivna supstanca ne sme biti prazna.";
                if (string.IsNullOrWhiteSpace(Category)) return "Kategorija ne sme biti prazna.";
                return null;
            }
        }

        public bool IsValid
        {
            get { return string.IsNullOrEmpty(Error); }
        }
    }
}