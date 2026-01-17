namespace SupplierPortal.Abstractions.Models
{
    public class UserImportFilterModel
    {
        public string? Code { get; set; }
        public string? User { get; set; }
        public string? Name { get; set; }

        public async Task Clear()
        {
            Code = null;
            User = null;
            Name = null;            
        }
    }
}
