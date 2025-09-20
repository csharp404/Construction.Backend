using Dashboard.Application.Dtos.LookupDto;
using Dashboard.Application.Wrappers;
using MediatR;

namespace Dashboard.Application.Features.Lookup.Query;

public sealed record GetAllLookupsRequestQuery(string LookupName) : IRequest<Response<List<LookupDto>>>;

public sealed record GetAllLookupsResponseQuery(Response<List<LookupDto>> response);