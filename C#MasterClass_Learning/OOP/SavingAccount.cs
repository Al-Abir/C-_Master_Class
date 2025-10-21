using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_MasterClass_Learning.OOP
{
    
        class SavingAccount : Account
        {
            public SavingAccount(string accNo, string holder, double balance)
                : base(accNo, holder, balance)
            { }

            public override void CalculateInterest()
            {
                double interest = _balance * 0.04; // 4% interest
                _balance += interest;
                Console.WriteLine($"Interest added: {interest}");
            }

            public override void DisplayInfo()
            {
                Console.WriteLine($"[Saving Account] Holder: {HolderName}, Balance: {Balance}");
            }
        }
    }

