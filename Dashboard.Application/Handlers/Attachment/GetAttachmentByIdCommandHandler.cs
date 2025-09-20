using MediatR;
using Dashboard.Application.Commands.Attachment;
using Dashboard.Application.Constants;
using Dashboard.Application.Dtos;
using Dashboard.Application.Interfaces;
using Dashboard.Application.Wrappers;

namespace Dashboard.Application.Handlers.Attachment;

public class GetAttachmentByIdCommandHandler(IAttachmentService attachmentService) : IRequestHandler<GetAttachmentByIdCommand, Response<GetAttachmentMetaData?>>
{
    public async Task<Response<GetAttachmentMetaData?>> Handle(GetAttachmentByIdCommand request, CancellationToken cancellationToken)
    {
        var result = await attachmentService.GetAttachmentByIdAsync(request.Id);
        return result;
    }
}
