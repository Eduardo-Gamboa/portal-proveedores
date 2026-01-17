namespace SupplierPortal.HttpSap.Models
{
    public class BusinessPartner : Result
     {
        [JsonProperty("result")]
        public List<BusinessPartnerResult> Result { get; set; }
    }    
}
