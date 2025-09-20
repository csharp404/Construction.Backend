using MediatR;
using Dashboard.Application.Commands.Agreement;
using Dashboard.Application.Constants;
using Dashboard.Application.Dtos.Agreement;
using Dashboard.Application.Interfaces;
using Dashboard.Application.Wrappers;

namespace Dashboard.Application.Handlers.Agreement;

public class CreateAgreementCommandHandler(IAgreementService agreementService) : IRequestHandler<CreateAgreementCommand, Response<FullAgreementDto>>
{
    public async Task<Response<FullAgreementDto>> Handle(CreateAgreementCommand request, CancellationToken cancellationToken)
    {
        var result = await agreementService.CreateAsync(request.AgreementDto);
        
        if (result.Succeeded)
        {
            return new Response<FullAgreementDto>(data: request.AgreementDto, ResponseMessages.Agreement.CreatedSuccessfully);
        }
        
        return new Response<FullAgreementDto>(result.Message);
    }
}
