namespace Dashboard.Application.Dtos;


public class FifthStepDto
{
    public List<SupplierServiceDto> SupplierServiceDto { get; set; }
}

public class SupplierServiceDto
{
    public int? Id { get; set; }
    public required string RepresentativeName { get; set; }
    public required int MaterialId { get; set; }
    public int SupplierId { get; set; }
    public int AgreementId { get; set; }
}