namespace SupplierPortal.HttpSap.Models
{
    public class PurchaseOrders : Result
     {
        [JsonProperty("result")]
        public List<PurchaseResult> Result { get; set; }
    }
}
