namespace SupplierPortal.HttpSap.Models
{
    public class GoodReceipt : Result
     {
        [JsonProperty("result")]
        public List<GoodReceiptResult> Result;
    }
}
