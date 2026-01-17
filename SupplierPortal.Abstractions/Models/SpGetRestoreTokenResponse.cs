using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Abstractions.Models
{
    public class SpGetRestoreTokenResponse
    {
        public string TokenRecuperacion { get; set; }
        public bool Expirado { get; set; }
    }
}
