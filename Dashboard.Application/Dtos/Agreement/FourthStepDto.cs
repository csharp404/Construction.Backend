namespace Dashboard.Application.Dtos;


public class FourthStepDto
{
    public List<MainContractDto> MainContractDto { get; set; }
}

public class MainContractDto
{
    public int? Id { get; set; }
    public Decimal Total { get; set; }
    public DateOnly StartDate { set; get; }
    public DateOnly EndDate { set; get; }
    public int AgreementId { set; get; }
    public int TypeId { get; set; }
    public int ConstructorId { get; set; }
    public List<ContractorDutyDto> ContractorDutyDto { get; set; }
}

public class ContractorDutyDto
{
    public int? Id { get; set; }
    public Decimal SubTotal { set; get; }
    public decimal Quantity { set; get; }
    public decimal Price { set; get; }
    public int UnitId { set; get; }
    public int DutyTypeId { set; get; }
    public int DutyResponsibilityId { set; get; }
    public int MainContractId { get; set; }
}