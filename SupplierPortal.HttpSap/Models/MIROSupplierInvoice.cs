namespace SupplierPortal.HttpSap.Models
{
    public class MIROSupplierInvoice
    {
        [JsonProperty("SupplierInvoice")]
        public string SupplierInvoice { get; set; }

        [JsonProperty("FiscalYear")]
        public string FiscalYear { get; set; }

        [JsonProperty("CompanyCode")]
        public string CompanyCode { get; set; }

        [JsonProperty("DocumentDate")]
        public DateTime DocumentDate { get; set; }

        [JsonProperty("PostingDate")]
        public DateTime PostingDate { get; set; }

        [JsonProperty("CreationDate")]
        public DateTime CreationDate { get; set; }

        [JsonProperty("SuplrInvcLstChgDteTmeTxt")]
        public string SuplrInvcLstChgDteTmeTxt { get; set; }

        [JsonProperty("SupplierInvoiceIDByInvcgParty")]
        public string SupplierInvoiceIDByInvcgParty { get; set; }

        [JsonProperty("InvoicingParty")]
        public string InvoicingParty { get; set; }

        [JsonProperty("DocumentCurrency")]
        public string DocumentCurrency { get; set; }

        [JsonProperty("InvoiceGrossAmount")]
        public decimal InvoiceGrossAmount { get; set; }

        [JsonProperty("UnplannedDeliveryCost")]
        public decimal UnplannedDeliveryCost { get; set; }

        [JsonProperty("DocumentHeaderText")]
        public string DocumentHeaderText { get; set; }

        [JsonProperty("ReferenceDocument")]
        public string ReferenceDocument { get; set; }

        [JsonProperty("InvoiceReference")]
        public string InvoiceReference { get; set; }

        [JsonProperty("InvoiceReferenceFiscalYear")]
        public string InvoiceReferenceFiscalYear { get; set; }

        [JsonProperty("SupplierInvoiceIsCreditMemo")]
        public string SupplierInvoiceIsCreditMemo { get; set; }

        [JsonProperty("ManualCashDiscount")]
        public decimal ManualCashDiscount { get; set; }

        [JsonProperty("PaymentTerms")]
        public string PaymentTerms { get; set; }

        [JsonProperty("DueCalculationBaseDate")]
        public DateTime DueCalculationBaseDate { get; set; }

        [JsonProperty("CashDiscount1Percent")]
        public decimal CashDiscount1Percent { get; set; }

        [JsonProperty("CashDiscount1Days")]
        public int CashDiscount1Days { get; set; }

        [JsonProperty("CashDiscount2Percent")]
        public decimal CashDiscount2Percent { get; set; }

        [JsonProperty("CashDiscount2Days")]
        public int CashDiscount2Days { get; set; }

        [JsonProperty("NetPaymentDays")]
        public int NetPaymentDays { get; set; }

        [JsonProperty("AccountingDocumentType")]
        public string AccountingDocumentType { get; set; }

        [JsonProperty("SupplierInvoiceStatus")]
        public string SupplierInvoiceStatus { get; set; }

        [JsonProperty("IndirectQuotedExchangeRate")]
        public decimal IndirectQuotedExchangeRate { get; set; }

        [JsonProperty("DirectQuotedExchangeRate")]
        public decimal DirectQuotedExchangeRate { get; set; }

        [JsonProperty("PaymentMethod")]
        public string PaymentMethod { get; set; }

        [JsonProperty("AssignmentReference")]
        public string AssignmentReference { get; set; }

        [JsonProperty("SupplierPostingLineItemText")]
        public string SupplierPostingLineItemText { get; set; }

        [JsonProperty("TaxIsCalculatedAutomatically")]
        public bool TaxIsCalculatedAutomatically { get; set; }

        [JsonProperty("TaxDeterminationDate")]
        public DateTime TaxDeterminationDate { get; set; }

        [JsonProperty("TaxReportingDate")]
        public DateTime TaxReportingDate { get; set; }

        [JsonProperty("TaxFulfillmentDate")]
        public DateTime TaxFulfillmentDate { get; set; }

        [JsonProperty("JrnlEntryCntrySpecificRef1")]
        public string JrnlEntryCntrySpecificRef1 { get;  set; }
    }
}
