using Dashboard.Domain.Common;
using Dashboard.Domain.Entities.LookUp;

namespace Dashboard.Domain.Entities.Entity;

// #Third Step of Agreement Form
public class ProjectAreaUnit : AuditableBaseEntity
{

    public required string ProjectAreaUnitName { get; set; }
    public required decimal Amount { get; set; }
    public required int UnitId { get; set; }
    public virtual Unit? Unit { get; set; }
    public int AgreementId { get; set; }
    public virtual Agreement? Agreement { get; set; }
}