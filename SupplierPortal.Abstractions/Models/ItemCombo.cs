namespace SupplierPortal.Abstractions.Models
{
    public class ItemCombo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public bool IsAvailable { get; set; }
        public string AdditionalValue1 { get; set; }        
    }
}
