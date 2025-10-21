using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_MasterClass_Learning.OOP
{
    
        class BankService
        {
            private List<Account> accounts = new List<Account>();
            private static int accountCounter = 1000;

            public void CreateAccount(string? type, string? holderName, double initialBalance)
            {
                string accNo = "A" + (++accountCounter);
                Account? acc = null;

                if (type == "S")
                    acc = new SavingAccount(accNo, holderName!, initialBalance);
                else if (type == "C")
                    acc = new CurrentAccount(accNo, holderName!, initialBalance);
                else
                {
                    Console.WriteLine("Invalid account type!");
                    return;
                }

                accounts.Add(acc);
                Console.WriteLine($"✅ Account created successfully! Account No: {accNo}");
            }

            public void ViewAllAccounts()
            {
                if (accounts.Count == 0)
                {
                    Console.WriteLine("No accounts found.");
                    return;
                }

                Console.WriteLine("\n--- Account List ---");
                foreach (var acc in accounts)
                {
                    acc.DisplayInfo();
                }
            }

            public void Deposit(string? accNo, double amount)
            {
                var acc = accounts.FirstOrDefault(a => a.AccountNumber == accNo);
                if (acc == null)
                {
                    Console.WriteLine("Account not found!");
                    return;
                }

                acc.Deposit(amount);
                Console.WriteLine($"New Balance: {acc.Balance}");
            }

            public void Withdraw(string? accNo, double amount)
            {
                var acc = accounts.FirstOrDefault(a => a.AccountNumber == accNo);
                if (acc == null)
                {
                    Console.WriteLine("Account not found!");
                    return;
                }

                acc.Withdraw(amount);
                Console.WriteLine($"New Balance: {acc.Balance}");
            }

            public void CalculateInterestForAll()
            {
                if (accounts.Count == 0)
                {
                    Console.WriteLine("No accounts to calculate interest.");
                    return;
                }

                Console.WriteLine("\n--- Interest Calculation ---");
                foreach (var acc in accounts)
                {
                    acc.CalculateInterest();
                    Console.WriteLine($"{acc.HolderName} → Updated Balance: {acc.Balance}");
                }
            }
        }
    }


