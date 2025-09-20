using MediatR;
using Dashboard.Application.Dtos;
using Dashboard.Application.Wrappers;

namespace Dashboard.Application.Commands.Attachment;

public class GetAttachmentByIdCommand : IRequest<Response<GetAttachmentMetaData?>>
{
    public int Id { get; set; }
}
