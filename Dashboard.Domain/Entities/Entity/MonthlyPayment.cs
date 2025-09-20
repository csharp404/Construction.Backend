using Dashboard.Domain.Common;

namespace Dashboard.Domain.Entities.Entity;

// #Second Step of Agreement Form
public class MonthlyPayment :BaseEntity
{
    public decimal Amount { set; get; }

    public virtual AgreementPayment? AgreementPayment { get; set; }
}