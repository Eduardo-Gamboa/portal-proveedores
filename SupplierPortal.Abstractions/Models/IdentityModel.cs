using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Abstractions.Models
{
    public class IdentityModel
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public int RolId { get; set; }
        public string Email { get; set; } = string.Empty;
    }
}
