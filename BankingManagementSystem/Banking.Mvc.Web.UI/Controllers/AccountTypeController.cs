using Banking.DAL;
using Banking.Entities;

namespace Banking.Mvc.Web.UI.Controllers;

public sealed class AccountTypeController : EntityCrudController<AccountType>
{
    public AccountTypeController(BankingDbContext context) : base(context)
    {
    }
}
