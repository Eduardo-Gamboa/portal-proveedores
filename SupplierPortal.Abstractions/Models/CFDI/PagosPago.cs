using System.Xml.Serialization;

namespace SupplierPortal.Abstractions.Models.CFDI
{
    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.33440")]
    [System.SerializableAttribute()]

    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.sat.gob.mx/Pagos20")]
    public partial class PagosPago
    {
        private DateTime fechaPagoField;
        private string formaDePagoPField;
        private string monedaPField;
        private decimal montoField;
        private decimal tipoCambioPField;
        private string numOperacionField;
        private string rfcEmisorCtaOrdField;
        private string nomBancoOrdExtField;
        private string ctaOrdenanteField;
        private string rfcEmisorCtaBenField;
        private string ctaBeneficiarioField;
        private string tipoCadPagoField;
        private string certPagoField;
        private string cadPagoField;
        private string selloPagoField;
        private ImpuestosP impuestosPField;
        private List<PagosPagoDoctoRelacionado> doctoRelacionadoField;

        [System.Xml.Serialization.XmlAttributeAttribute()]
        public DateTime FechaPago { get => fechaPagoField; set => fechaPagoField = value; }
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string FormaDePagoP { get => formaDePagoPField; set => formaDePagoPField = value; }
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string MonedaP { get => monedaPField; set => monedaPField = value; }
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal Monto { get => montoField; set => montoField = value; }
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal TipoCambioP { get => tipoCambioPField; set => tipoCambioPField = value; }               
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string NumOperacion { get => numOperacionField; set => numOperacionField = value; }
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string RfcEmisorCtaOrd { get => rfcEmisorCtaOrdField; set => rfcEmisorCtaOrdField = value; }
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string NomBancoOrdExt { get => nomBancoOrdExtField; set => nomBancoOrdExtField = value; }
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string CtaOrdenante { get => ctaOrdenanteField; set => ctaOrdenanteField = value; }
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string RfcEmisorCtaBen { get => rfcEmisorCtaBenField; set => rfcEmisorCtaBenField = value; }
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string CtaBeneficiario { get => ctaBeneficiarioField; set => ctaBeneficiarioField = value; }
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string TipoCadPago { get => tipoCadPagoField; set => tipoCadPagoField = value; }
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string CertPago { get => certPagoField; set => certPagoField = value; }
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string CadPago  { get => cadPagoField; set => cadPagoField = value; }          
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string SelloPago { get => selloPagoField; set => selloPagoField = value; }
        [System.Xml.Serialization.XmlElementAttribute("ImpuestosP")]
        public ImpuestosP ImpuestosP { get => impuestosPField; set => impuestosPField = value; }
        [System.Xml.Serialization.XmlElementAttribute("DoctoRelacionado")]
        public List<PagosPagoDoctoRelacionado> DoctoRelacionado { get => doctoRelacionadoField; set => doctoRelacionadoField = value; }
    }
}
