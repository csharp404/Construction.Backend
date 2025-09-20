using MediatR;
using Dashboard.Application.Dtos;
using Dashboard.Application.Wrappers;

namespace Dashboard.Application.Commands.Attachment;

public class DownloadAttachmentCommand : IRequest<Response<AttachmentDownloadDto?>>
{
    public int Id { get; set; }
}
