using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_MasterClass_Learning.Advanced
{
    public class Exception_1
    {
        public static void Run4()
        {
            try
            {
                int a = 10;
                int b = 0;
                int result = a / b;
                Console.WriteLine(result);
            }
            catch(DivideByZeroException ex)
            { 
                Console.WriteLine("Can not divide by Zero");
                Console.WriteLine(ex.Message);

            }finally 
            {
                 Console.WriteLine("All time finallyblock colbe");
            
            }

            void checkAge(int age)
            {
                if (age < 18)
                {
                    throw new Exception("under 18 do not allow");
                }
                else
                {
                    Console.Write("Welcome");
                }
            }

            try
            {
                checkAge(15);

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: "+ ex.Message);
            }
        }
    }
}
