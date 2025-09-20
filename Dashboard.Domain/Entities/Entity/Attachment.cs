using Dashboard.Domain.Common;

namespace Dashboard.Domain.Entities.Entity;

// #Seventh Page of Agreement Form
public class Attachment : BaseEntity
{
public required string FileUrl { set; get; }
public required string FileName { set; get; }
public required string FilePath { set; get; }

public int AgreementId { set;get; } 
public virtual Agreement? Agreement { get; set; }
}