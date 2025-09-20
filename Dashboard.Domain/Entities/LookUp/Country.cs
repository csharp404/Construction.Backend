using Dashboard.Domain.Common;

namespace Dashboard.Domain.Entities.LookUp;

public class Country : BaseLookup
{
    
    public virtual ICollection<City>? City { get; set; }
}