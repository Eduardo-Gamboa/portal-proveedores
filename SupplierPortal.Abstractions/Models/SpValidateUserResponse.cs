using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Abstractions.Models
{
    public class SpValidateUserResponse
    {
        public bool Activo { get; set; }
        public bool Autenticado { get; set; }
        public bool ContraseñaCaducada { get; set; }
        public bool Bloqueado { get; set; }
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public int RolId { get; set; }
        public string Usuario { get; set; }
        public string? Message
        {
            get
            {
                if (Bloqueado) return "Usuario bloqueado, enviar un correo a soporteti@turistore.com para desbloquear la cuenta.";
                if (Id == 0) return "Usuario o contraseña inválidos.";
                if (Activo is false) return "Usuario inactivo.";
                return "Usuario o contraseña inválidos.";
            }
        }
    }
}
