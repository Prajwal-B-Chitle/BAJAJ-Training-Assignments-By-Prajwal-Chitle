using Banking.DAL;
using Banking.Entities;

namespace Banking.Mvc.Web.UI.Controllers;

public sealed class LoanPaymentController : EntityCrudController<LoanPayment>
{
    public LoanPaymentController(BankingDbContext context) : base(context)
    {
    }
}
