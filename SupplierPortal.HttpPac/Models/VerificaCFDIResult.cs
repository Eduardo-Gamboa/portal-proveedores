using System.Xml.Serialization;

namespace SupplierPortal.HttpPac.Models
{
    /// <summary>
    /// respuesta exitosa del servicio
    /// </summary>
    [XmlRoot(ElementName = "result")]
    public class VerificaCFDIResult
    {

        /// <summary>
        /// El estado del comprobante (Vigente, Cancelado o No Encontrado)
        /// </summary>        
        [XmlElement(ElementName = "estado")]
        public string Estado { get; set; }
        /// <summary>
        /// Si se encontró en el SAT contiene los siguientes nodos 
        /// adicionales dentro del nodo 'comprobante': 
        ///  rfcEmisor
        ///  razonSocialEmisor
        ///  rfcReceptor
        ///  razonSocialReceptor
        ///  folioFiscal        
        ///  fechaExpedicion
        ///  fechaCertificacionSAT
        ///  PAC
        ///  totalCFDI
        ///  efectoComprobante
        ///  estadoCFDI
        ///  fechaCancelacion
        ///  articulo69
        /// o Si no se encontró tendrá el texto que el SAT devuelve con
        /// un mensaje de no encontrado
        /// </summary>      
        [XmlElement(ElementName = "comprobante")]
        public object Comprobante { get; set; }
        /// <summary>
        /// En caso de que estuviera cancelado
        /// </summary>        
        [XmlElement(ElementName = "fechacancelacion")]
        public object FechaCancelacion { get; set; }
        /// <summary>
        /// Archivo PNG con la captura de pantalla que muestra el resultado 
        ///  de la página del SAT en base64        
        /// </summary>      
        [XmlElement(ElementName = "file")]
        public string File { get; set; }
        /// <summary>
        /// Ancho en pixeles del archivo PNG. 
        /// </summary>
        [XmlElement(ElementName = "widthFile")]
        public string WidthFile { get; set; }
        /// <summary>
        /// Altura en pixeles del archivo PNG.
        /// </summary>       
        [XmlElement(ElementName = "heightFile")]
        public string HeightFile { get; set; }
    }
}
