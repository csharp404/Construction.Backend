using Dashboard.Domain.Common;
using Dashboard.Domain.Entities.Entity;

namespace Dashboard.Domain.Entities.LookUp;

public class MainContractType : BaseLookup
{
    public virtual ICollection<MainContract>? Contracts { get; set; }
}