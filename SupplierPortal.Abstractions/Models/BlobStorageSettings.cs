namespace SupplierPortal.Abstractions.Models
{
    /// <summary>
    /// Clase para configuraciones del contenedor de archivos
    /// </summary>
    public class BlobStorageSettings
    {
        /// <summary>
        /// Obtiene o establece la ruta.
        /// </summary>
        /// <value>
        /// ruta de destino
        /// </value>
        public string Path { get; set; }
        /// <summary>
        /// Obtiene o establece patron de guardado para el archivo.
        /// </summary>
        /// <value>
        /// nombre del archivo.
        /// </value>
        public string FileName { get; set; }
    }
}

