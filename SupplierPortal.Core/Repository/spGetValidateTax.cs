namespace SupplierPortal.Core.Repository
{
    internal class spGetValidateTax : StoreProcedure
    {
        public spGetValidateTax(IDbConnectContext dbConnectContext) : base((DbConnectContext)dbConnectContext)
        {
            StoreProcedureName = "GTS_PRC_ObtenerRetencionImpuestos";
            Owner = "dbo";
        }
        public string Regimen
        {
            get => GetPropertyValue<string>("Regimen");
            set => SetPropertyValue<string>("Regimen", value);
        }

        public string Conceptos
        {
            get => GetPropertyValue<string>("Conceptos");
            set => SetPropertyValue<string>("Conceptos", value);
        }
    }
    
}
