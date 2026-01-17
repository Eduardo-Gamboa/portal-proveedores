namespace SupplierPortal.HttpSap.Models
{
    public class BusinessPartnerResult
    {
        [JsonProperty("BusinessPartner")]
        public string BusinessPartner { get; set; }

        [JsonProperty("BusinessPartnerFullName")]
        public string BusinessPartnerFullName { get; set; }

        [JsonProperty("FirstName")]
        public string FirstName { get; set; }

        [JsonProperty("LastName")]
        public string LastName { get; set; }

        [JsonProperty("BusinessPartnerCategory")]
        public string BusinessPartnerCategory { get; set; }

        [JsonProperty("BusinessPartnerGrouping")]
        public string BusinessPartnerGrouping { get; set; }

        [JsonProperty("BusinessPartnerIsBlocked")]
        public string BusinessPartnerIsBlocked { get; set; }

        [JsonProperty("BusinessPartnerType")]
        public string BusinessPartnerType { get; set; }

        [JsonProperty("CorrespondenceLanguage")]
        public string CorrespondenceLanguage { get; set; }

        [JsonProperty("IsNaturalPerson")]
        public string IsNaturalPerson { get; set; }

        [JsonProperty("Language")]
        public string Language { get; set; }

        [JsonProperty("OrganizationBPName1")]
        public string OrganizationBPName1 { get; set; }

        [JsonProperty("OrganizationBPName2")]
        public string OrganizationBPName2 { get; set; }

        [JsonProperty("adress")]
        public List<BusinessPartnerAddress> Adress { get; set; }

        [JsonProperty("mail")]
        public List<BusinessPartnerEmail> Mail { get; set; }

        [JsonProperty("role")]
        public List<BusinessPartnerRole> Role { get; set; }

        [JsonProperty("taxt")]
        public List<BusinessPartnerTaxt> Taxt { get; set; }
    }

}
