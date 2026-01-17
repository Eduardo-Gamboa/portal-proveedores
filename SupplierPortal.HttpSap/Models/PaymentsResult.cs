namespace SupplierPortal.HttpSap.Models
{
     public class PaymentsResult
     {
          [JsonProperty("CompanyCode")]
          public string CompanyCode;

          [JsonProperty("FiscalYear")]
          public int FiscalYear;

          [JsonProperty("AccountingDocument")]
          public string AccountingDocument;

          [JsonProperty("ClearingAccountingDocument")]
          public string ClearingAccountingDocument;

          [JsonProperty("Supplier")]
          public string Supplier;

          [JsonProperty("PostingDate")]
          public DateTime PostingDate;

          [JsonProperty("AccountingDocumentType")]
          public string AccountingDocumentType;

          [JsonProperty("TransactionCurrency")]
          public string TransactionCurrency;

          [JsonProperty("OriginalReferenceDocument")]
          public string OriginalReferenceDocument;

          [JsonProperty("IsReversal")]
          public bool IsReversal;

          [JsonProperty("IsReversed")]
          public bool IsReversed;

          [JsonProperty("ExchangeRate")]
          public double ExchangeRate;

          [JsonProperty("AmountInTransactionCurrency")]
          public double AmountInTransactionCurrency;

          [JsonProperty("OriginalReferenceDocumentR")]
          public string OriginalReferenceDocumentR;
     }
}
