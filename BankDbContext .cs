using BankSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class BankDbContext : DbContext
    {
        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<Manager> Managers => Set<Manager>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Transaction> Transactions => Set<Transaction>();
        public DbSet<CustomerAccount> CustomerAccounts => Set<CustomerAccount>();
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
    "Server=.;Database=BankDB;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
                    modelBuilder.ApplyConfigurationsFromAssembly(typeof(BankDbContext).Assembly);


            modelBuilder.Entity<Branch>().HasData(
    new Branch
    {
        Id = 1,
        Code = "BR001",
        Name = "Cairo Branch",
        Address = "Nasr City",
        PhoneNumber = "01000000000"
    }
);

            modelBuilder.Entity<Manager>().HasData(
                new Manager
                {
                    Id = 1,
                    FullName = "Ahmed Ali",
                    Email = "ahmed@bank.com",
                    PhoneNumber = "01111111111",
                    HireDate = new DateTime(2020, 1, 1),
                    BranchId = 1
                }
            );

        }
    }
}
