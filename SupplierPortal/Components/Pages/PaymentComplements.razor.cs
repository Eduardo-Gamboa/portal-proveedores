using Radzen.Blazor;

namespace SupplierPortal.Components.Pages
{
    public partial class PaymentComplements
    {
        string PageTitle { get; set; } = "Complementos de pago";
        [CascadingParameter] public List<BreadcrumbItem> PageBreadcrumbs { get; set; }
        private PaymentComplementModel paymentComplementModel { get; set; } = new PaymentComplementModel();
        private InvoiceResponse invoice = new InvoiceResponse();
        private bool isValidXml = false;
        private bool isValidPdf = false;
        private bool isLoad = false;
        private bool disableUpload = true;
        private bool disableSave = true;
        private string errorMessage = string.Empty;
        private string successMessage = String.Empty;
        private RadzenUpload upXMLFile;
        private RadzenUpload upPDFFile;
        private IQueryable<PaymentValidate>? dataPayments;
        private RadzenDataGrid<PaymentValidate> grdPayments;

        public bool CantSave { get { return disableSave || paymentComplementModel.Xml is null; } }
        protected override async Task OnInitializedAsync()
        {
            LoadPageBreadcrumbs();
            await base.OnInitializedAsync();
        }
        private void LoadPageBreadcrumbs()
        {
            PageBreadcrumbs.Clear();
            PageBreadcrumbs.Add(new BreadcrumbItem { Title = PageTitle, Url = "/payments", IsActive = true });
        }   

        private async Task OnChange(UploadChangeEventArgs value, string name)
        {
            try
            {
                if (!value.Files.Any())
                {
                    switch (name)
                    {
                        case "pdf":
                            paymentComplementModel.Pdfdirty = false;
                            break;
                        case "xml":
                            paymentComplementModel.XmlDirty = false;
                            break;
                    }
                    if (!paymentComplementModel.IsValid)
                    {
                        disableUpload = true;
                        disableSave = true;
                        StateHasChanged();
                    }
                    return;
                }
                foreach (var file in value.Files)
                {
                    if (!file.Name.EndsWith($".{name.ToLower()}", StringComparison.OrdinalIgnoreCase))
                    {
                        errorMessage = $"Solo se permiten archivos {name.ToUpper()}";
                        await (name == "pdf" ? upPDFFile : upXMLFile).RemoveFile(file.Name, true);
                        switch (name)
                        {
                            case "pdf":
                                paymentComplementModel.Pdf = null;
                                break;
                            case "xml":
                                paymentComplementModel.Xml = null;
                                break;
                        }
                        return;
                    }
                }
                errorMessage = "";
                isLoad = true;
                disableUpload = true;
                dataPayments = null;              
                switch (name)
                {
                    case "pdf":
                        paymentComplementModel.Pdf = value.Files.ElementAt(0).Source;
                        paymentComplementModel.Pdfdirty = true;
                        errorMessage = "";
                        break;
                    case "xml":
                        paymentComplementModel.Xml = value.Files.ElementAt(0).Source;
                        paymentComplementModel.XmlDirty = true;
                        invoice = await FileServices.ValidateXmlPaymentDocument(paymentComplementModel.Xml);
                        if (!invoice.Result)
                        {
                            errorMessage = invoice.Message;
                            paymentComplementModel.XmlDirty = false;
                            break;
                        }
                        errorMessage = "";
                        break;
                }

                if (paymentComplementModel.IsValid)
                    disableUpload = false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
            finally
            {
                isLoad = false;
            }
        }

        private async Task Validate()
        {
            try
            {
                var result = await PaymentsService.ValidatePaymentsElements(invoice, paymentComplementModel.Xml);
                dataPayments = result.AsQueryable();
                if (dataPayments == null || !dataPayments.Any() || dataPayments.Where(x => !x.Estado).Any())
                {
                    return;
                }
                disableSave = false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
            finally
            {
                isLoad = false;
            }
        }

        private async Task Save()
        {
            try
            {
                errorMessage = "";
                if (dataPayments == null || !dataPayments.Any() || dataPayments.Where(x=>!x.Estado).Any())
                {
                    errorMessage = "Exiten errores al momento de validar el archivo xml no se puede guardar";
                    return;
                }                
                var result = await PaymentsService.SavePaymentsElements(invoice, dataPayments.ToList(), paymentComplementModel);
                if (!result.Result)
                {
                    errorMessage = result.Message;
                    return;
                }
                successMessage = "Exito al guardar el comprobante de pago";
                await upXMLFile.ClearFiles();
                await upPDFFile.ClearFiles();
                paymentComplementModel.Reset();
                invoice = new InvoiceResponse();
                disableSave = true;

            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
            finally
            {
                isLoad = false;
            }
        }
    }
}
