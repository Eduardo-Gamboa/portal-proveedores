namespace SupplierPortal.HttpSap.Models
{
     public class Result
     {
          [JsonProperty("Code")]
          public string Code { get; set; }

          [JsonProperty("MessageIDCPI")]
          public string MessageIDCPI { get; set; }

          [JsonProperty("Error")]
          public string Error { get; set; }
     }

}
