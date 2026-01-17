namespace SupplierPortal.Core.Repository
{
    public class spFilterSapUsers : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spFilterSapUsers"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spFilterSapUsers(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_FiltrarUsuariosSAP";
            Owner = "dbo";
        }

        public string SapUsers
        {
            get => GetPropertyValue<string>("SapUsers");
            set => SetPropertyValue<string>("SapUsers", value);
        }
        public string User
        {
            get => GetPropertyValue<string>("User");
            set => SetPropertyValue<string>("User", value);
        }
        public string Name
        {
            get => GetPropertyValue<string>("Name");
            set => SetPropertyValue<string>("Name", value);
        }

    }
}
