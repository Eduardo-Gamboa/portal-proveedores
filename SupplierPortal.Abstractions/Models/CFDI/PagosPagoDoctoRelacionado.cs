using System.Xml.Serialization;

namespace SupplierPortal.Abstractions.Models.CFDI
{
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.33440")]
    [System.SerializableAttribute()]

    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.sat.gob.mx/Pagos20")]
    public class PagosPagoDoctoRelacionado
    {
        private string idDocumentoField;
        private string folioField;
        private string monedaDRField;
        private string metodoDePagoDRField;
        private string numParcialidadField;
        private double impSaldoAntField;
        private double impPagadoField;
        private double impSaldoInsolutoField;

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string IdDocumento { get => idDocumentoField; set => idDocumentoField = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string Folio { get => folioField; set => folioField = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string MonedaDR { get => monedaDRField; set => monedaDRField = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string MetodoDePagoDR { get => metodoDePagoDRField; set => metodoDePagoDRField = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string NumParcialidad { get => numParcialidadField; set => numParcialidadField = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public double ImpSaldoAnt { get => impSaldoAntField; set => impSaldoAntField = value; }

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public double ImpPagado { get => impPagadoField; set => impPagadoField = value; }
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public double ImpSaldoInsoluto { get => impSaldoInsolutoField; set => impSaldoInsolutoField = value; }


        
        [XmlAttribute("Serie")]
        public string Serie { get; set; }

        [XmlAttribute("EquivalenciaDR")]
        public decimal EquivalenciaDR { get; set; }
        
        [XmlAttribute("ObjetoImpDR")]
        public string ObjetoImpDR { get; set; }
    }
}
