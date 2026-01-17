namespace SupplierPortal.Core.Repository
{
    public class spGetEmailPurchasingGroup : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetEmailPurchasingGroup"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spGetEmailPurchasingGroup(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerCorreoGrupoCompras";
            Owner = "dbo";
        }
        /// <summary>
        /// Nombre del catálogo
        /// </summary>      
        public string Key
        {
            get => GetPropertyValue<string>("Clave");
            set => SetPropertyValue<string>("Clave", value);
        }        
    }
}
