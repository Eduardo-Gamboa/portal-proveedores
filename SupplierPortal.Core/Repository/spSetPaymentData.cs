namespace SupplierPortal.Core.Repository
{
    public class spSetPaymentData : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spSetPaymentData"/> 
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spSetPaymentData(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_GuardarComplementoPago";
            Owner = "dbo";
        }
        /// <summary>
        /// Payment
        /// </summary>
        public string Payment
        {
            get => GetPropertyValue<string>("JsonEncabezado");
            set => SetPropertyValue<string>("JsonEncabezado", value);
        }
        /// <summary>
        /// Details
        /// </summary>
        public string Details
        {
            get => GetPropertyValue<string>("JsonDetalle");
            set => SetPropertyValue<string>("JsonDetalle", value);
        }        
    }
}
