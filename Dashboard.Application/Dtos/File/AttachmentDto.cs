using Dashboard.Domain.Entities.Entity;

namespace Dashboard.Application.Dtos;

public class AttachmentDto
{
  public int Id { set; get; }
  public required string FileName { set; get; }
  public required string FilePath { set; get; }
 
  public string? Base64Data { set; get; }
  public string? ContentType { set; get; }
}