namespace SupplierPortal.HttpSap.Models
{
     public class MIRORequest
     {
          [JsonProperty("CompanyCode")]
          public string CompanyCode { get; set; }

          [JsonProperty("DocumentDate")]
          [JsonConverter(typeof(DateFormatConverter), "yyyy-MM-ddTHH:mm:ss")]
          public DateTime DocumentDate { get; set; }

          [JsonProperty("PostingDate")]
          [JsonConverter(typeof(DateFormatConverter), "yyyy-MM-ddTHH:mm:ss")]
          public DateTime PostingDate { get; set; }

          [JsonProperty("SupplierInvoiceIDByInvcgParty")]
          public string SupplierInvoiceIDByInvcgParty { get; set; }

          [JsonProperty("DocumentCurrency")]
          public string DocumentCurrency { get; set; }

          [JsonProperty("InvoiceGrossAmount")]
          public string InvoiceGrossAmount { get; set; }

          [JsonProperty("DocumentHeaderText")]
          public string DocumentHeaderText { get; set; }

          [JsonProperty("DueCalculationBaseDate")]
          [JsonConverter(typeof(DateFormatConverter), "yyyy-MM-ddTHH:mm:ss")]
          public DateTime DueCalculationBaseDate { get; set; }

          [JsonProperty("AccountingDocumentType")]
          public string AccountingDocumentType { get; set; }

          [JsonProperty("AssignmentReference")]
          public string AssignmentReference { get; set; }

          [JsonProperty("SupplierPostingLineItemText")]
          public string SupplierPostingLineItemText { get; set; }

          [JsonProperty("TaxIsCalculatedAutomatically")]
          public bool TaxIsCalculatedAutomatically { get; set; }

          [JsonProperty("SupplierInvoiceIsCreditMemo", NullValueHandling = NullValueHandling.Ignore)]
          public string? SupplierInvoiceIsCreditMemo { get; set; }

          [JsonProperty("InvoiceReference", NullValueHandling = NullValueHandling.Ignore)]
          public string? InvoiceReference { get; set; }

          [JsonProperty("InvoiceReferenceFiscalYear", NullValueHandling = NullValueHandling.Ignore)]
          public string? InvoiceReferenceFiscalYear { get; set; }

          [JsonProperty("TaxDeterminationDate")]
          [JsonConverter(typeof(DateFormatConverter), "yyyy-MM-ddTHH:mm:ss")]
          public DateTime TaxDeterminationDate { get; set; }

          [JsonProperty("JrnlEntryCntrySpecificRef1")]
          public string JrnlEntryCntrySpecificRef1 { get; set; }

          [JsonProperty("to_SuplrInvcItemPurOrdRef")]
          public MIROToSuplrInvcItemPurOrdRef ToSuplrInvcItemPurOrdRef { get; set; }

          [JsonProperty("to_SupplierInvoiceWhldgTax", NullValueHandling = NullValueHandling.Ignore)]
          public MIROToSupplierInvoiceWhldgTax? ToSupplierInvoiceWhldgTax { get; set; }
     }
}
