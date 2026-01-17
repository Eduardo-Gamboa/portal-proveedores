using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Core.Repository
{
    public class spSetPassword : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spSetPassword"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spSetPassword(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_EstablecerContraseña";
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
        /// Obtiene o establece la contraseña
        /// </summary>       
        public string Password
        {
            get => GetPropertyValue<string>("Contraseña");
            set => SetPropertyValue<string>("Contraseña", value);
        }
    }
}
