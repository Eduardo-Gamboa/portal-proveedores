using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Abstractions.Models
{
    public class ValidateUserHttpResponse
    {
        public string Message { get; set; }
        public bool Authorized { get; set; } 
    }
}
