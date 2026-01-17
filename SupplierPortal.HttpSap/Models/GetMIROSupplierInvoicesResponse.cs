namespace SupplierPortal.HttpSap.Models
{
    public class GetMIROSupplierInvoicesResponse : Result
     {
        [JsonProperty("result")]
        public List<MIROSupplierInvoice> Result { get; set; }
    }
}
