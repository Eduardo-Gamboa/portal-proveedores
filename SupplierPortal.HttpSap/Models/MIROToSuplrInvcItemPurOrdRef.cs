namespace SupplierPortal.HttpSap.Models
{
     public class MIROToSuplrInvcItemPurOrdRef
     {
          [JsonProperty("results")]
          public List<MIROResult> Results { get; set; }
     }

     public class MIROToSupplierInvoiceWhldgTax
     {
          [JsonProperty("results")]
          public List<MIROTaxResult> Results { get; set; }
     }
}
