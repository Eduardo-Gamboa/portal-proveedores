namespace SupplierPortal.Abstractions.Models.CFDI
{
    /// <comentarios/>
    
    [System.SerializableAttribute()]
    
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.sat.gob.mx/cfd/4")]
    public partial class ComprobanteComplemento
    {

        private TimbreFiscalDigital timbreField;
        private Pagos pagosField;        

      


        /// <summary>
        /// Gets or sets the timbre fiscal digital.
        /// </summary>
        /// <value>
        /// The timbre fiscal digital.
        /// </value>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://www.sat.gob.mx/Pagos20")]
        public Pagos Pagos
        {
            get
            {
                return this.pagosField;
            }
            set
            {
                this.pagosField = value;
            }
        }

        /// <summary>
        /// Gets or sets the timbre fiscal digital.
        /// </summary>
        /// <value>
        /// The timbre fiscal digital.
        /// </value>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://www.sat.gob.mx/TimbreFiscalDigital")]
        public TimbreFiscalDigital TimbreFiscalDigital
        {
            get
            {
                return this.timbreField;
            }
            set
            {
                this.timbreField = value;
            }
        }
      
    }


}
