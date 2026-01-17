namespace SupplierPortal.HttpSap.Interfaces
{
    public interface IBusinessPartnerServices
    {
        public Task<GenericResult<BusinessPartner>> GetBusinessPartner(string filter);
        public Task<GenericResult<BusinessPartner>> GetBusinessPartnerById(string Id);
        public Task<GenericResult<BusinessPartner>> GetBusinessPartnerByType(string Id);
        public Task<GenericResult<BusinessPartner>> GetBusinessPartnerEmployees();
        public Task<GenericResult<BusinessPartner>> GetBusinessPartnerSuppliners();
        public Task<GenericResult<BusinessPartner>> GetBusinessPartnerEnabledEmployees();
        public Task<GenericResult<BusinessPartner>> GetBusinessPartnerEnabledSupliners();
    }
}
