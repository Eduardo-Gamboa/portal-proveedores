using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Abstractions.Models
{
    public class Status
    {
        public bool? Value { get; set; } = true;
        public string Text { get; set; } = string.Empty;

        public static List<Status> All { get; set; } = new List<Status>()
        {
            new Status() { Value = null, Text = "Todos" },
            new Status() { Value = true, Text = "Activo" },
            new Status() { Value = false, Text = "Inactivo" },
        };
    }
}
