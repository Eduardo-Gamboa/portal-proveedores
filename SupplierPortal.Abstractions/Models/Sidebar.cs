using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Abstractions.Models
{
    public class Sidebar
    {
        public int Id { get; set; }
        public string Icon { get; set; }
        public string Text { get; set; }
        public string Href { get; set; }
        public int TipoPermiso { get; set; }
    }
}
