namespace SupplierPortal.Core.Repository
{
    /// <summary>
    /// Clase para validar el comprobante fiscal en la base de datos
    /// </summary>
    /// <seealso cref="SupplierPortal.ProviderData.ObjectDataBase.StoreProcedure" />
    public class spValidateUUID : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spValidateUUID"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spValidateUUID(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ValidarUUIDParaComparacion";
            Owner = "dbo";
        }
        /// <summary>
        /// Uuid del comprobante fiscal
        /// </summary>       
        public string UUID
        {
            get => GetPropertyValue<string>("UUID");
            set => SetPropertyValue<string>("UUID", value);
        }
        
    }
}
