namespace SupplierPortal.Abstractions.Models
{
     public class SAPPayment
     {
          public string NumeroDocumento { get; set; }
          public int Ejercicio { get; set; }
          public string CodigoRazonSocial { get; set; }
          public DateTime FechaContable { get; set; }
          public string TipoDocumento { get; set; }
          public string DocumentoRelacionado { get; set; }
          public string DocumentoMarketing { get; set; }
          public string Moneda { get; set; }
          public string Proveedor { get; set; }
          public double Importe { get; set; }
          public bool Pagocancelado { get; set; }
          public bool PagoDeCancelación { get; set; }
     }
}
