using Dashboard.Domain.Common;
using Dashboard.Domain.Entities.LookUp;

namespace Dashboard.Domain.Entities.Entity;

// #First Step of Agreement Form
public class Agreement : AuditableBaseEntity
{

    public int ProjectNumber { get; set; }
    public DateOnly AgreementDate { get; set; }
    public required string ProjectName { get; set; }
    public required string BusinessSector { get; set; }
    public DateOnly EstimatedStartDate { get; set; }
    public DateOnly EstimatedEndDate { get; set; }
    public int CountryId { get; set; }
    public virtual Country? Country { get; set; }
    public int CityId { get; set; }
    public virtual City? City { get; set; }
    public decimal DrillingQuantity { get; set; }
    public decimal ProjectArea { get; set; }
    public bool IsSubmitted { get; set; } = false;


    public required int ClientId { get; set; }
    public virtual Client? Client { get; set; }

    public virtual LandInformation? LandInformation { get; set; }
    public virtual AgreementPayment? AgreementPayment { get; set; }
    public ICollection<AgreementService>? Services { get; set; }

    public ICollection<MainContract>? MainContracts { get; set; }
    public ICollection<ProjectAreaUnit>? ProjectAreaUnits { get; set; }
    public ICollection<SupplierService>? SupplierServices { get; set; }
    public ICollection<QuantityBill>? QuantityBills { get; set; }
    public ICollection<Attachment>? Attachments { get; set; }
}