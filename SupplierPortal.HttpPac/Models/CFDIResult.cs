using System.Xml.Serialization;

namespace SupplierPortal.HttpPac.Models
{
    [XmlRoot(ElementName = "result")]
    public class CFDIResult
    {
        [XmlElement(ElementName = "estado")]
        public string Estado { get; set; }

        [XmlElement(ElementName = "comprobante")]
        public Comprobante Comprobante { get; set; }

        [XmlElement(ElementName = "file")]
        public string File { get; set; }

        [XmlElement(ElementName = "widthFile")]
        public int WidthFile { get; set; }

        [XmlElement(ElementName = "heightFile")]
        public int HeightFile { get; set; }
    }
}

