using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Abstractions.Models
{
    public class UsersFilterModel
    {
        public string? User { get; set; }
        public string? Name { get; set; }
        public string? Rfc { get; set; }
        public bool? Status { get; set; }
        public IEnumerable<int> RoleIds { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public void Clear()
        {
            User = null;
            Name = null;
            Rfc = null;
            Status = null;
            RoleIds = null;
            StartDate = null;
            EndDate = null;
        }
    }
}
