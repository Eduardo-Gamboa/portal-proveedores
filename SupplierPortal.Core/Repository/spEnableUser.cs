using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Core.Repository
{
    public class spEnableUser : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spEnableUser"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spEnableUser(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_HabilitarUsuario";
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
        /// Obtiene o establece Nombre
        /// </summary>       
        public string? BussinesName
        {
            get => GetPropertyValue<string?>("Nombre");
            set => SetPropertyValue<string?>("Nombre", value);
        }

        /// <summary>
        /// Obtiene o establece Correo
        /// </summary>       
        public string? Email
        {
            get => GetPropertyValue<string?>("Correo");
            set => SetPropertyValue<string?>("Correo", value);
        }

        /// <summary>
        /// Obtiene o establece RFC
        /// </summary>       
        public string? TaxId
        {
            get => GetPropertyValue<string?>("RFC");
            set => SetPropertyValue<string?>("RFC", value);
        }
    }
}
