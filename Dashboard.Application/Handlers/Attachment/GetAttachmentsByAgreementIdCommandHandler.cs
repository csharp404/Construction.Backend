using MediatR;
using Dashboard.Application.Commands.Attachment;
using Dashboard.Application.Constants;
using Dashboard.Application.Dtos;
using Dashboard.Application.Interfaces;
using Dashboard.Application.Wrappers;

namespace Dashboard.Application.Handlers.Attachment;

public class GetAttachmentsByAgreementIdCommandHandler(IAttachmentService attachmentService) : IRequestHandler<GetAttachmentsByAgreementIdCommand, Response<List<GetAttachmentMetaData>>>
{
    public async Task<Response<List<GetAttachmentMetaData>>> Handle(GetAttachmentsByAgreementIdCommand request, CancellationToken cancellationToken)
    {
        var result = await attachmentService.GetAttachmentsByAgreementIdAsync(request.AgreementId);
        return result;
    }
}
