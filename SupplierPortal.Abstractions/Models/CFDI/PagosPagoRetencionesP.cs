namespace SupplierPortal.Abstractions.Models.CFDI
{
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.33440")]
    [System.SerializableAttribute()]

    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.sat.gob.mx/Pagos20")]
    public class PagosPagoRetencionesP
    {
        private List<PagosPagoRetencionP> retencionPField;

        [System.Xml.Serialization.XmlElementAttribute("RetencionP")]
        public List<PagosPagoRetencionP> RetencionP { get => retencionPField; set => retencionPField = value; }
    }
}
