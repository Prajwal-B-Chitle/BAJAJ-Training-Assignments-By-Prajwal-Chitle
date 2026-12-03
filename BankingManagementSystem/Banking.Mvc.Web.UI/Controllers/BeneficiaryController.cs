using Banking.DAL;
using Banking.Entities;

namespace Banking.Mvc.Web.UI.Controllers;

public sealed class BeneficiaryController : EntityCrudController<Beneficiary>
{
    public BeneficiaryController(BankingDbContext context) : base(context)
    {
    }
}
