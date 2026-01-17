namespace SupplierPortal.Core.Repository
{
    public class spSetInvoiceData : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spSetInvoiceData"/> 
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spSetInvoiceData(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_GuardarFactura";
            Owner = "dbo";
        }
        /// <summary>
        /// UUID
        /// </summary>
        public string UUID
        {
            get => GetPropertyValue<string>("UUID");
            set => SetPropertyValue<string>("UUID", value);
        }
        /// <summary>
        /// RutalXml
        /// </summary>
        public string RutaXml
        {
            get => GetPropertyValue<string>("RutaXml");
            set => SetPropertyValue<string>("RutaXml", value);
        }
        public string RutaPdf
        {
            get => GetPropertyValue<string>("RutaPdf");
            set => SetPropertyValue<string>("RutaPdf", value);
        }
        public string NoOrdenes
        {
            get => GetPropertyValue<string>("NoOrdenes");
            set => SetPropertyValue<string>("NoOrdenes", value);
        }
        public string JsonComparacion
        {
            get => GetPropertyValue<string>("JsonComparacion");
            set => SetPropertyValue<string>("JsonComparacion", value);
        }
        public string JsonComprobante
        {
            get => GetPropertyValue<string>("JsonComprobante");
            set => SetPropertyValue<string>("JsonComprobante", value);
        }
        public string DocumentoIdSAP
        {
            get => GetPropertyValue<string>("DocumentoIdSAP");
            set => SetPropertyValue<string>("DocumentoIdSAP", value);
        }
    }
}
