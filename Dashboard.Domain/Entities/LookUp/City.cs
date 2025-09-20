using Dashboard.Domain.Common;

namespace Dashboard.Domain.Entities.LookUp;

public class City : BaseLookup
{
    
    public int CountryId { set; get; }
    public virtual Country? Country { set; get; }

}