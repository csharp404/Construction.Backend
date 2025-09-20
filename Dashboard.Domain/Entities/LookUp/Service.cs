using Dashboard.Domain.Common;
using Dashboard.Domain.Entities.Entity;

namespace Dashboard.Domain.Entities.LookUp;

public class Service : BaseLookup
{
    public ICollection<AgreementService>? Agreements { get; set; } 
}