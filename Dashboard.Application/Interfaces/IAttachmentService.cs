using Dashboard.Application.Dtos;
using Dashboard.Application.Wrappers;

namespace Dashboard.Application.Interfaces;

public interface IAttachmentService
{
    
    Task<Response<bool>> SaveAttachmentsWithAgreementId(List<AttachmentDto> attachmentDtos, int agreementId);
    Task<Response<GetAttachmentMetaData?>> GetAttachmentByIdAsync(int id);
    Task<Response<List<GetAttachmentMetaData>>> GetAttachmentsByAgreementIdAsync(int agreementId);
    Task<Response<AttachmentDownloadDto?>> DownloadAttachmentAsync(int id);
}