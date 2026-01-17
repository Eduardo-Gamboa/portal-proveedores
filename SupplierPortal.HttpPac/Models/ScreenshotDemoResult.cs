using System.Xml.Serialization;

namespace SupplierPortal.HttpPac.Models
{
    /// <summary>
    /// 
    /// </summary>
    [XmlRoot(ElementName = "result")]
    public class ScreenshotDemoResult
    {
        /// <summary>
        /// The file
        /// </summary>
        [XmlElement(ElementName = "file")]
        public string File;
    }
}
