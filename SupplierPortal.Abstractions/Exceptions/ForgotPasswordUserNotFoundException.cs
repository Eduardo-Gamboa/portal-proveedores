using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Abstractions.Exceptions
{
    public class ForgotPasswordUserNotFoundException : Exception
    {
        public ForgotPasswordUserNotFoundException(string? message) : base(message) { }
    }
}
