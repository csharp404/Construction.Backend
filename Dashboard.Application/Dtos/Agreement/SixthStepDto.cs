namespace Dashboard.Application.Dtos;


public class SixthStepDto
{
    public List<QuantityBillDto> QuantityBillDto { get; set; }
}

public class QuantityBillDto
{
    public int? Id { get; set; }
    public required int MaterialId { get; set; }
    public int UnitId { get; set; }
    public required decimal Ammount { get; set; }
    public required decimal Price { get; set; }
    public int AgreementId { get; set; }
}