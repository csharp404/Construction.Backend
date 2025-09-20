using Dashboard.Application.Constants;
using Dashboard.Application.Dtos.LookupDto;
using Dashboard.Application.Interfaces;
using Dashboard.Application.Wrappers;
using Dashboard.Domain.Common;
using Dashboard.Domain.Entities.LookUp;
using Microsoft.Extensions.DependencyInjection;
using Dashboard.Infrastructure.Helper;
using Mapster;

namespace Dashboard.Infrastructure.Services;

public class LookupService(IServiceProvider serviceProvider, LookupRegistry lookupRegistry) : ILookupService
{
    private readonly IServiceProvider _serviceProvider = serviceProvider;
    private readonly LookupRegistry _lookupRegistry = lookupRegistry;

    public async Task<Response<List<LookupDto>>> GetAllAsync(string lookupName)
    {
        try
        {
            if (!_lookupRegistry.LookupMap.TryGetValue(lookupName.ToLower(), out var entityType))
                return new Response<List<LookupDto>>(ResponseMessages.Lookup.NotFound);

            var repoType = typeof(IGenericRepository<>).MakeGenericType(entityType);
            dynamic repo = _serviceProvider.GetRequiredService(repoType);

            var entities = await repo.GetAllAsync();
            var list = ((IEnumerable<BaseLookup>)entities).ToList();

            var result = list.Adapt<List<LookupDto>>();
            return new Response<List<LookupDto>>(result, ResponseMessages.Lookup.RetrievedSuccessfully);
        }
        catch (Exception ex)
        {
            return new Response<List<LookupDto>>($"{ResponseMessages.Lookup.RetrieveError}: {ex.Message}");
        }
    }
}