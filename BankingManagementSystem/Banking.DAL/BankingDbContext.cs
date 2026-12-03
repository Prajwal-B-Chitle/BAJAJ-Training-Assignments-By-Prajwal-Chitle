using System;
using System.Collections.Generic;
using System.Text;
using Banking.Entities;
using Microsoft.EntityFrameworkCore;

namespace Banking.DAL
{
    public class BankingDbContext : DbContext
    {
        public BankingDbContext()
        {
        }

        public BankingDbContext(
            DbContextOptions<BankingDbContext> options)
            : base(options)
        {
        }

        public DbSet<Branch> Branches { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Account> Accounts { get; set; }

        public DbSet<AccountType> AccountTypes { get; set; }

        public DbSet<Transaction> Transactions { get; set; }

        public DbSet<Beneficiary> Beneficiaries { get; set; }

        public DbSet<Loan> Loans { get; set; }

        public DbSet<LoanPayment> LoanPayments { get; set; }

        public DbSet<Card> Cards { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server = PRAJWALASUS\\SQLEXPRESS;Database = BankingManagement;Integrated Security = true;Encrypt = true; Trust Server Certificate=True");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Primary key configuration
            modelBuilder.Entity<Branch>()
                .HasKey(b => b.BranchId);

            // 2. Unique constraint on IFSC code
            modelBuilder.Entity<Branch>()
                .HasIndex(b => b.IFSCCode)
                .IsUnique();

            // 3. Branch - Employee relationship
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Branch)
                .WithMany(b => b.Employees)
                .HasForeignKey(e => e.BranchId)
                .IsRequired();

            // 4. Customer - Account relationship
            modelBuilder.Entity<Account>()
                .HasOne(a => a.Customer)
                .WithMany(c => c.Accounts)
                .HasForeignKey(a => a.CustomerId);

            // 5. Branch - Account relationship
            modelBuilder.Entity<Account>()
                .HasOne(a => a.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(a => a.BranchId);

            // 6. AccountType - Account relationship
            modelBuilder.Entity<Account>()
                .HasOne(a => a.AccountType)
                .WithMany(at => at.Accounts)
                .HasForeignKey(a => a.AccountTypeId);

            // 7. Account - Transaction relationship
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Account)
                .WithMany()
                .HasForeignKey(t => t.AccountId);

            // 8. Customer - Beneficiary relationship
            modelBuilder.Entity<Beneficiary>()
                .HasOne(b => b.Customer)
                .WithMany(c => c.Beneficiaries)
                .HasForeignKey(b => b.CustomerId);

            // 9. Customer - Loan relationship
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Customer)
                .WithMany(c => c.Loans)
                .HasForeignKey(l => l.CustomerId);

            // 10. Loan - LoanPayment relationship
            modelBuilder.Entity<LoanPayment>()
                .HasOne(lp => lp.Loan)
                .WithMany(l => l.LoanPayments)
                .HasForeignKey(lp => lp.LoanId);

            // 11. Account - Card relationship
            modelBuilder.Entity<Card>()
                .HasOne(c => c.Account)
                .WithMany(a => a.Cards)
                .HasForeignKey(c => c.AccountId);

            // 12. Account number must be unique
            modelBuilder.Entity<Account>()
                .HasIndex(a => a.AccountNumber)
                .IsUnique();

            // 13. Configure decimal precision
            modelBuilder.Entity<Account>()
                .Property(a => a.Balance)
                .HasPrecision(18, 2);

            // 14. Configure string column length
            modelBuilder.Entity<Customer>()
                .Property(c => c.FirstName)
                .HasMaxLength(50)
                .IsRequired();

            // 15. Configure transaction amount
            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasPrecision(18, 2);

            // Customer-specific Fluent API examples
            modelBuilder.Entity<Customer>()
                .HasKey(c => c.CustomerId);

            modelBuilder.Entity<Customer>()
                .ToTable("Customers");

            modelBuilder.Entity<Customer>()
                .Property(c => c.LastName)
                .HasMaxLength(50)
                .IsRequired();

            modelBuilder.Entity<Customer>()
                .Property(c => c.Email)
                .HasMaxLength(150)
                .IsRequired();

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .Property(c => c.PhoneNumber)
                .HasMaxLength(15)
                .IsRequired();

            modelBuilder.Entity<Customer>()
                .Property(c => c.AadharNumber)
                .HasMaxLength(12)
                .IsRequired();

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.AadharNumber)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .Property(c => c.Gender)
                .HasMaxLength(20)
                .IsRequired();
        }
    }
    }
