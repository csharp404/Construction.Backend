using MediatR;
using Dashboard.Application.Commands.Attachment;
using Dashboard.Application.Constants;
using Dashboard.Application.Dtos;
using Dashboard.Application.Interfaces;
using Dashboard.Application.Wrappers;

namespace Dashboard.Application.Handlers.Attachment;

public class DownloadAttachmentCommandHandler(IAttachmentService attachmentService) : IRequestHandler<DownloadAttachmentCommand, Response<AttachmentDownloadDto?>>
{
    public async Task<Response<AttachmentDownloadDto?>> Handle(DownloadAttachmentCommand request, CancellationToken cancellationToken)
    {
        var result = await attachmentService.DownloadAttachmentAsync(request.Id);
        return result;
    }
}
