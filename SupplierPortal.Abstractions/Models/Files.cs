namespace SupplierPortal.Abstractions.Models
{
    /// <summary>
    /// Clase para manejo simple de archivos
    /// </summary>
    public class Files
    {
        #region        
        /// <summary>
        /// Obtiene o establece nombre del archivo
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Obtiene o establece nombre original del archivo
        /// </summary>
        public string OriginalName { get; set; }
        /// <summary>
        /// Obtiene o establece nombre aleatorio del archivo.
        /// </summary>
        public string RandomName { get; set; }
        /// <summary>
        /// Obtiene o establece stream del archivo
        /// </summary>
        public Stream File { get; set; }
        /// <summary>
        /// Obtiene o establece el tipo de contenido del archivo
        /// </summary>
        public string ContentType { get; set; }
        /// <summary>
        /// Obtiene o establece tipo de codificacion del archivo
        /// </summary>
        public string ContentEncoding { get; set; }
        /// <summary>
        /// Obtiene o establece la extensión del archivo
        /// </summary>
        public string Extension { get; set; }
        #endregion

        private void GetExtension()
        {
            OriginalName = Name;
            if (Name.Contains('.'))
                Extension = Name.Split('.')[1];
            if (Name.ToLower().Contains($".csv"))
                ContentType = "text/csv";
            if (Name.ToLower().Contains($".pdf"))
                ContentType = "application/pdf";
            if (Name.ToLower().Contains($".xls"))
                ContentType = "application/vnd.ms-excel";
            if (Name.ToLower().Contains($".rtf"))
                ContentType = "application/rtf";
            if (Name.ToLower().Contains($".doc"))
                ContentType = "application/msword";
            if (Name.ToLower().Contains($".docx"))
                ContentType = "application/msword";
            if (Name.ToLower().Contains($".xml"))
                ContentType = "application/xml";
            if (Name.ToLower().Contains($".zip"))
                ContentType = "application/zip";
            if (Name.ToLower().Contains($".xlsx"))
                ContentType = "application/vnd.ms-excel";
            if (Name.ToLower().Contains($".jpg") || Name.ToLower().Contains($".jpeg"))
                ContentType = "image/jpeg";
            if (Name.ToLower().Contains($".png"))
                ContentType = "image/png";
            if (Name.ToLower().Contains($".heic") || Name.ToLower().Contains($".heif"))
            {
                ContentType = "image/jpeg";
                Extension = "jpeg";
            }
            Name = Name.Substring(0, Name.IndexOf("."));
            Guid myuuid = Guid.NewGuid();
            RandomName = $"{myuuid.ToString().Replace("-", "").ToUpper()}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.{Extension}";
        }
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="Files"/>
        /// </summary>
        /// <param name="name">nombre del archivo.</param>
        /// <param name="stream">stream del archivo.</param>
        public Files(string name, Stream stream)
        {
            Name = name;
            File = stream;
            ContentEncoding = "base64";
            GetExtension();
        }
    }
}
