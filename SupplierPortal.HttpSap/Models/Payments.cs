namespace SupplierPortal.HttpSap.Models
{
     public class Payments : Result
     {
          [JsonProperty("result")]
          public List<PaymentsResult> Result;
     }
}
