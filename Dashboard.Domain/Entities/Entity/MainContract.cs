using System.Diagnostics.Contracts;
using Dashboard.Domain.Common;
using Dashboard.Domain.Entities.LookUp;

namespace Dashboard.Domain.Entities.Entity;

// #Fourth Step of Agreement Form
public class MainContract : AuditableBaseEntity
{
    public Decimal Total { get; set; }
    public DateOnly StartDate { set; get; }
    public DateOnly EndDate { set; get; }

    public int AgreementId { set; get; }
    public virtual Agreement? Agreement { get; set; }

    public int TypeId { get; set; }
    public virtual MainContractType? Type { get; set; }

    public int ConstructorId { get; set; }
    public virtual Constructor? Constructor { get; set; }

    public ICollection<ContractorDuty>? ContractorDuty { get; set; }
}