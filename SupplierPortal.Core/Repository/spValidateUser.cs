namespace SupplierPortal.Core.Repository
{
    /// <summary>
    ///  Clase para el manejo de procedimientos almancenados
    /// </summary>
    /// <seealso cref="SupplierPortal.ProviderData.ObjectDataBase.StoreProcedure" />
    internal class spValidateUser : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spValidateUser"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spValidateUser(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ValidarUsuario";
            Owner = "dbo";
        }
        /// <summary>
        /// Obtiene o establece usuario
        /// </summary>       
        public string UserName
        {
            get => GetPropertyValue<string>("Usuario");            
            set => SetPropertyValue<string>("Usuario", value);
        }
        /// <summary>
        /// Obtiene o establece contraseña
        /// </summary>
        public string Password
        {
            get =>  GetPropertyValue<string>("Contraseña");            
            set =>SetPropertyValue<string>("Contraseña", value);            
        }

    }
}
