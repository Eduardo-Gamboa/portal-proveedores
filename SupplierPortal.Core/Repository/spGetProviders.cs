using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Core.Repository
{
    public class spGetProviders : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetProviders"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spGetProviders(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerProveedores";
            Owner = "dbo";
        }
    }
}
