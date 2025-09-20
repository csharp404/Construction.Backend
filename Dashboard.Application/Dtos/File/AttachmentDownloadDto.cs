namespace Dashboard.Application.Dtos;

public class AttachmentDownloadDto
{
    public required string FileName { get; set; }
    public required string ContentType { get; set; }
    public required byte[] FileContent { get; set; }
    public long FileSize { get; set; }
}
