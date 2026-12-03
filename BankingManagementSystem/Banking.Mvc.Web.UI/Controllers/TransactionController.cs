using Banking.DAL;
using Banking.Entities;

namespace Banking.Mvc.Web.UI.Controllers;

public sealed class TransactionController : EntityCrudController<Transaction>
{
    public TransactionController(BankingDbContext context) : base(context)
    {
    }
}
