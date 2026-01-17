using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Core.Repository
{
    public class spInsertLoginBinacle : StoreProcedure
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="spInsertLoginBinacle"/>
        /// </summary>
        /// <param name="dbConnectContext">Conexión a la base de datos</param>
        public spInsertLoginBinacle(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_InsertarBitacoraInicioSesion";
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
        /// Obtiene o establece el tipo
        /// </summary>       
        public string Type
        {
            get => GetPropertyValue<string>("Tipo");
            set => SetPropertyValue<string>("Tipo", value);
        }
    }
}
