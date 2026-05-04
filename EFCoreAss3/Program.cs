using EFCoreAss3.Modals;
using Microsoft.EntityFrameworkCore;

namespace EFCoreAss3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var BankDB = new BankDbContext();

            while (true)
            {
                Console.WriteLine("===============================");
                Console.WriteLine(" Bank Managment");
                Console.WriteLine("==============================");
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. Open Account");
                Console.WriteLine("3. Update Account Status");
                Console.WriteLine("4. Remove Account from Customer");
                Console.WriteLine("5. List Customers");
                Console.WriteLine("0. Exit");
                Console.WriteLine("===========================");
                Console.WriteLine("Your Choice");

                var choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddCustomer();
                            break;

                        case "2":
                            OpenAccount();
                            break;

                        case "3":
                            UpdateAccountStatus();
                            break;

                        case "4":
                            RemoveCustomerAccount();
                            break;

                        case "5":
                            ListCustomers();
                            break;

                        case "0":
                            return;

                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

                Console.WriteLine("\nPress any key to return to menu...");
                Console.ReadKey();
            }
        }

        static void AddCustomer()
        {
            using var BankDB = new BankDbContext();
            Console.Write("National ID: ");
            var nid = Console.ReadLine();
            Console.WriteLine("Enter Customer Name:");
            var name = Console.ReadLine();
            Console.WriteLine("Enter Customer Email:");
            var email = Console.ReadLine();
            Console.WriteLine("Enter Customer Phone:");
            var phone = Console.ReadLine();
            Console.Write("DOB (yyyy-mm-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime dob))
                throw new Exception("Invalid Date!");
            Console.Write("Address: ");
            var address = Console.ReadLine();
            Console.Write("Type (Individual/Business): ");
            var type = Console.ReadLine();

            var customer = new Customer
            { NationalId = nid, FullName = name, Email = email, PhoneNumber = phone, DateOfBirth = dob,
                Address = address, CustomerType = type };
            BankDB.Customers.Add(customer);
            BankDB.SaveChanges();
            Console.WriteLine("Customer added successfully!");
        }
        static void OpenAccount()
        {
            using var BankDB = new BankDbContext();
            Console.Write("Customer ID: ");
            if (!int.TryParse(Console.ReadLine(), out int customerId))
                throw new Exception("Invalid Customer ID!");
            Console.Write("Account Number: ");
            var accNum = Console.ReadLine();

            Console.Write("Account Type:  Saving/Current/Business ");
            var type = Console.ReadLine();

            Console.Write("Branch Code: ");
            var branchCode = Console.ReadLine();
            Console.Write("Ownership (Primary/CoHolder): ");
            var role = Console.ReadLine();
            var branch = BankDB.Branches.FirstOrDefault(b => b.Code == branchCode);
            if (branch == null)
                throw new Exception("Branch not found!");
            var customer = BankDB.Customers.Find(customerId);
            if (customer == null)
                throw new Exception("Customer not found!");

            var account = new Account {
                AccountNumber = accNum,
                AccountType = type,
                OpeningDate = DateTime.Now,
                BranchId = branch.Id,
                CurrentBalance = 0
            };
            BankDB.Accounts.Add(account);
            BankDB.SaveChanges();
            var customerAccount = new CustomerAccount
            {
                CustomerId = customerId,
                AccountId = account.Id,
                OwnershipType = role,
                OwnershipStartDate = DateTime.Now,
                AccountStatus = "Active"
            };
            BankDB.CustomerAccounts.Add(customerAccount);
            BankDB.SaveChanges();
            Console.WriteLine("Account opened successfully!");
        }
        static void UpdateAccountStatus()
        {
            using var BankDB = new BankDbContext();
            Console.Write("Account Number: ");
            var accNum = Console.ReadLine();
            Console.Write("Account ID: ");
            if (!int.TryParse(Console.ReadLine(), out int accountId))
                throw new Exception("Invalid Account ID!");
            Console.Write("Customer Id: ");
            if (!int.TryParse(Console.ReadLine(), out int custId))
                throw new Exception("Invalid Customer ID");
            var ca = BankDB.CustomerAccounts
                       .Include(x => x.Account)
                       .FirstOrDefault(x => x.CustomerId == custId && x.Account.AccountNumber == accNum);
            var account = BankDB.Accounts.Find(accountId);
            if (ca == null)
                throw new Exception("Account not found!");
            ca.AccountStatus = ca.AccountStatus == "Active" ? "Inactive" : "Active";
            BankDB.SaveChanges();
            Console.WriteLine("Account status updated successfully!");
        } 
        static void RemoveCustomerAccount()
        {
            using var db = new BankDbContext();

            Console.Write("Account Number: ");
            var accNum = Console.ReadLine();

            Console.Write("Customer Id: ");
            if (!int.TryParse(Console.ReadLine(), out int custId))
                throw new Exception("Invalid ID");

            var ca = db.CustomerAccounts
                .Include(x => x.Account)
                .FirstOrDefault(x => x.CustomerId == custId && x.Account.AccountNumber == accNum);

            if (ca == null)
                throw new Exception("Relation not found!");

            db.CustomerAccounts.Remove(ca);
            db.SaveChanges();

            Console.WriteLine(" Account removed ");
        }
        static void ListCustomers()
        {
            using var db = new BankDbContext();

            var customers = db.Customers
                .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                .ToList();

            foreach (var c in customers)
            {
                Console.WriteLine($" {c.FullName} ({c.Id})");

                foreach (var ca in c.CustomerAccounts)
                {
                    Console.WriteLine($"  {ca.Account.AccountNumber} | {ca.Account.AccountType} | {ca.AccountStatus}");
                }
            }
        }
    }
}

