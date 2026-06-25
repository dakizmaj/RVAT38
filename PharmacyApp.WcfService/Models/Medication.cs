using System;
using System.Runtime.Serialization;

namespace PharmacyApp.WcfService.Models
{
    [DataContract]
    public class Medication
    {
        [DataMember]
        public Guid Id { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Manufacturer { get; set; }
        [DataMember]
        public string ActiveIngredient { get; set; }
        [DataMember]
        public string Category { get; set; }
        [DataMember]
        public bool RequiresPrescription { get; set; }
    }
}