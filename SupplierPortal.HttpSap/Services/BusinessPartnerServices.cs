namespace SupplierPortal.HttpSap.Services
{
    public class BusinessPartnerServices : IBusinessPartnerServices
    {
        readonly IHttpSAPClientService _httpSapService;

        public BusinessPartnerServices(IHttpSAPClientService httpSapService)
        {
            this._httpSapService = httpSapService;
        }

        public async Task<GenericResult<BusinessPartner>?> GetBusinessPartner(string filter)
        {
            var response = await _httpSapService.Get<BusinessPartner>("BusinessPartner", $"{filter}");
            return new GenericResult<BusinessPartner>() { Result = response.Status, Data = response.Data, Errors = !string.IsNullOrEmpty(response.Errors) ? new List<string>() { response.Errors } : new List<string>() };
        }

        public async Task<GenericResult<BusinessPartner>?> GetBusinessPartnerById(string Id)
        {
            return await GetBusinessPartner($"?$filter=BusinessPartner eq '{Id}'");            
        }

        public async Task<GenericResult<BusinessPartner>?> GetBusinessPartnerByType(string Id)
        {
            return await GetBusinessPartner($"?$filter=BusinessPartnerType eq '{Id}'");            
        }

        public async Task<GenericResult<BusinessPartner>?> GetBusinessPartnerEmployees()
        {
            return await GetBusinessPartner("?$filter=BusinessPartnerType eq '0003'");           
        }

        public async Task<GenericResult<BusinessPartner>?> GetBusinessPartnerEnabledEmployees()
        {
            return await GetBusinessPartner("?$filter=BusinessPartnerType eq '0003' and BusinessPartnerIsBlocked eq false");          
        }

        public async Task<GenericResult<BusinessPartner>?> GetBusinessPartnerEnabledSupliners()
        {
            return await GetBusinessPartner("?$filter=BusinessPartnerType eq 'Z101' or BusinessPartnerType eq 'Z102' or BusinessPartnerType eq 'Z103' or BusinessPartnerType eq 'Z104' or BusinessPartnerType eq 'Z109' and BusinessPartnerIsBlocked eq false");           
        }

        public async Task<GenericResult<BusinessPartner>?> GetBusinessPartnerSuppliners()
        {
            return await GetBusinessPartner("?$filter=BusinessPartnerType eq 'Z101' or BusinessPartnerType eq 'Z102' or BusinessPartnerType eq 'Z103' or BusinessPartnerType eq 'Z104' or BusinessPartnerType eq 'Z109'");            
        }
    }
}
