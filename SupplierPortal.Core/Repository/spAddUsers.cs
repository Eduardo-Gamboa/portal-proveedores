namespace SupplierPortal.Core.Repository
{
    public class spAddUsers : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spAddUsers"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spAddUsers(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_GuardarUsuarios";
            Owner = "dbo";
        }

        /// <summary>
        /// Obtiene o establece usuario
        /// </summary>       
        public string Users
        {
            get => GetPropertyValue<string>("JsonUsuarios");
            set => SetPropertyValue<string>("JsonUsuarios", value);
        }
        
    }
}
