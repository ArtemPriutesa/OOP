namespace P01_BillsPaymentSystem.App
{
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using Microsoft.EntityFrameworkCore;
    using P01_BillsPaymentSystem.Data;
    using P01_BillsPaymentSystem.Data.Models;
    using Bogus;

    public class StartUp
    {
        public static void Main(string[] args)
        {
            using (var context = new BillsPaymentSystemContext())
            {
                /*context.Database.EnsureDeleted(); // Видалить стару базу
                context.Database.EnsureCreated();*/ // Створить нову базу

                if (!context.Users.Any())
                {
                    Console.WriteLine("Generating data with Bogus...");
                    SeedBogus(context);
                    Console.WriteLine("Data generated successfully!");
                }
                else
                {
                    Console.WriteLine("Database already contains data.");
                }

                GetUserDetails(context, 1);
                PayBills(context, 1, 2000);
            }
        }

        public static void SeedBogus(BillsPaymentSystemContext context)
        {
            var bankAccountFaker = new Faker<BankAccount>()
                .RuleFor(b => b.Balance, f => f.Finance.Amount(100, 50000))
                .RuleFor(b => b.BankName, f => f.Company.CompanyName() + " Bank")
                .RuleFor(b => b.SwiftCode, f => f.Finance.Bic());

            var creditCardFaker = new Faker<CreditCard>()
                .RuleFor(c => c.Limit, f => f.Finance.Amount(5000, 20000))
                .RuleFor(c => c.MoneyOwed, (f, c) => f.Finance.Amount(0, c.Limit))
                .RuleFor(c => c.ExpirationDate, f => f.Date.Future(3)); 

            var userFaker = new Faker<User>()
                .RuleFor(u => u.FirstName, f => f.Name.FirstName())
                .RuleFor(u => u.LastName, f => f.Name.LastName())
                .RuleFor(u => u.Email, (f, u) => f.Internet.Email(u.FirstName, u.LastName))
                .RuleFor(u => u.Password, f => f.Internet.Password())
                .RuleFor(u => u.PaymentMethods, f => 
                {
                    var methods = new List<PaymentMethod>();
                    int count = f.Random.Int(1, 3);

                    for (int i = 0; i < count; i++)
                    {
                        var pm = new PaymentMethod();
                        
                        if (f.Random.Bool())
                        {
                            pm.Type = PaymentMethodType.BankAccount;
                            pm.BankAccount = bankAccountFaker.Generate();
                        }
                        else
                        {
                            pm.Type = PaymentMethodType.CreditCard;
                            pm.CreditCard = creditCardFaker.Generate();
                        }
                        methods.Add(pm);
                    }
                    return methods;
                });

            var users = userFaker.Generate(20);

            context.Users.AddRange(users);
            context.SaveChanges();
        }

        public static void PayBills(BillsPaymentSystemContext context, int userId, decimal amount)
        {
            var user = context.Users
                .Include(u => u.PaymentMethods).ThenInclude(pm => pm.BankAccount)
                .Include(u => u.PaymentMethods).ThenInclude(pm => pm.CreditCard)
                .FirstOrDefault(u => u.UserId == userId);

            if (user == null) { Console.WriteLine($"User {userId} not found"); return; }

            var bankTotal = user.PaymentMethods.Where(x => x.BankAccount != null).Sum(x => x.BankAccount.Balance);
            var cardTotal = user.PaymentMethods.Where(x => x.CreditCard != null).Sum(x => x.CreditCard.LimitLeft);

            Console.WriteLine($"\n--- Payment Operation ---");
            Console.WriteLine($"User: {user.FirstName} {user.LastName}");
            Console.WriteLine($"Trying to pay: {amount:C}. Total funds available: {(bankTotal + cardTotal):C}");

            if (bankTotal + cardTotal < amount)
            {
                Console.WriteLine("Insufficient funds!");
                return;
            }

            var bankAccounts = user.PaymentMethods
                .Where(pm => pm.BankAccount != null)
                .Select(pm => pm.BankAccount)
                .OrderBy(ba => ba.BankAccountId)
                .ToList();
            
            foreach (var account in bankAccounts)
            {
                if (amount <= 0) break;
                decimal withdrawal = Math.Min(amount, account.Balance);
                account.Withdraw(withdrawal);
                amount -= withdrawal;
                Console.WriteLine($"Withdrawn {withdrawal:C} from Bank Account {account.BankAccountId}");
            }

            if (amount > 0)
            {
                var creditCards = user.PaymentMethods
                    .Where(pm => pm.CreditCard != null)
                    .Select(pm => pm.CreditCard)
                    .OrderBy(cc => cc.CreditCardId)
                    .ToList();

                foreach (var card in creditCards)
                {
                    if (amount <= 0) break;
                    decimal withdrawal = Math.Min(amount, card.LimitLeft);
                    card.Withdraw(withdrawal);
                    amount -= withdrawal;
                    Console.WriteLine($"Withdrawn {withdrawal:C} from Credit Card {card.CreditCardId}");
                }
            }
            context.SaveChanges();
            Console.WriteLine("Bills paid successfully!");
        }

        public static void GetUserDetails(BillsPaymentSystemContext context, int userId)
        {
            var user = context.Users
                .Include(u => u.PaymentMethods).ThenInclude(pm => pm.BankAccount)
                .Include(u => u.PaymentMethods).ThenInclude(pm => pm.CreditCard)
                .FirstOrDefault(u => u.UserId == userId);

            if (user == null) return;

            Console.WriteLine($"\n--- User Details ---");
            Console.WriteLine($"User: {user.FirstName} {user.LastName}");
            Console.WriteLine("Bank Accounts:");
            foreach (var pm in user.PaymentMethods.Where(x => x.BankAccount != null))
            {
                Console.WriteLine($"-- ID: {pm.BankAccount.BankAccountId}, Balance: {pm.BankAccount.Balance:C}, Bank: {pm.BankAccount.BankName}");
            }
            Console.WriteLine("Credit Cards:");
            foreach (var pm in user.PaymentMethods.Where(x => x.CreditCard != null))
            {
                Console.WriteLine($"-- ID: {pm.CreditCard.CreditCardId}, Limit: {pm.CreditCard.Limit:C}, Owed: {pm.CreditCard.MoneyOwed:C}, Left: {pm.CreditCard.LimitLeft:C}");
            }
        }
    }
}