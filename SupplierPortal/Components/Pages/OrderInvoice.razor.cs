using Microsoft.AspNetCore.Components.Forms;
using Radzen.Blazor;

namespace SupplierPortal.Components.Pages
{
     /// <summary>
     /// Componente para la carga de archivos
     /// </summary>
     /// <seealso cref="Microsoft.AspNetCore.Components.ComponentBase" />
     public partial class OrderInvoice
     {
          [Parameter] public List<SAPOrder> Orders { get; set; }
          private IBrowserFile xmlFile;
          private IBrowserFile pdfFile;
          private bool isValidXml = false;
          private bool isValidPdf = false;
          private bool isLoad = false;
          private bool disableUpload = true;
          private bool esNotaCredito = false;
          private RadzenUpload uploadXML;
          List<SAPReceiptDetail> OrdersDetails = new List<SAPReceiptDetail>();
          InvoiceTaxDetails TaxDetails = new InvoiceTaxDetails();
          private string errorMessage = string.Empty;

          /// <summary>
          /// Method invoked when the component is ready to start, having received its
          /// initial parameters from its parent in the render tree.
          /// Override this method if you will perform an asynchronous operation and
          /// want the component to refresh when that operation is completed.
          /// </summary>
          protected override async Task OnInitializedAsync()
          {

               await base.OnInitializedAsync();

          }

          private async Task Close()
          {
               DialogService.Close();
          }
          private async Task OpenDetailsInvoice()
          {
               try
               {
                    if (!isValidXml || !isValidPdf)
                    {
                         errorMessage = "No se puede cargar los documentos ya que no son validos";
                         return;
                    }
                    var response = await FileServices.SaveDocuments(xmlFile, pdfFile);
                    if (!response.Result)
                    {
                         errorMessage = response.Message;
                         return;
                    }
                    response.EsNotaCredito = esNotaCredito;
                    response.ReceiptDetails = OrdersDetails;
                    response.TaxDetails = TaxDetails;
                    DialogService.Close(response);

               }
               catch (Exception ex)
               {
                    errorMessage = ex.Message;
               }

          }
          private async Task OnChange(UploadChangeEventArgs value, string name)
          {
               try
               {
                    isLoad = true;
                    if (!value.Files.Any())
                    {
                         switch (name)
                         {
                              case "pdf":
                                   isValidPdf = false;
                                   break;
                              case "xml":
                                   isValidXml = false;
                                   break;
                         }
                         if (!isValidPdf || !isValidXml)
                              disableUpload = true;
                         return;
                    }
                    switch (name)
                    {
                         case "pdf":
                              pdfFile = value.Files.ElementAt(0).Source;
                              isValidPdf = true;
                              errorMessage = "";
                              break;
                         case "xml":
                              xmlFile = value.Files.ElementAt(0).Source;
                              var response = await FileServices.ValidateXmlDocument(xmlFile, Orders);
                              if (!response.Result)
                              {
                                   errorMessage = response.Message;
                                   isValidXml = false;
                                   break;
                              }
                              OrdersDetails = response.ReceiptDetails;
                              esNotaCredito = response.EsNotaCredito;
                              TaxDetails = response.TaxDetails;
                              isValidXml = true;
                              errorMessage = "";
                              break;
                    }
                    if (isValidPdf && isValidXml)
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


     }
}
