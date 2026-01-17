namespace SupplierPortal.Abstractions.Models
{
     public class SAPOrderDetail
     {
          public string NoOrden { get; set; }
          public string CodigoEmpresa { get; set; }
          public string Sucursal { get; set; }
          public string SucursalNombre { get; set; }
          public string Estado { get; set; }
          public string DocumentoId { get; set; }
          public string NoPartida { get; set; }
          public string SKU { get; set; }
          public string EstadoOC { get; set; }
          public string Descripcion { get; set; }
          public double Cantidad { get; set; }
          public double CantidadRecepcionada { get; set; }
          public double PrecioUnitario { get; set; }
          public double PrecioNeto { get; set; }
          public string Unidad { get; set; }
          public string MotivoRechazo { get; set; }
          public string CorreoEnvio { get; set; }
          public DateTime FechaCreacion { get; set; }
          public string CodigoImpuesto { get; set; }
          public bool Facturada { get; set; }
          public bool Devolucion { get; set; }
          public string GrupoCompras { get; set; }
          public string NoPartidaText { get; set; }
     }
}
