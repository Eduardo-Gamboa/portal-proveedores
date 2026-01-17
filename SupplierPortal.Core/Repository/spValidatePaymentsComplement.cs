namespace SupplierPortal.Core.Repository
{
    public class spValidatePaymentsComplement : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spValidatePaymentsComplement"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spValidatePaymentsComplement(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ValidarComplementoPago";
            Owner = "dbo";
        }
        /// <summary>
        /// header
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
