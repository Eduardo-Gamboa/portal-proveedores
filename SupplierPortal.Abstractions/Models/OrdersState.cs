namespace SupplierPortal.Abstractions.Models
{
    public class OrdersState
    {      
        public SAPOrder Order { get; private set; } = new SAPOrder();
        public InvoiceResponse Invoice { get; private set; } = new InvoiceResponse();
      
    }
}
