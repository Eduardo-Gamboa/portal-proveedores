using System.Xml.Serialization;

namespace SupplierPortal.HttpPac.Models
{
    [XmlRoot(ElementName = "return")]
    public class Return
    {

        [XmlAttribute(AttributeName = "type")]
        public string Type { get; set; }

        [XmlText]
        public string Text { get; set; }
    }
}
