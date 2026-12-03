using Banking.DAL;
using Banking.Entities;

namespace Banking.Mvc.Web.UI.Controllers;

public sealed class AccountController : EntityCrudController<Account>
{
    public AccountController(BankingDbContext context) : base(context)
    {
    }
}
