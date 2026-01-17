namespace SupplierPortal.Abstractions.Models.CFDI
{
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.33440")]
    [System.SerializableAttribute()]

    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.sat.gob.mx/Pagos20")]
    public class PagosPagoTrasladoP
    {
        private decimal basePField;
        private string impuestoPField;
        private string tipoFactorPField;
        private decimal tasaOCuotaPField;
        private decimal importePField;

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal BaseP { get => basePField; set => basePField = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string ImpuestoP { get => impuestoPField; set => impuestoPField = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string TipoFactorP { get => tipoFactorPField; set => tipoFactorPField = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal TasaOCuotaP { get => tasaOCuotaPField; set => tasaOCuotaPField = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal ImporteP { get => importePField; set => importePField = value; }
    }
}
