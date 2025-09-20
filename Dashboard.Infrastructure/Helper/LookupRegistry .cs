using Dashboard.Domain.Entities.LookUp;

namespace Dashboard.Infrastructure.Helper
{
    public class LookupRegistry
    {
        public Dictionary<string, Type> LookupMap { get; } = new()
        {
            { "city", typeof(City) },
            { "country", typeof(Country) },
            { "constructor", typeof(Constructor) },
            { "contractmodel", typeof(ContractModel) },
            { "contracttype", typeof(ContractType) },
            { "dutyresponsibility", typeof(DutyResponsibility) },
            { "dutytype", typeof(DutyType) },
            { "maincontracttype", typeof(MainContractType) },
            { "material", typeof(Material) },
            { "paymentmethod", typeof(PaymentMethod) },
            { "service", typeof(Service) },
            { "supplier", typeof(Supplier) },
            { "unit", typeof(Unit) }
        };
    }
}