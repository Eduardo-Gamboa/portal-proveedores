namespace SupplierPortal.Abstractions.Models
{
    public class Notifications
    {
        public string? gcs_Folio { get; set; }
        public string? gcs_Titulo { get; set; }
        public string? gcs_Descripcion { get; set; }
        public DateTime? gcs_FechaVigencia { get; set; }
        public string? gcs_Imagen { get; set; }
        public DateTime gcs_FechaAlta { get; set; }
        public string? gcs_UsuarioAlta { get; set; }
        public DateTime? gcs_FechaEdicion { get; set; }
        public string? gcs_UsuarioEdita { get; set; }
        public string? gcs_Activo { get; set; }
        public string? gcs_modoalerta { get; set; }
        public string? gcs_Tipo { get; set; }

    }
}
