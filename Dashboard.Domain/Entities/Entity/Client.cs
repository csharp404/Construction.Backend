using Dashboard.Domain.Common;

namespace Dashboard.Domain.Entities.Entity;

// #First Step of Agreement Form
public class Client : BaseEntity
{

    public required string ContactPerson { get; set; }
    public required int ContactPersonNumber { get; set; }
    public required string RepresenterName { get; set; }
    public required int RepresenterNameNumber { get; set; }
    public virtual ICollection<Agreement>? Agreement { get; set; }
}