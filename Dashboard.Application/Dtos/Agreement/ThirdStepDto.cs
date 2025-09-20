namespace Dashboard.Application.Dtos;


public class ThirdStepDto
{
    public List<ProjectAreaUnitDto> ProjectAreaUnitDto { get; set; }
}

public class ProjectAreaUnitDto
{
    public int? Id { get; set; }
    public required string ProjectAreaUnitName { get; set; }
    public required decimal Amount { get; set; }
    public required int UnitId { get; set; }
}