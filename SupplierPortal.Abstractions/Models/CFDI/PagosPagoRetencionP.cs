namespace SupplierPortal.Abstractions.Models.CFDI
{
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.33440")]
    [System.SerializableAttribute()]

    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.sat.gob.mx/Pagos20")]
    public class PagosPagoRetencionP
    {
        private string impuestoPField;
        private decimal importePField;

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ImpuestoP { get => impuestoPField; set => impuestoPField = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal ImporteP { get => importePField; set => importePField = value; }
    }
}
