using Microsoft.AspNetCore.Components.Web;
using SupplierPortal.Abstractions.Enumerations;
using SupplierPortal.Abstractions.Models;
using SupplierPortal.Core.Services;
using SupplierPortal.HttpSap.Models;
using System.Text.Json;

namespace SupplierPortal.Components.Pages
{
    public partial class InvoiceDetails
    {
        [CascadingParameter] public List<BreadcrumbItem> PageBreadcrumbs { get; set; }
        [CascadingParameter(Name = "SelectedProvider")] public SelectedProvider SelectedProvider { get; set; }
        public string PageTitle { get; set; } = "Detalle de factura";
        [Parameter]
        public string UUID { get; set; } = string.Empty;
        public SAPInvoice? Invoice { get; set; }

        private List<InvoicePaymentDetail> paymentComplementDetails { get; set; } = new List<InvoicePaymentDetail>();
        private List<SAPInvoice> creditNotes { get; set; } = new List<SAPInvoice>();

        private User? user;
        private bool isInvoiceVisible = true;
        private bool isSupplinerNameVisible = true;
        private string proveedorId = string.Empty;
        private string providerName = string.Empty;

        public string Status { 
            get {
                var total = Invoice?.Importe ?? 0;
                var paymentsTotal = paymentComplementDetails?.Sum(p => p.ImportePagado) ?? 0;
                var creditNotesTotal = creditNotes?.Sum(c => c.Importe) ?? 0;
                var balance = Convert.ToDouble(paymentsTotal) + creditNotesTotal;
                if (balance == 0) return "Abierto";
                if (total > balance) return "Pagado parcial";
                if (balance >= total) return "Pagado";
                return "-";
            }
        }

        /// <summary>
        /// Invoca los metodos que cargan la informacion para mostrar al usuario
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            LoadPageBreadcrumbs();
            await base.OnInitializedAsync();
        }

        /// <summary>
        /// Obtiene la factura seleccionada despues de haber renderizado el componente
        /// </summary>
        /// <param name="firstRender"></param>
        /// <returns></returns>
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            Invoice = (await sapService.GetInvoice(UUID)).FirstOrDefault();
            if (Invoice is not null && firstRender)
            {
                paymentComplementDetails = await sapService.GetInvoicePayments(Invoice);
                creditNotes = await sapService.GetInvoicesReferences(Invoice?.NoFactura);
                StateHasChanged();
            }
            if (SelectedProvider.Usuario != null && SelectedProvider.Usuario != proveedorId)
            {
                await LoadDataProvider();
                StateHasChanged();
            }
        }

        /// <summary>
        /// Carga los datos del proveedor seleccionado o en su defecto del proveedor ligado al usuario actual.
        /// </summary>
        /// <returns></returns>
        private async Task LoadDataProvider()
        {
            user = await AccountService.GetUser();
            isInvoiceVisible = false;
            if (user?.RolId == (int)RolType.Proveedor)
            {
                proveedorId = user?.Usuario;
                providerName = $"{user?.Usuario}-{user?.Nombre}";
                isInvoiceVisible = true;
            }
            isSupplinerNameVisible = false;
            if (user?.RolId == (int)RolType.Administrador || user?.RolId == (int)RolType.Comprador)
            {
                proveedorId = SelectedProvider.Usuario;
                providerName = $"{SelectedProvider.Usuario}-{SelectedProvider.Nombre}";
                isSupplinerNameVisible = true;
            }
        }

        /// <summary>
        /// Carga la informacion del breadcrumb
        /// </summary>
        private void LoadPageBreadcrumbs()
        {
            PageBreadcrumbs.Clear();
            PageBreadcrumbs.Add(new BreadcrumbItem { Title = "Listado de Facturas", Url = "/invoices", IsActive = false });
            PageBreadcrumbs.Add(new BreadcrumbItem { Title = PageTitle, Url = "/invoice-details", IsActive = true });
        }
    }
}
