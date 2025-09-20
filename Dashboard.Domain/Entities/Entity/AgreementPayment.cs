using Dashboard.Domain.Common;
using Dashboard.Domain.Entities.LookUp;

namespace Dashboard.Domain.Entities.Entity;

// #Second Step of Agreement Form
public class AgreementPayment : BaseEntity
{
    public int? ContractTypeId { get; set; }
    public virtual ContractType? ContractType { get; set; }

    public int? ContractModelId { get; set; }
    public virtual ContractModel? ContractModel { get; set; }

    public int? PaymentMethodId { get; set; }
    public virtual PaymentMethod? PaymentMethod { get; set; }

    public int? MonthlyPaymentId { get; set; }
    public virtual MonthlyPayment? MonthlyPayment { get; set; }

    public int  AgreementId {set; get; }
    public virtual Agreement? Agreement {set; get; }
}