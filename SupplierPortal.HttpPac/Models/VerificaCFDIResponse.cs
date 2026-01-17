using System.Xml.Serialization;

namespace SupplierPortal.HttpPac.Models
{
    public class VerificaCFDIResponse
    {
        public bool Result { get; set; }
        [XmlElement(ElementName = "return", Namespace = "")]
        public string Return { get; set; }

        public string? Error { get; set; }
        public CFDIResult? Comprobante { get; set; }
    }
}
