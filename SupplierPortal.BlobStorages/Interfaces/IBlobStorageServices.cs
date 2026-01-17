

namespace SupplierPortal.BlobStorages.Interfaces
{
    /// <summary>
    ///  Representa el servicio para el almacenamiento de archivos
    /// </summary>
    public interface IBlobStorageServices
    {
        /// <summary>
        /// Subir un archivo
        /// </summary>
        /// <param name="file">El archivo</param>
        /// <returns></returns>
        public Task<string> UploadFile(Files file);
    }
}
