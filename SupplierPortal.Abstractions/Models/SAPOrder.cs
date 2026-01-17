namespace SupplierPortal.Abstractions.Models
{
     /// <summary>
     /// Clase para la informacion de la order de compra
     /// </summary>
     public class SAPOrder
     {
          public bool Seleccionada { get; set; }
          public string NoOrden { get; set; }
          public string RFC { get; set; }
          public string RazonSocial { get; set; }
          public string Plaza { get; set; }
          public string PlazaDescripcion { get; set; }
          public string Sucursal { get; set; }
          public string SucursalDescripcion { get; set; }
          public string Moneda { get; set; }
          public DateTime FechaCreacion { get; set; }
          public DateTime? FechaEntrega { get; set; }
          public string TipoOrden { get; set; }
          public string TipoOrdenDescripcion { get; set; }
          public double Importe { get; set; }
          public string Estado { get; set; }
          public string ProveedorId { get; set; }
          public string ProveedorRFC { get; set; }
          public string ProveedorRazonSocial { get; set; }
          public string TipoFactura { get; set; }

          public List<SAPOrderDetail>? OrderDetails { get; set; }
     }
}
