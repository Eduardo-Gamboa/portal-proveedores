using System.Xml.Serialization;

namespace SupplierPortal.HttpPac.Models
{
    /// <summary>
    /// 
    /// </summary>
    [XmlRoot(ElementName = "result")]
    public class ValidaEstructuraCFDIResult
    {
        /// <summary>
        /// El estado del comprobante (Válido o Código de Error).
        /// </summary>
        [XmlElement(ElementName = "status")]
        public string Status;
        /// <summary>
        /// La descripción del Error
        /// </summary>
        [XmlElement(ElementName = "message")]
        public string Message;
        /// <summary>
        /// Detalles adicionales, en el caso de contener un error de estructura
        /// </summary>
        [XmlElement(ElementName = "details")]
        public object Details;
    }
}
