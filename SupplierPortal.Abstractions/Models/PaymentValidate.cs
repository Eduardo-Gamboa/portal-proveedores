namespace SupplierPortal.Abstractions.Models
{
    public class PaymentValidate
    {
        public string Serie { get; set; }
        public string Folio { get; set; }
        public string UUID { get; set; }
        public string NumeroDocumento { get; set; }
        public double Importe { get; set; }
        public bool Estado { get; set; }
        public string Mensaje { get; set; }
        public string DocumentoIdSAP { get; set; }
    }
}
