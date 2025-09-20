using System.Data;
using Dashboard.Application.Constants;
using Dashboard.Application.Dtos;
using Dashboard.Application.Dtos.Agreement;
using Dashboard.Application.Interfaces;
using Dashboard.Application.Parameters;
using Dashboard.Application.Wrappers;
using Dashboard.Domain.Entities.Entity;
using Dashboard.Domain.Enum;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Dashboard.Infrastructure.Services;

public class AgreementService(
    IAttachmentService _attachmentService,
    IGenericRepository<Agreement> _repositoryAgreement,
    IGenericRepository<Client> _repositoryClient,
    IGenericRepository<LandInformation> _repositoryLandInformation,
    IGenericRepository<Dashboard.Domain.Entities.Entity.AgreementService> _repositoryAgreementService,
    IGenericRepository<AgreementPayment> _repositoryAgreementPayment,
    IGenericRepository<ProjectAreaUnit> _repositoryProjectAreaUnit,
    IGenericRepository<MainContract> _repositoryMainContract,
    IGenericRepository<SupplierService> _repositorySupplierService,
    IGenericRepository<Attachment> _repositoryAttachment,
    IGenericRepository<QuantityBill> _repositoryQuantityBill,
    IGenericRepository<MonthlyPayment> _repositoryMonthlyPayment,
    IGenericRepository<ContractorDuty> _repositoryContractorDuty
) : IAgreementService

