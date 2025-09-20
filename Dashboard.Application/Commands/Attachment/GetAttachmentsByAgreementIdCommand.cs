using MediatR;
using Dashboard.Application.Dtos;
using Dashboard.Application.Wrappers;

namespace Dashboard.Application.Commands.Attachment;

public class GetAttachmentsByAgreementIdCommand : IRequest<Response<List<GetAttachmentMetaData>>>
{
    public int AgreementId { get; set; }
}
