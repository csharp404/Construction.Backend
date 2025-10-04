using Dashboard.Application.Dtos.LookupDto;
using Dashboard.Application.Wrappers;

namespace Dashboard.Application.Interfaces;

public interface ILookupService 
{
    public Task<Response<Dictionary<string, List<LookupDto>>>> GetAllAsync(List<string> lookupNames);
}
