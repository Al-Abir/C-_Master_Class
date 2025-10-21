using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_MasterClass_Learning.OOP
{
   
        class BankMangement
        {
            public void Run2()
            {
                BankService bankService = new BankService();
                bool exit = false;

                while (!exit)
                {
                    Console.WriteLine("\n==== Bank Management System ====");
                    Console.WriteLine("1. Create Account");
                    Console.WriteLine("2. View All Accounts");
                    Console.WriteLine("3. Deposit");
                    Console.WriteLine("4. Withdraw");
                    Console.WriteLine("5. Calculate Interest");
                    Console.WriteLine("6. Exit");
                    Console.Write("Choose option: ");

                    string? choice = Console.ReadLine();
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            Console.Write("Enter Account Type (S = Saving / C = Current): ");
                            string? type = Console.ReadLine()?.ToUpper();

                            Console.Write("Enter Holder Name: ");
                            string? name = Console.ReadLine();

                            Console.Write("Enter Initial Balance: ");
                            double initBalance = double.Parse(Console.ReadLine() ?? "0");

                            bankService.CreateAccount(type, name, initBalance);
                            break;

                        case "2":
                            bankService.ViewAllAccounts();
                            break;

                        case "3":
                            Console.Write("Enter Account Number: ");
                            string? depAccNo = Console.ReadLine();
                            Console.Write("Enter Deposit Amount: ");
                            double depAmount = double.Parse(Console.ReadLine() ?? "0");
                            bankService.Deposit(depAccNo, depAmount);
                            break;

                        case "4":
                            Console.Write("Enter Account Number: ");
                            string? wAccNo = Console.ReadLine();
                            Console.Write("Enter Withdraw Amount: ");
                            double wAmount = double.Parse(Console.ReadLine() ?? "0");
                            bankService.Withdraw(wAccNo, wAmount);
                            break;

                        case "5":
                            bankService.CalculateInterestForAll();
                            break;

                        case "6":
                            exit = true;
                            Console.WriteLine("Thank you for using Bank System!");
                            break;

                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }
                }
            }
        }
    }


