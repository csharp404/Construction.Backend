using System.IdentityModel.Tokens.Jwt;
using Dashboard.Domain.Entities.LookUp;
using Dashboard.Domain.Entities.Entity;
using Microsoft.EntityFrameworkCore;


namespace Dashboard.Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{

    public DbSet<City> Cities { get; set; }
    public DbSet<Country> Countries { get; set; }
    public DbSet<Agreement> Agreements { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<LandInformation> LandInformation { get; set; }
    public DbSet<ContractModel> ContractModels { get; set; }
    public DbSet<ContractType> ContractTypes { get; set; }
    public DbSet<PaymentMethod> PaymentMethods { get; set; }
    public DbSet<MonthlyPayment> MonthlyPayments { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<AgreementService> AgreementServices { set; get; }
    public DbSet<AgreementPayment> AgreementPaymentServices { set; get; }
    public DbSet<Unit> Units { set; get; }
    public DbSet<Material> Materials { set; get; }
    public DbSet<Supplier> Suppliers { set; get; }
    public DbSet<SupplierService> SupplierServices { set; get; }
    public DbSet<QuantityBill> QuantityBills { set; get; }
    public DbSet<ProjectAreaUnit> ProjectAreaUnits { set; get; }

    public DbSet<ContractorDuty> ContractorDuties { set; get; }
    public DbSet<DutyResponsibility> DutyResponsibilities { set; get; }
    public DbSet<MainContract> MainContracts { set; get; }
    public DbSet<DutyType> DutyTypes { set; get; }
    public DbSet<Constructor> Constructors { set; get; }
    public DbSet<MainContractType> ConstructorTypes { set; get; }
    public DbSet<Attachment> Attachments { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}