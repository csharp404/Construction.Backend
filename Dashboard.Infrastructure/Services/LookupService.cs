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

    public async Task<Response<Dictionary<string, List<LookupDto>>>> GetAllAsync(List<string> lookupNames)
    {
        try
        {
            var resultDict = new Dictionary<string, List<LookupDto>>();

            foreach (var lookupName in lookupNames)
            {
                if (!_lookupRegistry.LookupMap.TryGetValue(lookupName.ToLower(), out var entityType))
                {
                    resultDict[lookupName] = new List<LookupDto>(); // or skip/add null
                    continue;
                }

                var repoType = typeof(IGenericRepository<>).MakeGenericType(entityType);
                dynamic repo = _serviceProvider.GetRequiredService(repoType);

                var entities = await repo.GetAllAsync();
                var list = ((IEnumerable<BaseLookup>)entities).ToList();

                var mappedList = list.Adapt<List<LookupDto>>();
                resultDict[lookupName] = mappedList;
            }

            return new Response<Dictionary<string, List<LookupDto>>>(resultDict, ResponseMessages.Lookup.RetrievedSuccessfully);
        }
        catch (Exception ex)
        {
            return new Response<Dictionary<string, List<LookupDto>>>($"{ResponseMessages.Lookup.RetrieveError}: {ex.Message}");
        }
    }

}