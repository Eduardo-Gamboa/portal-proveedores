using System.Xml.Serialization;

namespace SupplierPortal.Abstractions.Models.CFDI
{
    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.33440")]
    [System.SerializableAttribute()]

    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.sat.gob.mx/Pagos20")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://www.sat.gob.mx/Pagos20", IsNullable = false)]
    public partial class Pagos
    {

        private List<PagosPago> pagoField;

        private string versionField;
        /// <summary>
        /// Initializes a new instance of the <see cref="Pagos"/> class.
        /// </summary>
        public Pagos()
        {
            this.versionField = "2.0";
        }
        [System.Xml.Serialization.XmlElementAttribute("Totales")]
        public PagosPagoTotales Totales { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Pago")]
        public List<PagosPago> Pago { get => this.pagoField; set => this.pagoField = value; }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string Version { get => this.versionField; set => this.versionField = value; }
    }
}