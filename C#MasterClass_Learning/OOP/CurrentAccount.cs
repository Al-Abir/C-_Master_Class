using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_MasterClass_Learning.OOP
{
    
    
        class CurrentAccount : Account
        {
            public CurrentAccount(string accNo, string holder, double balance)
                : base(accNo, holder, balance)
            { }

            public override void CalculateInterest()
            {
                Console.WriteLine("Current Account has no interest.");
            }

            public override void DisplayInfo()
            {
                Console.WriteLine($"[Current Account] Holder: {HolderName}, Balance: {Balance}");
            }
        }
    }


