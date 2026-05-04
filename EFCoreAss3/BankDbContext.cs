using EFCoreAss3.Modals;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAss3
{
    public class BankDbContext : DbContext
    {
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.; Database=EFCoreAss3;Trusted_Connection=True;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Branch>().HasData(
                new Branch { Id = 1, Code = "B001", Name = "Cairo Branch", Address = "Nasr City", PhoneNumber = "0100000000" },
                new Branch { Id = 2, Code = "B002", Name = "Alexandria Branch", Address = "Smouha", PhoneNumber = "0100000001" },
                new Branch { Id = 3, Code = "B003", Name = "Giza Branch", Address = "Dokki", PhoneNumber = "0100000002" },
                new Branch { Id = 4, Code = "B004", Name = "Tanta Branch", Address = "El-Gharbia", PhoneNumber = "0100000003" }
    );

            modelBuilder.Entity<Manager>().HasData(
                new Manager { Id = 1, FullName = "Ahmed Ali", Email = "ahmed@bank.com", PhoneNumber = "0111111111", HireDate = DateTime.Now, BranchId = 1 },
                new Manager { Id = 2, FullName = "Sara Mohamed", Email = "sara@bank.com", PhoneNumber = "0111111112", HireDate = DateTime.Now, BranchId = 2 },
                new Manager { Id = 3, FullName = "Omar Hassan", Email = "omar@bank.com", PhoneNumber = "0111111113", HireDate = DateTime.Now, BranchId = 3 }
            );
        }
    }
}
