using MediatR;
using Dashboard.Application.Dtos.Agreement;
using Dashboard.Application.Wrappers;

namespace Dashboard.Application.Commands.Agreement;

public class CreateAgreementCommand : IRequest<Response<FullAgreementDto>>
{
    public FullAgreementDto AgreementDto { get; set; } = null!;
}
