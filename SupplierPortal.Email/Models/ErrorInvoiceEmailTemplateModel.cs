namespace SupplierPortal.Email.Models
{
    public class ErrorInvoiceEmailTemplateModel
    {
        public string UUID { get; set; }
        public string Orders { get; set; }
        public string Request { get; set; }
        public string Response { get; set; }
    }
}

