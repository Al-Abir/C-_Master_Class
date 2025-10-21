using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_MasterClass_Learning.OOP
{

        abstract class Account : ITransaction
        {
            private string _accountNumber;
            private string _holderName;
            protected double _balance;

            public string AccountNumber
            {
                get { return _accountNumber; }
                protected set { _accountNumber = value; }
            }

            public string HolderName
            {
                get { return _holderName; }
                protected set { _holderName = value; }
            }

            public double Balance
            {
                get { return _balance; }
            }

            public Account(string accNo, string holder, double balance)
            {
                _accountNumber = accNo;
                _holderName = holder;
                _balance = balance;
            }

            public virtual void Deposit(double amount)
            {
                if (amount <= 0)
                {
                    Console.WriteLine("Invalid amount!");
                    return;
                }
                _balance += amount;
                Console.WriteLine($"{amount} deposited successfully.");
            }

            public virtual void Withdraw(double amount)
            {
                if (amount <= 0)
                {
                    Console.WriteLine("Invalid amount!");
                    return;
                }

                if (amount <= _balance)
                {
                    _balance -= amount;
                    Console.WriteLine($"{amount} withdrawn successfully.");
                }
                else
                {
                    Console.WriteLine("Insufficient balance!");
                }
            }

            public abstract void CalculateInterest();

            public virtual void DisplayInfo()
            {
                Console.WriteLine($"Account No: {_accountNumber}, Holder: {_holderName}, Balance: {_balance}");
            }
        }
    

}
