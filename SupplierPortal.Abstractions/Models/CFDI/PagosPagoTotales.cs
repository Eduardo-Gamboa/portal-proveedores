using System.Xml.Serialization;

namespace SupplierPortal.Abstractions.Models.CFDI
{
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.33440")]
    [System.SerializableAttribute()]

    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.sat.gob.mx/Pagos20")]
    public class PagosPagoTotales
    {
        private decimal totalTrasladosBaseIVA16Field;
        private decimal totalTrasladosImpuestoIVA16Field;
        private double montoTotalPagosField;
        private decimal totalRetencionesIVAField;
        private decimal totalRetencionesISRField;
        private decimal totalRetencionesIEPSField;
        private decimal totalTrasladosBaseIVA8Field;
        private decimal totalTrasladosImpuestoIVA8Field;
        private decimal totalTrasladosBaseIVA0Field;
        private decimal totalTrasladosImpuestoIVA0Field;
        private decimal totalTrasladosBaseIVAExentoField;


        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal TotalTrasladosBaseIVA16 { get => totalTrasladosBaseIVA16Field; set => totalTrasladosBaseIVA16Field = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal TotalTrasladosImpuestoIVA16 { get => totalTrasladosImpuestoIVA16Field; set => totalTrasladosImpuestoIVA16Field = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public double MontoTotalPagos { get => montoTotalPagosField; set => montoTotalPagosField = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal TotalRetencionesIVA { get => totalRetencionesIVAField; set => totalRetencionesIVAField = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal TotalRetencionesISR { get => totalRetencionesISRField; set => totalRetencionesISRField = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal TotalRetencionesIEPS { get => totalRetencionesIEPSField; set => totalRetencionesIEPSField = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal TotalTrasladosBaseIVA8 { get => totalTrasladosBaseIVA8Field; set => totalTrasladosBaseIVA8Field = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal TotalTrasladosImpuestoIVA8 { get => totalTrasladosImpuestoIVA8Field; set => totalTrasladosImpuestoIVA8Field = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal TotalTrasladosBaseIVA0 { get => totalTrasladosBaseIVA0Field; set => totalTrasladosBaseIVA0Field = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal TotalTrasladosImpuestoIVA0 { get => totalTrasladosImpuestoIVA0Field; set => totalTrasladosImpuestoIVA0Field = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal TotalTrasladosBaseIVAExento { get => totalTrasladosBaseIVAExentoField; set => totalTrasladosBaseIVAExentoField = value; }


    }
}
