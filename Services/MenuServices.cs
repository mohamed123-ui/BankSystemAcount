using BankSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Services;

public class MenuService
{
    private readonly BankDbContext _context;

    public MenuService()
    {
        _context = new BankDbContext();
    }

    public void Start()
    {
        bool running = true;
        while (running)
        {
            Console.Clear();
            Console.WriteLine("National Bank\nManagement");
            Console.WriteLine("===================================");
            Console.WriteLine("1) Add a new Customer");
            Console.WriteLine("2) Open a new Account for a Customer");
            Console.WriteLine("3) Update Account Status (Active / Closed)");
            Console.WriteLine("4) Remove an Account from a Customer");
            Console.WriteLine("5) List all Customers (with accounts)");
            Console.WriteLine("0) Exit");
     Console.Write("Enter choice: ");

            string? choice = Console.ReadLine();
            switch (choice)
            {
                case "1": AddCustomer(); break;
                case "2": OpenAccount(); break;
                case "3": UpdateAccountStatus(); break;
                case "4": RemoveAccountFromCustomer(); break;
                case "5": ListCustomers(); break;
                case "0": running = false; break;
                default:
                    Console.WriteLine("Invalid Choice");
                    Pause();
                    break;
            }
        }
    }

    private void Pause()
    {
        Console.WriteLine("\nPress any key to return to the menu...");
        Console.ReadKey();
    }

    private void AddCustomer()
    {
        try
        {
            Console.Clear();
        Console.WriteLine("Add New Customer"); 
            
            Console.Write("Full Name: "); string fullName = Console.ReadLine()!;
            Console.Write("National ID: "); string nationalId = Console.ReadLine()!;
            Console.Write("Date of Birth (yyyy-MM-dd): "); DateTime dob = DateTime.Parse(Console.ReadLine()!);
            Console.Write("Email: "); string email = Console.ReadLine()!;
            Console.Write("Phone: "); string phone = Console.ReadLine()!;
            Console.Write("Address: "); string address = Console.ReadLine()!;
 Console.WriteLine("Customer Type:\n1) Individual\n2) Business");
            Console.Write("Choice: ");
            string typeChoice = Console.ReadLine()!;
            string customerType = (typeChoice == "1") ? "Individual" : "Business";

            var customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dob,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType
            };

            _context.Customers.Add(customer);
            _context.SaveChanges();
        Console.WriteLine($"Customer created successfully. CustomerId = {customer.Id}"); 
        }
        catch (Exception ex)
        {
       Console.WriteLine($"Error: Invalid input. {ex.Message}");
        }
        Pause();
    }

    private void OpenAccount()
    {
        try
        {
            Console.Clear();
          Console.WriteLine("Open New Account"); 
            
            Console.Write("Account Number: "); string accNum = Console.ReadLine()!;
            Console.WriteLine("Account Type:\n1) Savings\n2) Current\n3) Business"); 
            Console.Write("Choice: "); string accType = Console.ReadLine()!;

            Console.Write("Branch Code: "); string branchCode = Console.ReadLine()!;
            Console.Write("Customer Id: "); int customerId = int.Parse(Console.ReadLine()!);

       Console.WriteLine("Ownership Role:\n1) Primary\n2) CoHolder");
            Console.Write("Choice: "); string role = (Console.ReadLine() == "1") ? "Primary" : "CoHolder";

            var customer = _context.Customers.Find(customerId);
            var branch = _context.Branches.FirstOrDefault(b => b.Code == branchCode);

            if (customer != null && branch != null)
            {
                var account = new Account
                {
                    AccountNumber = accNum,
                    AccountType = accType == "1" ? "Savings" : (accType == "2" ? "Current" : "Business"),
                    BranchId = branch.Id,
                    AccountStatus = true // Active
                };

                _context.Accounts.Add(account);
                _context.SaveChanges();

                _context.CustomerAccounts.Add(new CustomerAccount
                {
                    CustomerId = customerId,
                    AccountId = account.Id,
                });
                _context.SaveChanges();

        Console.WriteLine($"Account '{accNum}' created and linked to customer {customerId} as {role} owner."); 
            }
            else
            {
                Console.WriteLine("Error: Customer or Branch not found!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        Pause();
    }

    private void UpdateAccountStatus()
    {
        Console.WriteLine("Update Account Status");
        Console.Write("Account Number: "); string accNum = Console.ReadLine()!;
        Console.Write("Customer Id: "); int cId = int.Parse(Console.ReadLine()!);

        var acc = _context.Accounts.FirstOrDefault(a => a.AccountNumber == accNum);
        if (acc != null)
        {
          Console.WriteLine("New Status:\n1) Active\n2) Closed"); 
            string choice = Console.ReadLine()!;
            acc.AccountStatus = (choice == "1");
            _context.SaveChanges();
    Console.WriteLine($"Status updated to {(acc.AccountStatus ? "Active" : "Closed")}.");
        }
        Pause();
    }

    private void RemoveAccountFromCustomer()
    {
        Console.WriteLine("Remove Account From Customer");
        Console.Write("Account Number: "); string accNum = Console.ReadLine()!;
        Console.Write("Customer Id: "); int cId = int.Parse(Console.ReadLine()!);

        var link = _context.CustomerAccounts
            .Include(ca => ca.Account)
            .FirstOrDefault(ca => ca.Account.AccountNumber == accNum && ca.CustomerId == cId);

        if (link != null)
        {
            _context.CustomerAccounts.Remove(link);
            _context.SaveChanges();
     Console.WriteLine("Ownership link deleted."); 
            
            bool otherOwners = _context.CustomerAccounts.Any(ca => ca.AccountId == link.AccountId);
            if (!otherOwners)
            {
                var acc = _context.Accounts.Find(link.AccountId);
                _context.Accounts.Remove(acc!);
                _context.SaveChanges();
              Console.WriteLine($"Account '{accNum}' was also removed.");
            }
        }
        Pause();
    }

    private void ListCustomers()
    {
       Console.WriteLine("--- All Customers");
        var customers = _context.Customers
            .Include(c => c.CustomerAccounts)
            .ThenInclude(ca => ca.Account)
            .ThenInclude(a => a.branch)
            .ToList();

        foreach (var c in customers)
        { Console.WriteLine($"#{c.Id} {c.FullName} ({c.CustomerType})"); 
            if (c.CustomerAccounts.Any())
            {
                foreach (var ca in c.CustomerAccounts)
                {
                    string status = ca.Account.AccountStatus ? "Active" : "Closed";
                    Console.WriteLine($"   {ca.Account.AccountNumber}-{ca.Account.AccountType} Balance: {ca.Account.CurrentBalance:N2} {ca.OwnershipType} {status} @{ca.Account.branch?.Name}");
                }
            }
            else
            {
               Console.WriteLine("   (no accounts)");
            }
        }
        Pause();
    }
}