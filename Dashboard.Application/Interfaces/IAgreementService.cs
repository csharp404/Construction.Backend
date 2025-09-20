using Dashboard.Application.Dtos.Agreement;
using Dashboard.Application.Parameters;
using Dashboard.Application.Wrappers;

namespace Dashboard.Application.Interfaces;

public interface IAgreementService
{
    Task<Response<bool>> CreateAsync(FullAgreementDto model);
    Task<Response<FullAgreementDto>> GetByIdAsync(int agreementId,int step);
    Task<Response<List<GetAllAgreementDto>>> GetAllAsync();
    Task<Response<PagedResponse<List<GetAllAgreementDto>>>> GetAllPagedAsync(RequestParameter requestParameter);
}
