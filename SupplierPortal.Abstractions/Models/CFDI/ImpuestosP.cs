namespace SupplierPortal.Abstractions.Models.CFDI
{
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.33440")]
    [System.SerializableAttribute()]

    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.sat.gob.mx/Pagos20")]
    public class ImpuestosP
    {
        private PagosPagoRetencionesP retencionesPField;
        private PagosPagoTrasladosP trasladosPField;

        [System.Xml.Serialization.XmlElementAttribute("RetencionesP")]        
        public PagosPagoRetencionesP RetencionesP { get => retencionesPField; set => retencionesPField = value; }

        [System.Xml.Serialization.XmlElementAttribute("TrasladosP")]
        public PagosPagoTrasladosP TrasladosP { get => trasladosPField; set => trasladosPField = value; }
    }
}
