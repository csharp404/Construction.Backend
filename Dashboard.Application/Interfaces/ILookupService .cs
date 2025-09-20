using Dashboard.Application.Dtos.LookupDto;
using Dashboard.Application.Wrappers;

namespace Dashboard.Application.Interfaces;

public interface ILookupService 
{
    Task<Response<List<LookupDto>>> GetAllAsync(string lookupName);
}
