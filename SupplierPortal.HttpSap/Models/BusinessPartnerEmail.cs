namespace SupplierPortal.HttpSap.Models
{
    public class BusinessPartnerEmail
    {
        [JsonProperty("BusinessPartner")]
        public string BusinessPartner { get; set; }

        [JsonProperty("AddressID")]
        public string AddressID { get; set; }

        [JsonProperty("Person")]
        public string Person { get; set; }

        [JsonProperty("OrdinalNumber")]
        public string OrdinalNumber { get; set; }

        [JsonProperty("EmailAddress")]
        public string EmailAddress { get; set; }

        [JsonProperty("ValidityStartDate")]
        public DateTime ValidityStartDate { get; set; }

        [JsonProperty("ValidityEndDate")]
        public string ValidityEndDate { get; set; }
    }

}
