using Dashboard.Application.Constants;
using Dashboard.Application.Dtos.Agreement;
using Dashboard.Application.Interfaces;
using Dashboard.Application.Queries.Agreement;
using Dashboard.Application.Wrappers;
using MediatR;

namespace Dashboard.Application.Handlers.Agreement;

public class GetAgreementByIdQueryHandler(IAgreementService agreementService) : IRequestHandler<GetAgreementByIdQuery, Response<FullAgreementDto>>
{
    public async Task<Response<FullAgreementDto>> Handle(GetAgreementByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await agreementService.GetByIdAsync(request.AgreementId, request.Step);
        return result;
    }
}
