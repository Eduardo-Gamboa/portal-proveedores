using SupplierPortal.Abstractions.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Email.Models
{
    public class RestorePasswordEmailTemplateModel
    {
        public string Url { get; set; } = string.Empty;
        public User? User { get; set; }
        public string ExpirationTime { get; set; }
    }
}
