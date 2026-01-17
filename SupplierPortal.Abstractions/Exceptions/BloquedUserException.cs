using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Abstractions.Exceptions
{
    public class BloquedUserException : Exception
    {
        public BloquedUserException(string? message) : base(message) { }
    }
}
