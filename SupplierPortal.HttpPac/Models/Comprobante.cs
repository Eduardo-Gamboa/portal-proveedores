using System.Xml.Serialization;

namespace SupplierPortal.HttpPac.Models
{
    public class Comprobante
    {
        [XmlElement(ElementName = "rfcEmisor")]
        public string RfcEmisor { get; set; }

        [XmlElement(ElementName = "razonSocialEmisor")]
        public string RazonSocialEmisor { get; set; }

        [XmlElement(ElementName = "rfcReceptor")]
        public string RfcReceptor { get; set; }

        [XmlElement(ElementName = "razonSocialReceptor")]
        public string RazonSocialReceptor { get; set; }

        [XmlElement(ElementName = "folioFiscal")]
        public string FolioFiscal { get; set; }

        [XmlElement(ElementName = "fechaExpedicion")]
        public string FechaExpedicion { get; set; }

        [XmlElement(ElementName = "fechaCertificacionSAT")]
        public string FechaCertificacionSAT { get; set; }

        [XmlElement(ElementName = "PAC")]
        public string PAC { get; set; }

        [XmlElement(ElementName = "totalCFDI")]
        public string TotalCFDI { get; set; }

        [XmlElement(ElementName = "efectoComprobante")]
        public string EfectoComprobante { get; set; }

        [XmlElement(ElementName = "estadoCFDI")]
        public string EstadoCFDI { get; set; }

        [XmlElement(ElementName = "fechaCancelacion")]
        public string FechaCancelacion { get; set; }

        [XmlElement(ElementName = "articulo69")]
        public string Articulo69 { get; set; }
    }
}
