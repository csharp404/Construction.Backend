using Dashboard.Domain.Common;

namespace Dashboard.Domain.Entities.Entity;

// #First Step of Agreement Form
public class LandInformation : BaseEntity
{

    public required int PlotNumber { get; set; }
    public required string Directorate { get; set; }
    public required string Village { get; set; }
    public required string BasinName { get; set; }
    public required int BasinNumber { get; set; }
    public required int FloorNumber { get; set; }
    public required int AgreementId { get; set; }
    public virtual Agreement? Agreement { get; set; }

}