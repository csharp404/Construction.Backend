using Dashboard.Domain.Common;
using Dashboard.Domain.Entities.Entity;

namespace Dashboard.Domain.Entities.LookUp;

public class DutyResponsibility : BaseLookup
{
    public virtual ICollection<ContractorDuty>? ContractsResponsibilities { get; set; }
}