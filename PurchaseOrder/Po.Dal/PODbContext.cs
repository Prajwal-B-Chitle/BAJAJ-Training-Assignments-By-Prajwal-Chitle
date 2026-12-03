
using Microsoft.EntityFrameworkCore;
using Entities;

namespace DAL
{
    public class PoDbContext : DbContext
    {
        public PoDbContext()
        {

        }

        public PoDbContext(DbContextOptions<PoDbContext> options)
            : base(options)
        {

        }

        // DbSets

        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Supplier> Suppliers { get; set; }

        public DbSet<Shipper> Shippers { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderDetails> OrderDetails { get; set; }

        public DbSet<Invoice> Invoices { get; set; }

        public DbSet<Employee> Employees { get; set; }


        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server = PRAJWALASUS\SQLEXPRESS;Database = PurchaseOrder;Integrated Security = true;Encrypt = true; Trust Server Certificate=True");
            }
        }
    }
}
