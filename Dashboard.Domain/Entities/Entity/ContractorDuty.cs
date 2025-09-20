using Dashboard.Domain.Common;
using Dashboard.Domain.Entities.LookUp;

namespace Dashboard.Domain.Entities.Entity;

// #Fourth Step of Agreement Form
public class ContractorDuty : BaseEntity
{
    public Decimal SubTotal { set; get; }
    public decimal Quantity { set; get; }
    public decimal Price { set; get; }

    public int UnitId { set; get; }
    public Unit? Unit { set; get; }

    public int DutyTypeId { set; get; }
    public DutyType? DutyType { set; get; }

    public int DutyResponsibilityId { set; get; }
    public virtual DutyResponsibility? DutyResponsibility { set; get; }

    public int MainContractId { get; set; }
    public virtual MainContract? MainContract { get; set; }
}