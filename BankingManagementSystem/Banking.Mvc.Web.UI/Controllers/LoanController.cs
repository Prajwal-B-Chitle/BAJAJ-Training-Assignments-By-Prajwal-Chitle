using Banking.DAL;
using Banking.Entities;

namespace Banking.Mvc.Web.UI.Controllers;

public sealed class LoanController : EntityCrudController<Loan>
{
    public LoanController(BankingDbContext context) : base(context)
    {
    }
}
