using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Abstractions.Models
{
    public class Proveedores
    {
        public int Id { get; set; }
        public string Usuario { get; set; }
        public string Nombre { get; set; }
        public string NombreCodigo { get; set; }
        public string Correo { get; set; }
        public int RolId { get; set; }
        public string Rol { get; set; }
        public string? Rfc {  get; set; }
        public DateTime? FechaAltaSap {  get; set; }
    }
}
