using Dashboard.Application.Dtos.Agreement;
using Dashboard.Application.Wrappers;
using MediatR;

namespace Dashboard.Application.Queries.Agreement;

public class GetAgreementByIdQuery : IRequest<Response<FullAgreementDto>>
{
    public int AgreementId { get; set; }
    public int Step { get; set; }
}
