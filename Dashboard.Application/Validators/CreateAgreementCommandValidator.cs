//using Dashboard.Application.Commands;
//using FluentValidation;

//namespace Dashboard.Application.Validators;

//public sealed class CreateAgreementCommandValidator : AbstractValidator<CreateAgreementCommand>
//{
//    public CreateAgreementCommandValidator()
//{
//    RuleFor(x => x.Agreement)
//        .NotNull()
//        .WithMessage("Agreement data is required");

//    RuleFor(x => x.Agreement.Step)
//        .GreaterThan(0)
//        .WithMessage("Step must be greater than 0");

//    RuleFor(x => x.Agreement.Step)
//        .LessThanOrEqualTo(7)
//        .WithMessage("Step must be 1 to 7");


//}
//}
