using System.Xml.Serialization;

namespace SupplierPortal.HttpPac.Models
{
    public class SoapBody
    {
        [XmlElement(ElementName = "verificaCFDIDemoResponse", Namespace = "http://208.100.15.34/")]
        public VerificaCFDIResponse VerificaCFDIDemoResponse { get; set; }

        [XmlElement(ElementName = "verificaCFDIResponse", Namespace = "http://208.100.15.34/")]
        public VerificaCFDIResponse VerificaCFDIResponse { get; set; }
    }
}
