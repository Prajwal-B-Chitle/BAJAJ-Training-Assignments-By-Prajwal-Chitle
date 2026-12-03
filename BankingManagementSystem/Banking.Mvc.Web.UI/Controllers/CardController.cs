using Banking.DAL;
using Banking.Entities;

namespace Banking.Mvc.Web.UI.Controllers;

public sealed class CardController : EntityCrudController<Card>
{
    public CardController(BankingDbContext context) : base(context)
    {
    }
}
