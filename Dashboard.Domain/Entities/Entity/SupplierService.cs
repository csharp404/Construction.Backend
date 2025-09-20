using Dashboard.Domain.Common;
using Dashboard.Domain.Entities.LookUp;

namespace Dashboard.Domain.Entities.Entity;

// #Fifth Step of Agreement Form
public class SupplierService : AuditableBaseEntity
{

    public required string RepresentativeName { get; set; }
    public required int MaterialId { get; set; }
    public virtual Material? Material { get; set; }
    public int SupplierId { get; set; }
    public virtual Supplier? Supplier { get; set; }
    public int AgreementId { get; set; }
    public virtual Agreement? Agreement { get; set; }
}