using Dashboard.Domain.Common;
using Dashboard.Domain.Entities.LookUp;

namespace Dashboard.Domain.Entities.Entity;

// #Second Step of Agreement Form
public class AgreementService : BaseEntity
{
    public int AgreementId { get; set; }
    public Agreement? Agreement { get; set; }

    public int ServiceId { get; set; }
    public Service? Service { get; set; }
}