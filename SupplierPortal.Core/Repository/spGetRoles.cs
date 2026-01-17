using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Core.Repository
{
    public class spGetRoles : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetRoles"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spGetRoles(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerRoles";
            Owner = "dbo";
        }
    }
}
