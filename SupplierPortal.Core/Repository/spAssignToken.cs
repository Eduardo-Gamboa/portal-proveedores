using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Core.Repository
{
    public class spAssignToken : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spAssignToken"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spAssignToken(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_AsignarTokenRecuperacion";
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

        /// <summary>
        /// Obtiene o establece el Token
        /// </summary>       
        public string Token
        {
            get => GetPropertyValue<string>("Token");
            set => SetPropertyValue<string>("Token", value);
        }
    }
}
