namespace Dashboard.Application.Dtos;

public class GetAttachmentMetaData
{
    public int Id { set; get; }
    public required string FileName { set; get; }
    public required string FilePath { set; get; }
    public int AgreementId { set; get; }
}