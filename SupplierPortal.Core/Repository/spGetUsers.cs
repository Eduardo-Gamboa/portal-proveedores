using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Core.Repository
{
    public class spGetUsers : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetUsers"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spGetUsers(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerUsuarios";
            Owner = "dbo";
        }

        /// <summary>
        /// Obtiene o establece username
        /// </summary>       
        public string? Username
        {
            get => GetPropertyValue<string?>("Usuario");
            set => SetPropertyValue<string?>("Usuario", value);
        }

        /// <summary>
        /// Obtiene o establece el nombre del usuario
        /// </summary>       
        public string? Name
        {
            get => GetPropertyValue<string?>("Nombre");
            set => SetPropertyValue<string?>("Nombre", value);
        }

        /// <summary>
        /// Obtiene o establece el rfc del usuario
        /// </summary>       
        public string? Rfc
        {
            get => GetPropertyValue<string?>("Rfc");
            set => SetPropertyValue<string?>("Rfc", value);
        }

        /// <summary>
        /// Obtiene o establece el estado del usuario
        /// </summary>       
        public bool? Status
        {
            get => GetPropertyValue<bool?>("Estado");
            set => SetPropertyValue<bool?>("Estado", value);
        }

        /// <summary>
        /// Obtiene o establece los roles de usuario
        /// </summary>       
        public string? RoleIds
        {
            get => GetPropertyValue<string?>("RolIds");
            set => SetPropertyValue<string?>("RolIds", value);
        }

        /// <summary>
        /// Obtiene o establece la fecha de inicio para el filtro de alta en sap
        /// </summary>       
        public DateTime? StartDate
        {
            get => GetPropertyValue<DateTime?>("FechaAltaInicio");
            set => SetPropertyValue<DateTime?>("FechaAltaInicio", value);
        }

        /// <summary>
        /// Obtiene o establece la fecha de fin para el filtro de alta en sap
        /// </summary>       
        public DateTime? EndDate
        {
            get => GetPropertyValue<DateTime?>("FechaAltaFin");
            set => SetPropertyValue<DateTime?>("FechaAltaFin", value);
        }
    }
}