{
    public async Task<Response<bool>> CreateAsync(FullAgreementDto model)
    {
        try
        {
            int agreementId = model.AgreementId ?? 0;

            if (model.Step == 1)
            {
                await HandleFirstStepAsync(model.FirstStepDto!);
            }
            else if (model.Step == 2)
            {
                await HandleSecondStepAsync(model.SecondStepDto!, agreementId);
            }
            else if (model.Step == 3)
            {
                await HandleThirdStepAsync(model.ThirdStepDto!, agreementId);
            }
            else if (model.Step == 4)
            {
                await HandleFourthStepAsync(model.FourthStepDto!, agreementId);
            }
            else if (model.Step == 5)
            {
                await HandleFifthStepAsync(model.FifthStepDto!, agreementId);
            }
            else if (model.Step == 6)
            {
                await HandleSixthStepAsync(model.SixthStepDto!, agreementId);
            }
            else if (model.Step == 7)
            {
                await HandleSeventhStepAsync(model.SeventhStepDto!);
            }
            
            return new Response<bool>(true, ResponseMessages.Agreement.CreatedSuccessfully);
        }
        catch (Exception ex)
        {
            return new Response<bool>($"{ResponseMessages.Agreement.CreateError}: {ex.Message}");
        }
    }

    #region General Helper Methods
    /// <summary>
    /// Determines if the operation should be an update based on the entity Id.
    /// </summary>
    /// <param name="id">The entity ID to check.</param>
    /// <returns>True if this is an update operation, false for create operation.</returns>
    private static bool IsUpdateOperation(int? id) => id.HasValue && id.Value > 0;

    private async Task<int> GenerateNextProjectNumberAsync()
    {
        var currentDate = DateTime.Now;
        var currentYear = currentDate.Year;
        var currentMonth = currentDate.Month;

        // Create prefix YYYYMM
        var yearMonthPrefix = currentYear * 100 + currentMonth; // e.g., 202509

        // Get all agreements for current YYYYMM
        var agreements = await _repositoryAgreement.GetAllAsync();

        var maxSequence = agreements
            .Where(a => a.ProjectNumber % 1000000 == yearMonthPrefix) // last 6 digits = YYYYMM
            .Select(a => a.ProjectNumber / 1000000) // extract sequence part
            .DefaultIfEmpty(0)
            .Max();

        // Next sequence (1..10000)
        var nextSequence = maxSequence + 1;
        if (nextSequence > 10000)
            throw new InvalidOperationException("Maximum sequence reached for this month.");

        // Build final ProjectNumber
        // sequence * 1_000_000 + YYYYMM
        return nextSequence * 1_000_000 + yearMonthPrefix;
    }

    #endregion

    // First Step: Client, Agreement, LandInformation
    /// <summary>
    /// Handles the operations for the first step of the agreement process. This includes creating or updating
    /// the Client, Agreement, and LandInformation entities based on the provided DTOs.
    /// </summary>
    /// <param name="firstStepDto">The DTO containing data for the first step.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// /////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// 
    /// 
    /// 
    /// 
    /// 
    /// ////////////////////////////////////////////////////////////////////////////////////////////////////////
    #region First Step Region
    private async Task HandleFirstStepAsync(FirstStepDto firstStepDto)
    {
        // Handle Client creation/update
        int clientId = IsUpdateOperation(firstStepDto.ClientDto.Id)
            ? await UpdateClientAsync(firstStepDto.ClientDto)
            : await CreateClientAsync(firstStepDto.ClientDto);

        // Handle Agreement creation/update
        int agreementId = IsUpdateOperation(firstStepDto.AgreementDto.Id)
            ? await UpdateAgreementAsync(firstStepDto.AgreementDto, clientId)
            : await CreateAgreementAsync(firstStepDto.AgreementDto, clientId);

        // Handle LandInformation creation/update
        _ = IsUpdateOperation(firstStepDto.LandInformationDto.Id)
            ? await UpdateLandInformationAsync(firstStepDto.LandInformationDto, agreementId)
            : await CreateLandInformationAsync(firstStepDto.LandInformationDto, agreementId);
    }

    /// <summary>
    /// Creates a new Client entity.
    /// </summary>
    /// <param name="clientDto"></param>
    /// <returns></returns>
    private async Task<int> CreateClientAsync(ClientDto clientDto)
    {
        var client = clientDto.Adapt<Client>();
        await _repositoryClient.AddAsync(client);
        return client.Id;
    }

    /// <summary>
    /// Updates an existing Client entity.
    /// </summary>
    /// <param name="clientDto"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    private async Task<int> UpdateClientAsync(ClientDto clientDto)
    {
        var existingClient = await _repositoryClient.GetByIdAsync(clientDto.Id!.Value)
            ?? throw new InvalidOperationException($"Client with ID {clientDto.Id!.Value} not found");
        clientDto.Adapt(existingClient);
        await _repositoryClient.UpdateAsync(existingClient);
        return existingClient.Id;
    }

    /// <summary>
    /// Creates a new Agreement entity.
    /// </summary>
    /// <param name="agreementDto"></param>
    /// <param name="clientId"></param>
    /// <returns></returns>
    private async Task<int> CreateAgreementAsync(AgreementDto agreementDto, int clientId)
    {
        var agreement = agreementDto.Adapt<Agreement>();
        agreement.ProjectNumber = await GenerateNextProjectNumberAsync();
        agreement.ClientId = clientId;
        await _repositoryAgreement.AddAsync(agreement);
        return agreement.Id;
    }

    /// <summary>
    /// Updates an existing Agreement entity.
    /// </summary>
    /// <param name="agreementDto"></param>
    /// <param name="clientId"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    private async Task<int> UpdateAgreementAsync(AgreementDto agreementDto, int clientId)
    {
        var existingAgreement = await _repositoryAgreement.GetByIdAsync(agreementDto.Id!.Value)
            ?? throw new InvalidOperationException($"Agreement with ID {agreementDto.Id.Value} not found");
        agreementDto.Adapt(existingAgreement);
        existingAgreement.ClientId = clientId;
        await _repositoryAgreement.UpdateAsync(existingAgreement);
        return existingAgreement.Id;
    }

    /// <summary>
    /// Creates a new LandInformation entity.
    /// </summary>
    /// <param name="landDto"></param>
    /// <param name="agreementId"></param>
    /// <returns></returns>
    private async Task<int> CreateLandInformationAsync(LandInformationDto landDto, int agreementId)
    {
        var landInfo = landDto.Adapt<LandInformation>();
        landInfo.AgreementId = agreementId;
        await _repositoryLandInformation.AddAsync(landInfo);
        return landInfo.Id;
    }

    /// <summary>
    /// Updates existing LandInformation entity.
    /// </summary>
    /// <param name="landDto"></param>
    /// <param name="agreementId"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    private async Task<int> UpdateLandInformationAsync(LandInformationDto landDto, int agreementId)
    {
        var existingLand = await _repositoryLandInformation.GetByIdAsync(landDto.Id!.Value)
            ?? throw new InvalidOperationException($"LandInformation with ID {landDto.Id.Value} not found");
        landDto.Adapt(existingLand);
        existingLand.AgreementId = agreementId;
        await _repositoryLandInformation.UpdateAsync(existingLand);
        return existingLand.Id;
    }
    #endregion



    // Second Step: MonthlyPayment, AgreementPayment, AgreementServices
    /// <summary>
    /// Handles the operations for the second step of the agreement process. This includes creating or updating
    /// the MonthlyPayment, AgreementPayment, and AgreementService entities based on the provided DTOs.
    /// </summary>
    /// <param name="secondStepDto">The DTO containing data for the second step.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// /////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// 
    /// 
    /// 
    /// 
    /// 
    /// ////////////////////////////////////////////////////////////////////////////////////////////////////////
    #region Second Step Region
    private async Task HandleSecondStepAsync(SecondStepDto secondStepDto, int agreementId)
    {
        // Handle MonthlyPayment creation/update
        int monthlyPaymentId = IsUpdateOperation(secondStepDto.AgreementPaymentDto.MonthlyPaymentDto.Id)
            ? await UpdateMonthlyPaymentAsync(secondStepDto.AgreementPaymentDto.MonthlyPaymentDto)
            : await CreateMonthlyPaymentAsync(secondStepDto.AgreementPaymentDto.MonthlyPaymentDto);

        // Handle AgreementPayment creation/update
        _ = IsUpdateOperation(secondStepDto.AgreementPaymentDto.Id)
            ? await UpdateAgreementPaymentAsync(secondStepDto.AgreementPaymentDto, agreementId, monthlyPaymentId)
            : await CreateAgreementPaymentAsync(secondStepDto.AgreementPaymentDto, agreementId, monthlyPaymentId);

        // Handle AgreementServices creation/update
        if (secondStepDto.AgreementServiceDto != null && secondStepDto.AgreementServiceDto.Any())
        {
            await ProcessAgreementServicesAsync(secondStepDto.AgreementServiceDto, agreementId);
        }
    }

    /// <summary>
    /// Creates a new MonthlyPayment entity.
    /// </summary>
    /// <param name="monthlyPaymentDto">The monthly payment DTO.</param>
    /// <returns>The ID of the created entity.</returns>
    private async Task<int> CreateMonthlyPaymentAsync(MonthlyPaymentDto monthlyPaymentDto)
    {
        var monthlyPayment = monthlyPaymentDto.Adapt<MonthlyPayment>();
        await _repositoryMonthlyPayment.AddAsync(monthlyPayment);
        return monthlyPayment.Id;
    }

    /// <summary>
    /// Updates an existing MonthlyPayment entity.
    /// </summary>
    /// <param name="monthlyPaymentDto">The monthly payment DTO.</param>
    /// <returns>The ID of the updated entity.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the entity is not found.</exception>
    private async Task<int> UpdateMonthlyPaymentAsync(MonthlyPaymentDto monthlyPaymentDto)
    {
        var existingMonthlyPayment = await _repositoryMonthlyPayment.GetByIdAsync(monthlyPaymentDto.Id!.Value)
            ?? throw new InvalidOperationException($"MonthlyPayment with ID {monthlyPaymentDto.Id!.Value} not found");
        
        monthlyPaymentDto.Adapt(existingMonthlyPayment);
        await _repositoryMonthlyPayment.UpdateAsync(existingMonthlyPayment);
        return existingMonthlyPayment.Id;
    }

    /// <summary>
    /// Creates a new AgreementPayment entity.
    /// </summary>
    /// <param name="agreementPaymentDto">The agreement payment DTO.</param>
    /// <param name="agreementId">The agreement ID.</param>
    /// <param name="monthlyPaymentId">The monthly payment ID.</param>
    /// <returns>The ID of the created entity.</returns>
    private async Task<int> CreateAgreementPaymentAsync(AgreementPaymentDto agreementPaymentDto, int agreementId, int monthlyPaymentId)
    {
        var agreementPayment = agreementPaymentDto.Adapt<AgreementPayment>();
        agreementPayment.AgreementId = agreementId;
        agreementPayment.MonthlyPaymentId = monthlyPaymentId;
        await _repositoryAgreementPayment.AddAsync(agreementPayment);
        return agreementPayment.Id;
    }

    /// <summary>
    /// Updates an existing AgreementPayment entity.
    /// </summary>
    /// <param name="agreementPaymentDto">The agreement payment DTO.</param>
    /// <param name="agreementId">The agreement ID.</param>
    /// <param name="monthlyPaymentId">The monthly payment ID.</param>
    /// <returns>The ID of the updated entity.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the entity is not found.</exception>
    private async Task<int> UpdateAgreementPaymentAsync(AgreementPaymentDto agreementPaymentDto, int agreementId, int monthlyPaymentId)
    {
        var existingAgreementPayment = await _repositoryAgreementPayment.GetByIdAsync(agreementPaymentDto.Id!.Value)
            ?? throw new InvalidOperationException($"AgreementPayment with ID {agreementPaymentDto.Id!.Value} not found");
        
        agreementPaymentDto.Adapt(existingAgreementPayment);
        existingAgreementPayment.AgreementId = agreementId;
        existingAgreementPayment.MonthlyPaymentId = monthlyPaymentId;
        await _repositoryAgreementPayment.UpdateAsync(existingAgreementPayment);
        return existingAgreementPayment.Id;
    }

    /// <summary>
    /// Processes a collection of AgreementService entities (create/update).
    /// </summary>
    /// <param name="agreementServiceDtos">The collection of agreement service DTOs.</param>
    /// <param name="agreementId">The agreement ID.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private async Task ProcessAgreementServicesAsync(IEnumerable<AgreementServiceDto> agreementServiceDtos, int agreementId)
    {
        var servicesToCreate = new List<Dashboard.Domain.Entities.Entity.AgreementService>();
        var servicesToUpdate = new List<Dashboard.Domain.Entities.Entity.AgreementService>();

        foreach (var serviceDto in agreementServiceDtos)
        {
            if (IsUpdateOperation(serviceDto.Id))
            {
                var existingService = await _repositoryAgreementService.GetByIdAsync(serviceDto.Id!.Value)
                    ?? throw new InvalidOperationException($"AgreementService with ID {serviceDto.Id!.Value} not found");
                
                serviceDto.Adapt(existingService);
                existingService.AgreementId = agreementId;
                servicesToUpdate.Add(existingService);
            }
            else
            {
                var newService = serviceDto.Adapt<Dashboard.Domain.Entities.Entity.AgreementService>();
                newService.AgreementId = agreementId;
                servicesToCreate.Add(newService);
            }
        }

        // Execute batch operations
        if (servicesToCreate.Any())
        {
            await _repositoryAgreementService.AddRangeAsync(servicesToCreate);
        }

        if (servicesToUpdate.Any())
        {
            await _repositoryAgreementService.UpdateRangeAsync(servicesToUpdate);
        }
    }
    #endregion



    // Third Step: ProjectAreaUnits
    /// <summary>
    /// Handles the operations for the third step of the agreement process. This includes creating or updating
    /// the ProjectAreaUnit entities based on the provided DTOs.
    /// </summary>
    /// <param name="thirdStepDto">The DTO containing data for the third step.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// /////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// 
    /// 
    /// 
    /// 
    /// 
    /// ////////////////////////////////////////////////////////////////////////////////////////////////////////
    #region Third Step Region
    private async Task HandleThirdStepAsync(ThirdStepDto thirdStepDto, int agreementId)
    {
        // Handle ProjectAreaUnits creation/update
        if (thirdStepDto.ProjectAreaUnitDto != null && thirdStepDto.ProjectAreaUnitDto.Any())
        {
            var unitsToCreate = new List<ProjectAreaUnit>();
            var unitsToUpdate = new List<ProjectAreaUnit>();

            foreach (var unitDto in thirdStepDto.ProjectAreaUnitDto)
            {
                if (IsUpdateOperation(unitDto.Id))
                {
                    var updatedUnit = await UpdateProjectAreaUnitAsync(unitDto);
                    unitsToUpdate.Add(updatedUnit);
                }
                else
                {
                    var newUnit = CreateProjectAreaUnitFromDto(unitDto, agreementId);
                    unitsToCreate.Add(newUnit);
                }
            }

            // Execute batch operations
            if (unitsToCreate.Any())
            {
                await _repositoryProjectAreaUnit.AddRangeAsync(unitsToCreate);
            }

            if (unitsToUpdate.Any())
            {
                await _repositoryProjectAreaUnit.UpdateRangeAsync(unitsToUpdate);
            }
        }
    }

    /// <summary>
    /// Updates an existing ProjectAreaUnit entity.
    /// </summary>
    /// <param name="unitDto">The project area unit DTO.</param>
    /// <returns>The updated ProjectAreaUnit entity.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the entity is not found.</exception>
    private async Task<ProjectAreaUnit> UpdateProjectAreaUnitAsync(ProjectAreaUnitDto unitDto)
    {
        var existingUnit = await _repositoryProjectAreaUnit.GetByIdAsync(unitDto.Id!.Value)
            ?? throw new InvalidOperationException($"ProjectAreaUnit with ID {unitDto.Id!.Value} not found");
        
        unitDto.Adapt(existingUnit);
        return existingUnit;
    }

    /// <summary>
    /// Creates a new ProjectAreaUnit entity from DTO.
    /// </summary>
    /// <param name="unitDto">The project area unit DTO.</param>
    /// <returns>The created ProjectAreaUnit entity.</returns>
    private static ProjectAreaUnit CreateProjectAreaUnitFromDto(ProjectAreaUnitDto unitDto , int agreementId)
    {
        var unit = unitDto.Adapt<ProjectAreaUnit>();
        unit.AgreementId = agreementId;
        return unit;
    }
    #endregion

    // Fourth Step: MainContracts, ContractorDuties
    /// <summary>
    /// Handles the operations for the fourth step of the agreement process. This includes creating or updating
    /// the MainContract and ContractorDuty entities based on the provided DTOs.
    /// </summary>
    /// <param name="fourthStepDto">The DTO containing data for the fourth step.</param>
    /// <param name="agreementId">The agreement ID for the operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// /////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// 
    /// 
    /// 
    /// 
    /// 
    /// ////////////////////////////////////////////////////////////////////////////////////////////////////////
    #region Fourth Step Region
    private async Task HandleFourthStepAsync(FourthStepDto fourthStepDto, int agreementId)
    {
        // Handle MainContracts creation/update
        if (fourthStepDto.MainContractDto != null && fourthStepDto.MainContractDto.Any())
        {
            await ProcessMainContractsAsync(fourthStepDto.MainContractDto, agreementId);
        }
    }

    /// <summary>
    /// Processes a collection of MainContract entities (create/update).
    /// </summary>
    /// <param name="mainContractDtos">The collection of main contract DTOs.</param>
    /// <param name="agreementId">The agreement ID.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private async Task ProcessMainContractsAsync(IEnumerable<MainContractDto> mainContractDtos, int agreementId)
    {
        var contractsToCreate = new List<MainContract>();
        var contractsToUpdate = new List<MainContract>();

        foreach (var contractDto in mainContractDtos)
        {
            if (IsUpdateOperation(contractDto.Id))
            {
                var updatedContract = await UpdateMainContractAsync(contractDto, agreementId);
                contractsToUpdate.Add(updatedContract);
                
                // Handle ContractorDuties for updated contract
                if (contractDto.ContractorDutyDto != null && contractDto.ContractorDutyDto.Any())
                {
                    await ProcessContractorDutiesAsync(contractDto.ContractorDutyDto, updatedContract.Id);
                }
            }
            else
            {
                var newContract = CreateMainContractFromDto(contractDto, agreementId);
                contractsToCreate.Add(newContract);
            }
        }

        // Execute batch operations for contracts
        if (contractsToCreate.Any())
        {
            await _repositoryMainContract.AddRangeAsync(contractsToCreate);
            
            // Handle ContractorDuties for newly created contracts
            foreach (var contract in contractsToCreate)
            {
                var contractDto = mainContractDtos.First(dto => !IsUpdateOperation(dto.Id));
                if (contractDto.ContractorDutyDto != null && contractDto.ContractorDutyDto.Any())
                {
                    await ProcessContractorDutiesAsync(contractDto.ContractorDutyDto, contract.Id);
                }
            }
        }

        if (contractsToUpdate.Any())
        {
            await _repositoryMainContract.UpdateRangeAsync(contractsToUpdate);
        }
    }

    /// <summary>
    /// Creates a new MainContract entity from DTO.
    /// </summary>
    /// <param name="contractDto">The main contract DTO.</param>
    /// <param name="agreementId">The agreement ID.</param>
    /// <returns>The created MainContract entity.</returns>
    private static MainContract CreateMainContractFromDto(MainContractDto contractDto, int agreementId)
    {
        var contract = contractDto.Adapt<MainContract>();
        contract.AgreementId = agreementId;
        return contract;
    }

    /// <summary>
    /// Updates an existing MainContract entity.
    /// </summary>
    /// <param name="contractDto">The main contract DTO.</param>
    /// <param name="agreementId">The agreement ID.</param>
    /// <returns>The updated MainContract entity.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the entity is not found.</exception>
    private async Task<MainContract> UpdateMainContractAsync(MainContractDto contractDto, int agreementId)
    {
        var existingContract = await _repositoryMainContract.GetByIdAsync(contractDto.Id!.Value)
            ?? throw new InvalidOperationException($"MainContract with ID {contractDto.Id!.Value} not found");
        
        contractDto.Adapt(existingContract);
        existingContract.AgreementId = agreementId;
        return existingContract;
    }

    /// <summary>
    /// Processes a collection of ContractorDuty entities (create/update).
    /// </summary>
    /// <param name="contractorDutyDtos">The collection of contractor duty DTOs.</param>
    /// <param name="mainContractId">The main contract ID.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private async Task ProcessContractorDutiesAsync(IEnumerable<ContractorDutyDto> contractorDutyDtos, int mainContractId)
    {
        var dutiesToCreate = new List<ContractorDuty>();
        var dutiesToUpdate = new List<ContractorDuty>();

        foreach (var dutyDto in contractorDutyDtos)
        {
            if (IsUpdateOperation(dutyDto.Id))
            {
                var updatedDuty = await UpdateContractorDutyAsync(dutyDto, mainContractId);
                dutiesToUpdate.Add(updatedDuty);
            }
            else
            {
                var newDuty = CreateContractorDutyFromDto(dutyDto, mainContractId);
                dutiesToCreate.Add(newDuty);
            }
        }

        // Execute batch operations
        if (dutiesToCreate.Any())
        {
            await _repositoryContractorDuty.AddRangeAsync(dutiesToCreate);
        }

        if (dutiesToUpdate.Any())
        {
            await _repositoryContractorDuty.UpdateRangeAsync(dutiesToUpdate);
        }
    }

    /// <summary>
    /// Creates a new ContractorDuty entity from DTO.
    /// </summary>
    /// <param name="dutyDto">The contractor duty DTO.</param>
    /// <param name="mainContractId">The main contract ID.</param>
    /// <returns>The created ContractorDuty entity.</returns>
    private static ContractorDuty CreateContractorDutyFromDto(ContractorDutyDto dutyDto, int mainContractId)
    {
        var duty = dutyDto.Adapt<ContractorDuty>();
        duty.MainContractId = mainContractId;
        return duty;
    }

    /// <summary>
    /// Updates an existing ContractorDuty entity.
    /// </summary>
    /// <param name="dutyDto">The contractor duty DTO.</param>
    /// <param name="mainContractId">The main contract ID.</param>
    /// <returns>The updated ContractorDuty entity.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the entity is not found.</exception>
    private async Task<ContractorDuty> UpdateContractorDutyAsync(ContractorDutyDto dutyDto, int mainContractId)
    {
        var existingDuty = await _repositoryContractorDuty.GetByIdAsync(dutyDto.Id!.Value)
            ?? throw new InvalidOperationException($"ContractorDuty with ID {dutyDto.Id!.Value} not found");
        
        dutyDto.Adapt(existingDuty);
        existingDuty.MainContractId = mainContractId;
        return existingDuty;
    }
    #endregion

    // Fifth Step: SupplierServices
    /// <summary>
    /// Handles the operations for the fifth step of the agreement process. This includes creating or updating
    /// the SupplierService entities based on the provided DTOs.
    /// </summary>
    /// <param name="fifthStepDto">The DTO containing data for the fifth step.</param>
    /// <param name="agreementId">The agreement ID for the operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// /////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// 
    /// 
    /// 
    /// 
    /// 
    /// ////////////////////////////////////////////////////////////////////////////////////////////////////////
    #region Fifth Step Region
    private async Task HandleFifthStepAsync(FifthStepDto fifthStepDto, int agreementId)
    {
        // Handle SupplierServices creation/update
        if (fifthStepDto.SupplierServiceDto != null && fifthStepDto.SupplierServiceDto.Any())
        {
            var servicesToCreate = new List<SupplierService>();
            var servicesToUpdate = new List<SupplierService>();

            foreach (var serviceDto in fifthStepDto.SupplierServiceDto)
            {
                if (IsUpdateOperation(serviceDto.Id))
                {
                    var updatedService = await UpdateSupplierServiceAsync(serviceDto, agreementId);
                    servicesToUpdate.Add(updatedService);
                }
                else
                {
                    var newService = CreateSupplierServiceFromDto(serviceDto, agreementId);
                    servicesToCreate.Add(newService);
                }
            }

            // Execute batch operations
            if (servicesToCreate.Any())
            {
                await _repositorySupplierService.AddRangeAsync(servicesToCreate);
            }

            if (servicesToUpdate.Any())
            {
                await _repositorySupplierService.UpdateRangeAsync(servicesToUpdate);
            }
        }
    }

    /// <summary>
    /// Creates a new SupplierService entity from DTO.
    /// </summary>
    /// <param name="serviceDto">The supplier service DTO.</param>
    /// <param name="agreementId">The agreement ID.</param>
    /// <returns>The created SupplierService entity.</returns>
    private static SupplierService CreateSupplierServiceFromDto(SupplierServiceDto serviceDto, int agreementId)
    {
        var service = serviceDto.Adapt<SupplierService>();
        service.AgreementId = agreementId;
        return service;
    }

    /// <summary>
    /// Updates an existing SupplierService entity.
    /// </summary>
    /// <param name="serviceDto">The supplier service DTO.</param>
    /// <param name="agreementId">The agreement ID.</param>
    /// <returns>The updated SupplierService entity.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the entity is not found.</exception>
    private async Task<SupplierService> UpdateSupplierServiceAsync(SupplierServiceDto serviceDto, int agreementId)
    {
        var existingService = await _repositorySupplierService.GetByIdAsync(serviceDto.Id!.Value)
            ?? throw new InvalidOperationException($"SupplierService with ID {serviceDto.Id!.Value} not found");
        
        serviceDto.Adapt(existingService);
        existingService.AgreementId = agreementId;
        return existingService;
    }
    #endregion

    // Sixth Step: QuantityBills
    /// <summary>
    /// Handles the operations for the sixth step of the agreement process. This includes creating or updating
    /// the QuantityBill entities based on the provided DTOs.
    /// </summary>
    /// <param name="sixthStepDto">The DTO containing data for the sixth step.</param>
    /// <param name="agreementId">The agreement ID for the operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// /////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// 
    /// 
    /// 
    /// 
    /// 
    /// ////////////////////////////////////////////////////////////////////////////////////////////////////////
    #region Sixth Step Region
    private async Task HandleSixthStepAsync(SixthStepDto sixthStepDto, int agreementId)
    {
        // Handle QuantityBills creation/update
        if (sixthStepDto.QuantityBillDto != null && sixthStepDto.QuantityBillDto.Any())
        {
            var billsToCreate = new List<QuantityBill>();
            var billsToUpdate = new List<QuantityBill>();

            foreach (var billDto in sixthStepDto.QuantityBillDto)
            {
                if (IsUpdateOperation(billDto.Id))
                {
                    var updatedBill = await UpdateQuantityBillAsync(billDto, agreementId);
                    billsToUpdate.Add(updatedBill);
                }
                else
                {
                    var newBill = CreateQuantityBillFromDto(billDto, agreementId);
                    billsToCreate.Add(newBill);
                }
            }

            // Execute batch operations
            if (billsToCreate.Any())
            {
                await _repositoryQuantityBill.AddRangeAsync(billsToCreate);
            }

            if (billsToUpdate.Any())
            {
                await _repositoryQuantityBill.UpdateRangeAsync(billsToUpdate);
            }
        }
    }
    
    /// <summary>
    /// Creates a new QuantityBill entity from DTO.
    /// </summary>
    /// <param name="billDto">The quantity bill DTO.</param>
    /// <param name="agreementId">The agreement ID.</param>
    /// <returns>The created QuantityBill entity.</returns>
    private static QuantityBill CreateQuantityBillFromDto(QuantityBillDto billDto, int agreementId)
    {
        var bill = billDto.Adapt<QuantityBill>();
        bill.AgreementId = agreementId;
        return bill;
    }

    /// <summary>
    /// Updates an existing QuantityBill entity.
    /// </summary>
    /// <param name="billDto">The quantity bill DTO.</param>
    /// <param name="agreementId">The agreement ID.</param>
    /// <returns>The updated QuantityBill entity.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the entity is not found.</exception>
    private async Task<QuantityBill> UpdateQuantityBillAsync(QuantityBillDto billDto, int agreementId)
    {
        var existingBill = await _repositoryQuantityBill.GetByIdAsync(billDto.Id!.Value)
            ?? throw new InvalidOperationException($"QuantityBill with ID {billDto.Id!.Value} not found");
        
        billDto.Adapt(existingBill);
        existingBill.AgreementId = agreementId;
        return existingBill;
    }
    #endregion

    private async Task HandleSeventhStepAsync(SeventhStepDto seventhStepDto)
    {
        // Get the latest agreement
        var agreement = await _repositoryAgreement.Where(x => x.Id == seventhStepDto.AgreementId);

        if (agreement == null)
            throw new InvalidOperationException("No agreement found for step 7");

        // Save Attachments using the consolidated method
        if (seventhStepDto.AttachmentDto != null && seventhStepDto.AttachmentDto.Any())
        {
            await _attachmentService.SaveAttachmentsWithAgreementId(seventhStepDto.AttachmentDto, agreement.FirstOrDefault()!.Id);
        }
    }

    public async Task<Response<FullAgreementDto>> GetByIdAsync(int agreementId, int step)
    {
        try
        {
            // Get agreement with all related data using multiple includes
            var agreementQuery = await _repositoryAgreement.Where(a => a.Id == agreementId);

            var data = await agreementQuery
                .Include(a => a.Client)
                .Include(a => a.LandInformation)
                .Include(a => a.AgreementPayment)
                    .ThenInclude(ap => ap.MonthlyPayment)
                .Include(a => a.Services)
                .Include(a => a.ProjectAreaUnits)
                .Include(a => a.MainContracts)
                    .ThenInclude(mc => mc.ContractorDuty)
                .Include(a => a.SupplierServices)
                .Include(a => a.QuantityBills)
                .Include(a => a.Attachments)
                .FirstOrDefaultAsync();

            if (data == null)
                return new Response<FullAgreementDto>(ResponseMessages.Agreement.NotFound);

            FullAgreementDto result;
            switch (step)
            {
                case (int)Steps.Step1:
                    var firstStep = new FirstStepDto
                    {
                        AgreementDto = data.Adapt<AgreementDto>(),
                        ClientDto = data.Client?.Adapt<ClientDto>(),
                        LandInformationDto = data.LandInformation?.Adapt<LandInformationDto>()
                    };
                    result = new FullAgreementDto { Step = step, FirstStepDto = firstStep };
                    break;

                case (int)Steps.Step2:
                    // Get agreement services using repository
                    var agreementServices = await _repositoryAgreementService.Where(s => s.AgreementId == agreementId);
                    var servicesList = agreementServices.ToList();

                    var secondStep = new SecondStepDto
                    {
                        AgreementPaymentDto = data.AgreementPayment?.Adapt<AgreementPaymentDto>() ?? new AgreementPaymentDto(),
                        AgreementServiceDto = servicesList.Adapt<List<AgreementServiceDto>>()
                    };

                    // Set AgreementId for the payment
                    if (secondStep.AgreementPaymentDto != null)
                    {
                        secondStep.AgreementPaymentDto.AgreementId = agreementId;
                    }

                    result = new FullAgreementDto { Step = step, SecondStepDto = secondStep };
                    break;

                case (int)Steps.Step3:
                    // Get project area units using repository
                    var projectAreaUnits = await _repositoryProjectAreaUnit.Where(p => p.AgreementId == agreementId);
                    var projectAreaUnitsList = projectAreaUnits.ToList();

                    var thirdStep = new ThirdStepDto
                    {
                        ProjectAreaUnitDto = projectAreaUnitsList.Adapt<List<ProjectAreaUnitDto>>()
                    };
                    result = new FullAgreementDto { Step = step, ThirdStepDto = thirdStep };
                    break;

                case (int)Steps.Step4:
                    // Get main contracts with contractor duties using repository
                    var mainContracts = await _repositoryMainContract.Where(m => m.AgreementId == agreementId);
                    var mainContractsList = mainContracts.ToList();

                    var fourthStep = new FourthStepDto
                    {
                        MainContractDto = new List<MainContractDto>()
                    };

                    foreach (var contract in mainContractsList)
                    {
                        var contractDto = contract.Adapt<MainContractDto>();

                        // Get contractor duties for this contract
                        var contractorDuties = await _repositoryContractorDuty.Where(cd => cd.MainContractId == contract.Id);
                        contractDto.ContractorDutyDto = contractorDuties.Adapt<List<ContractorDutyDto>>().ToList();

                        fourthStep.MainContractDto.Add(contractDto);
                    }

                    result = new FullAgreementDto { Step = step, FourthStepDto = fourthStep };
                    break;

                case (int)Steps.Step5:
                    // Get supplier services using repository
                    var supplierServices = await _repositorySupplierService.Where(s => s.AgreementId == agreementId);
                    var supplierServicesList = supplierServices.ToList();

                    var fifthStep = new FifthStepDto
                    {
                        SupplierServiceDto = supplierServicesList.Adapt<List<SupplierServiceDto>>()
                    };
                    result = new FullAgreementDto { Step = step, FifthStepDto = fifthStep };
                    break;

                case (int)Steps.Step6:
                    // Get quantity bills using repository
                    var quantityBills = await _repositoryQuantityBill.Where(q => q.AgreementId == agreementId);
                    var quantityBillsList = quantityBills.ToList();

                    var sixthStep = new SixthStepDto
                    {
                        QuantityBillDto = quantityBillsList.Adapt<List<QuantityBillDto>>()
                    };
                    result = new FullAgreementDto { Step = step, SixthStepDto = sixthStep };
                    break;

                case (int)Steps.Step7:
                    // Get attachments using repository
                    var attachments = await _repositoryAttachment.Where(a => a.AgreementId == agreementId);
                    var attachmentsList = attachments.ToList();

                    var seventhStep = new SeventhStepDto
                    {
                        AttachmentDto = attachmentsList.Adapt<List<AttachmentDto>>()
                    };
                    result = new FullAgreementDto { Step = step, SeventhStepDto = seventhStep };
                    break;

                default:
                    return new Response<FullAgreementDto>(ResponseMessages.Agreement.InvalidStep);
            }

            return new Response<FullAgreementDto>(result, ResponseMessages.Agreement.RetrievedSuccessfully);
        }
        catch (Exception ex)
        {
            return new Response<FullAgreementDto>($"{ResponseMessages.Agreement.RetrieveError}: {ex.Message}");
        }
    }

    public async Task<Response<List<GetAllAgreementDto>>> GetAllAsync()
    {
        try
        {
            // Get all agreements with all related data using multiple includes
            var agreementQuery = await _repositoryAgreement.Where(a => true);

            var data = await agreementQuery
                .Include(a => a.Client)
                .Include(a => a.LandInformation)
                .Include(a => a.AgreementPayment)
                    .ThenInclude(ap => ap.MonthlyPayment)
                .Include(a => a.Services)
                .Include(a => a.ProjectAreaUnits)
                .Include(a => a.MainContracts)
                    .ThenInclude(mc => mc.ContractorDuty)
                .Include(a => a.SupplierServices)
                .Include(a => a.QuantityBills)
                .Include(a => a.Attachments)
                .ToListAsync();

            var result = data.Adapt<List<GetAllAgreementDto>>();
            return new Response<List<GetAllAgreementDto>>(result, ResponseMessages.Agreement.ListRetrievedSuccessfully);
        }
        catch (Exception ex)
        {
            return new Response<List<GetAllAgreementDto>>($"{ResponseMessages.Agreement.ListRetrieveError}: {ex.Message}");
        }
    }

    public async Task<Response<PagedResponse<List<GetAllAgreementDto>>>> GetAllPagedAsync(RequestParameter requestParameter)
    {
        try
        {
            // Get all agreements with all related data using multiple includes
            var agreementQuery = await _repositoryAgreement.Where(a => true);

            var query = agreementQuery
                .Include(a => a.Client)
                .Include(a => a.LandInformation)
                .Include(a => a.AgreementPayment)
                    .ThenInclude(ap => ap.MonthlyPayment)
                .Include(a => a.Services)
                .Include(a => a.ProjectAreaUnits)
                .Include(a => a.MainContracts)
                    .ThenInclude(mc => mc.ContractorDuty)
                .Include(a => a.SupplierServices)
                .Include(a => a.QuantityBills)
                .Include(a => a.Attachments);

            var totalRecords = await query.CountAsync();

            var pagedData = await query
                .Skip((requestParameter.PageNumber - 1) * requestParameter.PageSize)
                .Take(requestParameter.PageSize)
                .ToListAsync();

            var data = pagedData.Adapt<List<GetAllAgreementDto>>();

            var result = new PagedResponse<List<GetAllAgreementDto>>(
                data,
                requestParameter.PageNumber,
                requestParameter.PageSize,
                totalRecords
            );

            return new Response<PagedResponse<List<GetAllAgreementDto>>>(result, ResponseMessages.Agreement.ListRetrievedSuccessfully);
        }
        catch (Exception ex)
        {
            return new Response<PagedResponse<List<GetAllAgreementDto>>>($"{ResponseMessages.Agreement.ListRetrieveError}: {ex.Message}");
        }
    }
}