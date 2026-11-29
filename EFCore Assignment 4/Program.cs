using EFCore_Assignment_4.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace EFCore_Assignment_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new BankDbContext();

            while (true)
            {
                ShowMenu();
                string? choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        AddCustomer(db);
                        break;
                    case "2":
                        AddAccount(db);
                        break;
                    case "3":
                        UpdateAccountStatus(db);
                        break;
                    case "4":
                        RemoveAccount(db);
                        break;
                    case "5":
                        ListCustomers(db);
                        break;
                    case "0":
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Error("Invalid choice. Please try again.");
                        break;
                }
                Pause();
            }
        }

        private static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("    National Bank — Management");
            Console.WriteLine("========================================");
            Console.WriteLine("  1) Add a new Customer");
            Console.WriteLine("  2) Open a new Account for a Customer");
            Console.WriteLine("  3) Update Account Status (Active / Closed)");
            Console.WriteLine("  4) Remove an Account from a Customer");
            Console.WriteLine("  5) List all Customers (with accounts)");
            Console.WriteLine("  0) Exit");
            Console.WriteLine("----------------------------------------");
            Console.Write("  Enter choice: ");
        }

        private static void AddCustomer(BankDbContext db)
        {
            Console.Clear();
            Console.WriteLine("Add a new Customer");
            Console.WriteLine("------------------");
            string fullName = Ask("Full Name", s =>
            s.Length < 3 ? "Name must be at least 3 characters." :
            s.Length > 100 ? "Name is too long (max 100)." : null);

            string nationalId = Ask("National ID", s =>
            !Regex.IsMatch(s, @"^\d{10,14}$") ? "National ID must be 10-14 digits." :
            db.Customers.Any(c => c.NationalId == s) ? "A customer with this National ID already exists." : null);

            var dobText = Ask("Date of Birth (yyyy-MM-dd)", s =>
            !TryParseDate(s, out var d) ? "Invalid date. Use format yyyy-MM-dd." :
            d > DateTime.Today ? "Date of birth can't be in the future." :
            d.Year < 1900 ? "Date of birth is too old." : null);
            TryParseDate(dobText, out var dob);

            var email = Ask("Email", s => IsValidEmail(s) ? null : "Invalid email address.");

            var phone = Ask("Phone", s =>
            Regex.IsMatch(s, @"^\+?\d{10,15}$") ? null : "Phone must be 10-15 digits (optional leading +).");

            var address = Ask("Address", s =>
            s.Length < 5 ? "Address must be at least 5 characters." :
            s.Length > 200 ? "Address is too long (max 200)." : null);

            var typeChoice = AskChoice("Customer Type", new[] { "Individual", "Business" });

            var customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dob,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = (CustomerType)typeChoice
            };

            db.Customers.Add(customer);
            db.SaveChanges();
            Success($"\nCustomer created successfully. CustomerId = {customer.Id}");

        }


        private static void AddAccount(BankDbContext db)
        {
            Console.Clear();
            Console.WriteLine("\n--- Open New Account ---");

            var accountNumber = Ask("Account Number", s =>
                !Regex.IsMatch(s, @"^[A-Za-z0-9\-]{3,20}$") ? "Use 3-20 letters/digits/dashes." :
                db.Accounts.Any(a => a.AccountNumber == s) ? "This account number already exists." : null);

            var typeChoice = AskChoice("Account Type", new[] { "Savings", "Current", "Business" });

            var branchCode = Ask("Branch Code", s => s.Length == 0 ? "Branch code is required." : null).ToUpper();
            var customerId = AskInt("Customer Id");

            var roleChoice = AskChoice("Ownership Role", new[] { "Primary", "Joint" });

            Info($"Validating branch '{branchCode}' and customer #{customerId}...");

            if (!db.Branches.Any(b => b.Code == branchCode))
            {
                Error($"Branch '{branchCode}' does not exist.");
                return;
            }

            var customer = db.Customers.FirstOrDefault(c => c.Id == customerId);
            if (customer is null)
            {
                Error($"Customer #{customerId} does not exist.");
                return;
            }

            var role = (OwnershipType)roleChoice;

            var account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = (AccountType)typeChoice,
                BranchCode = branchCode,
                CurrentBalance = 0m,
                OpeningDate = DateTime.Now
            };

            account.CustomerAccounts.Add(new CustomerAccount
            {
                CustomerId = customerId,
                OwnershipType = role,
                OwnershipStartDate = DateTime.Now,
                AccountStatus = AccountStatus.Active
            });

            db.Accounts.Add(account);
            db.SaveChanges();

            Success($"Account '{accountNumber}' created and linked to customer {customerId} as {role} owner.");
        }

        private static void UpdateAccountStatus(BankDbContext db)
        {
            Console.Clear();
            Console.WriteLine("\n--- Update Account Status ---");

            var accountNumber = Ask("Account Number", s => s.Length == 0 ? "Account number is required." : null);
            var customerId = AskInt("Customer Id");

            var link = db.CustomerAccounts.FirstOrDefault(ca => ca.CustomerId == customerId && ca.AccountNumber == accountNumber);
            if (link is null)
            {
                Error("No ownership link found for this account number and customer.");
                return;
            }
            Console.WriteLine($"Current status: {link.AccountStatus}");

            var statusChoice = AskChoice("New Status", new[] { "Active", "Closed" });
            link.AccountStatus = (AccountStatus)statusChoice;
            db.SaveChanges();

            Success($"Status updated to {link.AccountStatus}.");
        }

        private static void RemoveAccount(BankDbContext db)
        {
            Console.Clear();
            Console.WriteLine("\n--- Remove Account From Customer ---");

            var accountNumber = Ask("Account Number", s => s.Length == 0 ? "Account number is required." : null);
            var customerId = AskInt("Customer Id");

            var link = db.CustomerAccounts.FirstOrDefault(ca => ca.CustomerId == customerId && ca.AccountNumber == accountNumber);
            if (link is null)
            {
                Error("No ownership link found for this account number and customer.");
                return;
            }

            bool isLastOwner = !db.CustomerAccounts
                .Any(ca => ca.AccountNumber == accountNumber && ca.CustomerId != customerId);

            db.CustomerAccounts.Remove(link);

            if (isLastOwner)
            {
                var account = db.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
                if (account is not null) db.Accounts.Remove(account);
            }

            db.SaveChanges();

            Console.WriteLine();
            Success("  Ownership link deleted.");
            if (isLastOwner)
                Info($"      That was the last owner — account '{accountNumber}' was also removed.");
        }

        private static void ListCustomers(BankDbContext db)
        {
            Console.Clear();
            Console.WriteLine("\n--- All Customers ---\n");

            var customers = db.Customers
                .AsNoTracking()
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                        .ThenInclude(a => a.Branch)
                .OrderBy(c => c.Id)
                .ToList();

            if (customers.Count == 0)
            {
                Console.WriteLine("  (no customers)");
                return;
            }

            foreach (var c in customers)
            {
                Console.WriteLine($"  #{c.Id} {c.FullName} ({c.CustomerType})");

                if (c.CustomerAccounts.Count == 0)
                {
                    Console.WriteLine("      (no accounts)");
                    continue;
                }

                foreach (var ca in c.CustomerAccounts)
                {
                    var a = ca.Account;
                    Console.WriteLine(
                        $"      {a.AccountNumber,-10} {a.AccountType,-9} Balance: {a.CurrentBalance,12:N2}   " +
                        $"{ca.OwnershipType,-8} {ca.AccountStatus,-7} @ {a.Branch.Name}");
                }
            }
        }




        private static string Ask(string label, Func<string, string?> validate)
        {
            while (true)
            {
                Console.Write($"{label,-16}: ");
                var input = (Console.ReadLine() ?? "").Trim();
                var error = validate(input);
                if (error is null) return input;
                Error(error);
            }
        }

        private static int AskInt(string label)
        {
            while (true)
            {
                Console.Write($"{label,-16}: ");
                if (int.TryParse(Console.ReadLine()?.Trim(), out var n) && n > 0) return n;
                Error("Please enter a valid positive number.");
            }
        }


        private static int AskChoice(string title, string[] options)
        {
            Console.WriteLine($"{title}:");
            for (int i = 0; i < options.Length; i++)
                Console.WriteLine($"    {i + 1}) {options[i]}");

            while (true)
            {
                Console.Write("  Choice: ");
                if (int.TryParse(Console.ReadLine()?.Trim(), out var n) && n >= 1 && n <= options.Length)
                    return n;
                Error($"Please enter a number between 1 and {options.Length}.");
            }
        }

        private static bool TryParseDate(string s, out DateTime d) =>
        DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d);

        private static bool IsValidEmail(string email)
        {
            Regex emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            return emailRegex.IsMatch(email);
        }

        private static void Success(string msg) => Print(msg, ConsoleColor.Green);
        private static void Error(string msg) => Print(msg, ConsoleColor.Red);
        private static void Info(string msg) => Print(msg, ConsoleColor.Cyan);

        private static void Print(string msg, ConsoleColor color)
        {
            var old = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(msg);
            Console.ForegroundColor = old;
        }

        private static void Pause()
        {
            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey(true);
        }
    }
}
