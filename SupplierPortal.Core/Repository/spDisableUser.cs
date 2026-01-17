using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Core.Repository
{
    public class spDisableUser : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spDisableUser"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spDisableUser(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_DeshabilitarUsuario";
            Owner = "dbo";
        }

        /// <summary>
        /// Obtiene o establece usuario
        /// </summary>       
        public int UserId
        {
            get => GetPropertyValue<int>("UsuarioId");
            set => SetPropertyValue<int>("UsuarioId", value);
        }
    }
}
