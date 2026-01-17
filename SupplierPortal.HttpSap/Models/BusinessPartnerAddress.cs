namespace SupplierPortal.HttpSap.Models
{
    public class BusinessPartnerAddress
    {
        [JsonProperty("BusinessPartner")]
        public string BusinessPartner { get; set; }

        [JsonProperty("AddressID")]
        public string AddressID { get; set; }

        [JsonProperty("PostalCode")]
        public string PostalCode { get; set; }

        [JsonProperty("HouseNumber")]
        public string HouseNumber { get; set; }

        [JsonProperty("District")]
        public string District { get; set; }

        [JsonProperty("CityName")]
        public string CityName { get; set; }

        [JsonProperty("Region")]
        public string Region { get; set; }
    }

}

