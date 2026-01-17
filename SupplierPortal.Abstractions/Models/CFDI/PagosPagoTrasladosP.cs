namespace SupplierPortal.Abstractions.Models.CFDI
{
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.33440")]
    [System.SerializableAttribute()]

    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.sat.gob.mx/Pagos20")]
    public class PagosPagoTrasladosP
    {
        private List<PagosPagoTrasladoP> trasladoPField;

        [System.Xml.Serialization.XmlElementAttribute("TrasladoP")]
        public List<PagosPagoTrasladoP> TrasladoP { get => trasladoPField; set => trasladoPField = value; }
    }
}
