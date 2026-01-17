using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Core.Repository
{
    public class spGetPayments : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spGetPayments"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spGetPayments(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerPagos";
            Owner = "dbo";
        }
        public string JsonFacturas
        {
            get => GetPropertyValue<string>("JsonFacturas");
            set => SetPropertyValue<string>("JsonFacturas", value);
        }
        public string JsonComplementos
        {
            get => GetPropertyValue<string>("JsonComplementos");
            set => SetPropertyValue<string>("JsonComplementos", value);
        }

    }
}
