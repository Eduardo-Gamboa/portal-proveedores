namespace SupplierPortal.HttpSap.Models
{
    public class BusinessPartnerRole
    {
        [JsonProperty("BusinessPartner")]
        public string BusinessPartner { get; set; }

        [JsonProperty("BusinessPartnerRole")]
        public string BusinessPartnerRoleData { get; set; }

        [JsonProperty("ValidTo")]
        public DateTime ValidTo { get; set; }

        [JsonProperty("AuthorizationGroup")]
        public string AuthorizationGroup { get; set; }
    }


}
