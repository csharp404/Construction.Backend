using Dashboard.Application.Constants;
using Dashboard.Application.Dtos.Agreement;
using Dashboard.Application.Interfaces;
using Dashboard.Application.Queries.Agreement;
using Dashboard.Application.Wrappers;
using MediatR;

namespace Dashboard.Application.Handlers.Agreement;

public class GetAllAgreementsQueryHandler(IAgreementService agreementService) : IRequestHandler<GetAllAgreementsQuery, Response<PagedResponse<List<GetAllAgreementDto>>>>
{
    public async Task<Response<PagedResponse<List<GetAllAgreementDto>>>> Handle(GetAllAgreementsQuery request, CancellationToken cancellationToken)
    {
        var result = await agreementService.GetAllPagedAsync(request.RequestParameter);
        return result;
    }
}
