namespace SupplierPortal.HttpSap.Models
{
    public class BusinessPartnerTaxt
    {
        [JsonProperty("BusinessPartner")]
        public string BusinessPartner { get; set; }

        [JsonProperty("BPTaxType")]
        public string BPTaxType { get; set; }

        [JsonProperty("BPTaxNumber")]
        public string BPTaxNumber { get; set; }

        [JsonProperty("BPTaxLongNumber")]
        public string BPTaxLongNumber { get; set; }

        [JsonProperty("AuthorizationGroup")]
        public string AuthorizationGroup { get; set; }
    }

}
