using Microsoft.EntityFrameworkCore;
using PO.Entities;

namespace PO.Dal
{
    public class PoDbcontext : DbContext
    {

        public PoDbcontext()
        {
            
        }
        public PoDbcontext(DbContextOptions<PoDbcontext> options) : base(options)
        {


        }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<Invoice> Invoices { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server = PRAJWALASUS\\SQLEXPRESS;Database = EfCorePoDb;Integrated Security = true;Encrypt = true; Trust Server Certificate=True");
            }
        }

    }
}
