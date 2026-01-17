using Microsoft.AspNetCore.Components.Forms;

namespace SupplierPortal.Abstractions.Interfaces
{
    public interface IPaymentsService
    {
        public Task<List<PaymentValidate>> ValidatePaymentsElements(InvoiceResponse dataInvoice,IBrowserFile fileXml);
        public Task<GenericResponse> SavePaymentsElements(InvoiceResponse dataInvoice, List<PaymentValidate> validateData, PaymentComplementModel paymentComplementModel);
    }
}
