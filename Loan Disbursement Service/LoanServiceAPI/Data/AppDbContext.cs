using LoanServiceAPI.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;


namespace LoanServiceAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }


        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<CustomerIdentity> CustomerIdentities { get; set; } = null!;
        public DbSet<Account> Accounts { get; set; } = null!;
        public DbSet<LoanPlan> LoanPlans { get; set; } = null!;
        public DbSet<LoanApplication> LoanApplications { get; set; } = null!;
        public DbSet<Loan> Loans { get; set; } = null!;
        public DbSet<Disbursement> Disbursements { get; set; } = null!;
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Seed a sample loan plan
            modelBuilder.Entity<LoanPlan>().HasData(new LoanPlan
            {
                Id = 1,
                Name = "Standard Consumer Loan",
                MinAmount = 1000000m,
                MaxAmount = 50000000m,
                InterestRateAnnual = 0.18m,
                MinTermMonths = 3,
                MaxTermMonths = 24
            });
        }
    }
}