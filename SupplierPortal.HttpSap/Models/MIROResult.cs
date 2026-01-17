namespace SupplierPortal.HttpSap.Models
{
    public class MIROResult
    {
        [JsonProperty("SupplierInvoiceItem")]
        public string SupplierInvoiceItem { get; set; }

        [JsonProperty("PurchaseOrder")]
        public string PurchaseOrder { get; set; }

        [JsonProperty("PurchaseOrderItem")]
        public string PurchaseOrderItem { get; set; }

        [JsonProperty("ReferenceDocument")]
        public string ReferenceDocument { get; set; }

        [JsonProperty("ReferenceDocumentFiscalYear")]
        public string ReferenceDocumentFiscalYear { get; set; }

        [JsonProperty("ReferenceDocumentItem")]
        public string ReferenceDocumentItem { get; set; }

        [JsonProperty("TaxCode")]
        public string TaxCode { get; set; }

        [JsonProperty("QuantityInPurchaseOrderUnit")]
        public string QuantityInPurchaseOrderUnit { get; set; }

        [JsonProperty("PurchaseOrderQtyUnitISOCode")]
        public string PurchaseOrderQtyUnitISOCode { get; set; }

        [JsonProperty("DocumentCurrency")]
        public string DocumentCurrency { get; set; }

        [JsonProperty("SupplierInvoiceItemAmount")]
        public string SupplierInvoiceItemAmount { get; set; }

        [JsonProperty("SupplierInvoiceItemText")]
        public string SupplierInvoiceItemText { get; set; }

          [JsonProperty("IsFinallyInvoiced")]
          public bool IsFinallyInvoiced { get; set; }
     }
}
