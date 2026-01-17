

namespace SupplierPortal.BlobStorages.Services
{
    /// <summary>
    ///  Implementación del servicio para el almacenamiento de archivos
    /// </summary>
    /// <seealso cref="SupplierPortal.BlobStorages.Interfaces.IBlobStorageServices" />
    public class BlobStorageServices : IBlobStorageServices
    {             
        private IDataSettingsServices _blobStorageDataServices;
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="BlobStorageServices"/>
        /// </summary>
        /// <param name="data">The data.</param>
        public BlobStorageServices(IDataSettingsServices data)
        {
            _blobStorageDataServices = data;            
        }
        /// <summary>
        /// Subir un archivo
        /// </summary>
        /// <param name="file">El archivo</param>
        /// <returns></returns>
        public async Task<string> UploadFile(Files file)
        {
            BlobStorageSettings? settings = await _blobStorageDataServices.GetBlobStorageSettings();
            string url;
            var path = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", file.RandomName);
            if (!Directory.Exists(Path.GetDirectoryName(path)))
                Directory.CreateDirectory(Path.GetDirectoryName(path));
            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.File.CopyToAsync(stream);
            }
            return $"{path}/{file.RandomName}";
                      
        }
    }
}
