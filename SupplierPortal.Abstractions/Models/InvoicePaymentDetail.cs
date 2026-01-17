using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierPortal.Abstractions.Models
{
    public class InvoicePaymentDetail
    {
        public int Id { get; set; }
        public int ComplementoId { get; set; }
        public string UUID { get; set; }
        public string Serie { get; set; }
        public string Folio { get; set; }
        public string DocumentoId { get; set; }
        public decimal ImportePagado { get; set; }
        public string Moneda { get; set; }
        public int NoParcialidad { get; set; }
        public decimal ImporteSaldoAnterior { get; set; }
        public decimal ImporteSaldoInsoluto { get; set; }
        public DateTime FechaPago { get; set; }
        public string FormaDePago { get; set; }
        public decimal TipoCambio { get; set; }
    }
}
