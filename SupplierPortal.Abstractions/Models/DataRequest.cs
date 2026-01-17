namespace SupplierPortal.Abstractions.Models
{
    public class DataRequest<T>
    {
        public string FileName { get; set; }
        public List<T> Data { get; set; }
    }
}
