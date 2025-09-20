using Dashboard.Domain.Common;
using Dashboard.Domain.Entities.Entity;

namespace Dashboard.Domain.Entities.LookUp;

public class DutyType : BaseLookup
{
    public virtual ICollection<ContractorDuty>? ContractsDuties { get; set; }
}