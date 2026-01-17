using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Core.Repository
{
    public class spGetUser : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetUser"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spGetUser(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerUsuario";
            Owner = "dbo";
        }
        /// <summary>
        /// Obtiene o establece usuario
        /// </summary>       
        public string UserId
        {
            get => GetPropertyValue<string>("UsuarioId");
            set => SetPropertyValue<string>("UsuarioId", value);
        }
    }
}
