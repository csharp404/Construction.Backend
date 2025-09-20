using Dashboard.Application.Dtos.Agreement;
using Dashboard.Application.Parameters;
using Dashboard.Application.Wrappers;
using MediatR;

namespace Dashboard.Application.Queries.Agreement;

public class GetAllAgreementsQuery : IRequest<Response<PagedResponse<List<GetAllAgreementDto>>>>
{
    public RequestParameter RequestParameter { get; set; } = new();
}
