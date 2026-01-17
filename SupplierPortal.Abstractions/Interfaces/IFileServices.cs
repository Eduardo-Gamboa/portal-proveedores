using Microsoft.AspNetCore.Components.Forms;

namespace SupplierPortal.Abstractions.Interfaces
{
    /// <summary>
    ///  Representa el servicio para el manejo de archivos
    /// </summary>
    public interface IFileServices
    {
        /// <summary>
        /// Saves the documents.
        /// </summary>
        /// <param name="fileXml">The file XML.</param>
        /// <param name="filepdf">The filepdf.</param>
        /// <returns></returns>
        public Task<InvoiceResponse> SaveDocuments(IBrowserFile fileXml, IBrowserFile filepdf);
        /// <summary>
        /// Validates the XML document.
        /// </summary>
        /// <param name="fileXml">The file XML.</param>
        /// <returns></returns>
        public Task<InvoiceResponse> ValidateXmlDocument(IBrowserFile fileXml, List<SAPOrder> orders);
        /// <summary>
        /// Exports the excel.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data">The data.</param>
        /// <returns></returns>
        public Task<byte[]> ExportExcel<T>(DataRequest<T> data,List<TableColumn> columnNames);
        /// <summary>
        /// Exports the PDF.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data">The data.</param>
        /// <returns></returns>
        public Task<byte[]> ExportPdf<T>(DataRequest<T> data, List<TableColumn> columnNames);
        
        /// <summary>
        /// Exports the PDF with header information.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data">The data.</param>
        /// <param name="columnNames">The column names.</param>
        /// <param name="headerInfo">The header information.</param>
        /// <returns></returns>
        public Task<byte[]> ExportPdf<T>(DataRequest<T> data, List<TableColumn> columnNames, object headerInfo);
        
        /// <summary>
        /// Exports the Excel with header information.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data">The data.</param>
        /// <param name="columnNames">The column names.</param>
        /// <param name="headerInfo">The header information.</param>
        /// <returns></returns>
        public Task<byte[]> ExportExcel<T>(DataRequest<T> data, List<TableColumn> columnNames, object headerInfo);
        /// <summary>
        /// Validates the XML payment document.
        /// </summary>
        /// <param name="fileXml">The file XML.</param>
        /// <returns></returns>
        Task<InvoiceResponse> ValidateXmlPaymentDocument(IBrowserFile fileXml);
    }
}
