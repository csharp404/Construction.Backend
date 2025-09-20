using Dashboard.Domain.Common;
using Dashboard.Domain.Entities.LookUp;

namespace Dashboard.Domain.Entities.Entity;

// #Sixth Step of Agreement Form
public class QuantityBill : AuditableBaseEntity
{

    public required int MaterialId { get; set; }
    public virtual Material? Material { get; set; }
    public int UnitId { get; set; }
    public virtual Unit? Unit { get; set; }
    public required decimal Ammount { get; set; }
    public required decimal Price { get; set; }
    public int AgreementId { get; set; }
    public virtual Agreement? Agreement { get; set; }
}