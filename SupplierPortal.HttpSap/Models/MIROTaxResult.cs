namespace SupplierPortal.HttpSap.Models
{
    public class MIROTaxResult
    {

          [JsonProperty("WithholdingTaxType")]
          public string WithholdingTaxType { get; set; }

          [JsonProperty("DocumentCurrency")]
          public string DocumentCurrency { get; set; }

          [JsonProperty("WithholdingTaxCode")]
          public string WithholdingTaxCode { get; set; }

          [JsonProperty("WithholdingTaxBaseAmount")]
          public string WithholdingTaxBaseAmount { get; set; }

          [JsonProperty("ManuallyEnteredWhldgTaxAmount")]
          public string ManuallyEnteredWhldgTaxAmount { get; set; }

          [JsonProperty("WhldgTaxIsEnteredManually")]
          public bool WhldgTaxIsEnteredManually { get; set; }

          [JsonProperty("WhldgTaxBaseIsEnteredManually")]
          public bool WhldgTaxBaseIsEnteredManually { get; set; }
     }
}
