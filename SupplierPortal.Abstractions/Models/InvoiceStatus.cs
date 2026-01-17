using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Abstractions.Models
{
    public class InvoiceStatus
    {
        public int Value { get; set; } = 1;
        public string Text { get; set; } = string.Empty;

        public static List<InvoiceStatus> All { get; set; } = new List<InvoiceStatus>()
        {
            new InvoiceStatus() { Value = 1, Text = "Abierto" },
            new InvoiceStatus() { Value = 2, Text = "Pagado" },
            new InvoiceStatus() { Value = 3, Text = "Parcialmente pagado" },
        };
    }
}
