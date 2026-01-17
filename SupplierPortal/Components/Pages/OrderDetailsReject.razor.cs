namespace SupplierPortal.Components.Pages
{
    /// <summary>
    /// Componente para el envio de correos para rechazo de componentes
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Components.ComponentBase" />
    public partial class OrderDetailsReject
    {
        [Parameter] public SAPOrder Order { get; set; }
        [Parameter] public List<SAPOrderDetail> Details { get; set; }
        private bool isSending = false;
        private string message = "";
        private string successMessage = string.Empty;
        private string errorMessage = string.Empty;
        private int maxLength = 500;
        private async Task Close()
        {
            dialogService.Close(false);
        }
        private async Task Send()
        {           
            try
            {
                isSending = true;
                errorMessage = "";
                successMessage = "";
                if (string.IsNullOrEmpty(message))
                {
                    errorMessage = "Escriba un motivo de rechazo";
                    return;
                }
                var resultSend = await OrderServices.SendReject(message, Order, Details);
                if (!resultSend.Result)
                {
                    errorMessage = resultSend.Message;
                    return;
                }               
                var resultSave = await OrderServices.SaveOrderDetails(message, Order, Details);
                if (!resultSave.Result)
                {
                    errorMessage = resultSave.Message;
                    return;
                }
                successMessage = "Mensaje enviado";                
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return;
            }
            finally 
            { 
                isSending = false;
            }

        }
    }
}
