using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Abstractions.Models
{
    public class User:GenericResponse
    {
        public int Id { get; set; }
        public string Usuario { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public int RolId { get; set; }
        public DateTime? FechaActivacion { get; set; }
        public DateTime? FechaDesactivacion { get; set; }
        public bool Estado { get; set; }
        public DateTime? FechaCambioContraseña { get; set; }
        public bool ContraseñaExpirada { get; set; }
        public bool Bloqueado { get; set; }
        public string Rol { get; set; }
        public string? Rfc {  get; set; }
        public DateTime? FechaAltaSap {  get; set; }
        public bool EvaluaPartida { get; set; }
        public bool AllowCreditNotes { get; set; }
    }
}
