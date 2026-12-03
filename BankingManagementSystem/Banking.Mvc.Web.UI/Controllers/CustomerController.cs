using Banking.DAL;
using Banking.Entities;

namespace Banking.Mvc.Web.UI.Controllers;

public sealed class CustomerController : EntityCrudController<Customer>
{
    public CustomerController(BankingDbContext context) : base(context)
    {
    }
}
