namespace SupplierPortal.HttpSap.Models
{
    public class MIROResponse
    {
        [JsonProperty("SupplierInvoice")]
        public string SupplierInvoice { get; set; }

        [JsonProperty("FiscalYear")]
        public int FiscalYear { get; set; }

        [JsonProperty("SupplierInvoiceItem")]
        public string SupplierInvoiceItem { get; set; }

        [JsonProperty("PurchaseOrder")]
        public string PurchaseOrder { get; set; }

        [JsonProperty("PurchaseOrderItem")]
        public string PurchaseOrderItem { get; set; }

        [JsonProperty("Plant")]
        public string Plant { get; set; }

        [JsonProperty("ReferenceDocument")]
        public string ReferenceDocument { get; set; }

        [JsonProperty("ReferenceDocumentFiscalYear")]
        public string ReferenceDocumentFiscalYear { get; set; }

        [JsonProperty("ReferenceDocumentItem")]
        public string ReferenceDocumentItem { get; set; }

        [JsonProperty("IsSubsequentDebitCredit")]
        public string IsSubsequentDebitCredit { get; set; }

        [JsonProperty("TaxCode")]
        public string TaxCode { get; set; }

        [JsonProperty("TaxJurisdiction")]
        public string TaxJurisdiction { get; set; }

        [JsonProperty("DocumentCurrency")]
        public string DocumentCurrency { get; set; }

        [JsonProperty("SupplierInvoiceItemAmount")]
        public string SupplierInvoiceItemAmount { get; set; }

        [JsonProperty("PurchaseOrderQuantityUnit")]
        public string PurchaseOrderQuantityUnit { get; set; }

        [JsonProperty("PurchaseOrderQtyUnitSAPCode")]
        public string PurchaseOrderQtyUnitSAPCode { get; set; }

        [JsonProperty("PurchaseOrderQtyUnitISOCode")]
        public string PurchaseOrderQtyUnitISOCode { get; set; }

        [JsonProperty("QuantityInPurchaseOrderUnit")]
        public string QuantityInPurchaseOrderUnit { get; set; }

        [JsonProperty("PurchaseOrderPriceUnit")]
        public string PurchaseOrderPriceUnit { get; set; }

        [JsonProperty("PurchaseOrderPriceUnitSAPCode")]
        public string PurchaseOrderPriceUnitSAPCode { get; set; }

        [JsonProperty("PurchaseOrderPriceUnitISOCode")]
        public string PurchaseOrderPriceUnitISOCode { get; set; }

        [JsonProperty("QtyInPurchaseOrderPriceUnit")]
        public string QtyInPurchaseOrderPriceUnit { get; set; }

        [JsonProperty("SuplrInvcDeliveryCostCndnType")]
        public string SuplrInvcDeliveryCostCndnType { get; set; }

        [JsonProperty("SuplrInvcDeliveryCostCndnStep")]
        public string SuplrInvcDeliveryCostCndnStep { get; set; }

        [JsonProperty("SuplrInvcDeliveryCostCndnCount")]
        public string SuplrInvcDeliveryCostCndnCount { get; set; }

        [JsonProperty("SupplierInvoiceItemText")]
        public string SupplierInvoiceItemText { get; set; }

        [JsonProperty("FreightSupplier")]
        public string FreightSupplier { get; set; }

        [JsonProperty("IsNotCashDiscountLiable")]
        public string IsNotCashDiscountLiable { get; set; }
    }
}
