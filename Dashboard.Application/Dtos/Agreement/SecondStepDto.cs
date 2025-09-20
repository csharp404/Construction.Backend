namespace Dashboard.Application.Dtos;


public class SecondStepDto
{
    public AgreementPaymentDto AgreementPaymentDto { get; set; }
    public List<AgreementServiceDto> AgreementServiceDto { get; set; }
}

public class AgreementPaymentDto
{
    public int? Id { get; set; }
    public int ContractTypeId { get; set; }
    public int ContractModelId { get; set; }
    public int PaymentMethodId { get; set; }
    public int MonthlyPaymentId { get; set; }
    public int AgreementId {set; get; }
    public MonthlyPaymentDto MonthlyPaymentDto { get; set; }
}

public class MonthlyPaymentDto
{
    public int? Id { get; set; }
    public decimal Amount { set; get; }
}

public class AgreementServiceDto
{
    public int? Id { get; set; }
    public int AgreementId { get; set; }
    public int ServiceId { get; set; }
}