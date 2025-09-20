using Dashboard.Application.Validator;
using Dashboard.Domain.Enum;

namespace Dashboard.Application.Dtos.Agreement;

public class FullAgreementDto
{
    public int Step { set; get; }

    public int? AgreementId { get; set; }

    [RequiredIfStep((int)Steps.Step1)]
    public FirstStepDto? FirstStepDto { get; set; }

    [RequiredIfStep((int)Steps.Step2)]
    public SecondStepDto? SecondStepDto { get; set; }

    [RequiredIfStep((int)Steps.Step3)]
    public ThirdStepDto? ThirdStepDto { get; set; }

    [RequiredIfStep((int)Steps.Step4)]
    public FourthStepDto? FourthStepDto { get; set; }

    [RequiredIfStep((int)Steps.Step5)]
    public FifthStepDto? FifthStepDto { get; set; }

    [RequiredIfStep((int)Steps.Step6)]
    public SixthStepDto? SixthStepDto { get; set; }

    [RequiredIfStep((int)Steps.Step7)]
    public SeventhStepDto? SeventhStepDto { get; set; }
}