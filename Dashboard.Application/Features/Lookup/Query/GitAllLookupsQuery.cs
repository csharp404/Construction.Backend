using Dashboard.Application.Dtos.LookupDto;
using Dashboard.Application.Wrappers;
using MediatR;

namespace Dashboard.Application.Features.Lookup.Query;

public sealed record GetAllLookupsRequestQuery(List<string> LookupName) : IRequest<Response<Dictionary<string, List<LookupDto>>>>;

public sealed record GetAllLookupsResponseQuery(Response<Dictionary<string, List<LookupDto>>> response);