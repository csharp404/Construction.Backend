namespace Dashboard.Application.Dtos;


// #First Step of Agreement Form Dto

public class FirstStepDto
{
    public AgreementDto AgreementDto { get; set; }
    public ClientDto ClientDto { get; set; }
    public LandInformationDto LandInformationDto { get; set; }
}

public class AgreementDto
{
    public int? Id { get; set; }
    public int? ProjectNumber { get; set; }  
    public DateOnly AgreementDate { get; set; }
    public required string ProjectName { get; set; }
    public required string BusinessSector { get; set; }
    public DateOnly EstimatedStartDate { get; set; }
    public DateOnly EstimatedEndDate { get; set; }
    public int CountryId { get; set; }
    public int CityId { get; set; }
    public decimal DrillingQuantity { get; set; }
    public decimal ProjectArea { get; set; }
    public bool? IsSubmitted { get; set; } = false;
    public  int? ClientId { get; set; }
}

public class ClientDto
{
    public int? Id { get; set; }
    public required string ContactPerson { get; set; }
    public required int ContactPersonNumber { get; set; }
    public required string RepresenterName { get; set; }
    public required int RepresenterNameNumber { get; set; }
}

public class LandInformationDto
{
    public int? Id { get; set; }
    public required int PlotNumber { get; set; }
    public required string Directorate { get; set; }
    public required string Village { get; set; }
    public required string BasinName { get; set; }
    public required int BasinNumber { get; set; }
    public required int FloorNumber { get; set; }
    public int? AgreementId { get; set; }

}