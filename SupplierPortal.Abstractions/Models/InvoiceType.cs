using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Abstractions.Models
{
    public class InvoiceType
    {
        public string? Value { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;

        public static List<InvoiceType> All { get; set; } = new List<InvoiceType>()
        {
            new InvoiceType() { Value = null, Text = "Todos" },
            new InvoiceType() { Value = "RE", Text = "Ingreso" },
            //new InvoiceType() { Value = false, Text = "Egreso" },
        };
    }
}
