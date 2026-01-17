namespace SupplierPortal.Abstractions.Models
{
    public class PaymentD
    {
        public string UUID { get; set; }
        public string Serie { get; set; }
        public string Folio { get; set; }
        public string DocumentoId { get; set; }
        public double ImportePagado { get; set; }
        public string Moneda { get; set; }
        public string NoParcialidad { get; set; }
        public double ImporteSaldoAnterior { get; set; }
        public double ImporteSaldoInsoluto { get; set; }
        public DateTime FechaPago { get; set; }
        public string FormaDePago { get; set; }
    }
}
