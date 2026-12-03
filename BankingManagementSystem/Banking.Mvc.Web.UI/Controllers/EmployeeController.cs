using Banking.DAL;
using Banking.Entities;

namespace Banking.Mvc.Web.UI.Controllers;

public sealed class EmployeeController : EntityCrudController<Employee>
{
    public EmployeeController(BankingDbContext context) : base(context)
    {
    }
}
