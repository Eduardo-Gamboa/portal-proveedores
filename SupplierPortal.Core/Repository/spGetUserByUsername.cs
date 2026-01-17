using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Core.Repository
{
    internal class spGetUserByUsername : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetUserByUsername"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spGetUserByUsername(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerUsuarioPorUsername";
            Owner = "dbo";
        }

        /// <summary>
        /// Obtiene o establece usuario
        /// </summary>       
        public string Username
        {
            get => GetPropertyValue<string>("Username");
            set => SetPropertyValue<string>("Username", value);
        }
    }
}
