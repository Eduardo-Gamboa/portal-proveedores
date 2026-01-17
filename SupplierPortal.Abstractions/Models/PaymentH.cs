namespace SupplierPortal.Abstractions.Models
{
    public class PaymentH
    {
        public string RutalXml { get; set; }
        public string RutaPdf { get; set; }
        public string Serie { get; set; }
        public string Folio { get; set; }
        public string UUID { get; set; }
        public double MontoTotal { get; set; }
        public DateTime Fecha { get; set; }
    }
}
