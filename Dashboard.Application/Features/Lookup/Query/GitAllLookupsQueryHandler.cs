using MediatR;
using Dashboard.Application.Constants;
using Dashboard.Application.Interfaces;
using Dashboard.Application.Wrappers;
using Dashboard.Application.Dtos.LookupDto;

namespace Dashboard.Application.Features.Lookup.Query;

public class GitAllLookupsQueryHandler(ILookupService lookupService) : IRequestHandler<GetAllLookupsRequestQuery, Response<List<LookupDto>>>
{
    public async Task<Response<List<LookupDto>>> Handle(GetAllLookupsRequestQuery request, CancellationToken cancellationToken)
    {
        var result = await lookupService.GetAllAsync(request.LookupName);
        return result;
    }
}
