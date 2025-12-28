using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_MasterClass_Learning.Fundamental
{
    public static class Fundamental
    {
        // Constant
        const double PI = 3.1416;

        // Readonly (runtime এ set হয়)
        readonly int appVersion = 1;

        public  static void Run3()
        {
            // -------------------------------
            // 1️⃣ Variables & Data Types
            // -------------------------------
            int age = 22;
            string name = "Hridoy";
            bool isStudent = true;
            float height = 5.8f;
            double salary = 25000.50;
            decimal balance = 12345.75m;
            char grade = 'A';

            // -------------------------------
            // 2️⃣ Input / Output
            // -------------------------------
            Console.Write("Enter your city: ");
            string city = Console.ReadLine();

            Console.WriteLine($"Name: {name}, Age: {age}, City: {city}");

            // -------------------------------
            // 3️⃣ Operators
            // -------------------------------

            // Arithmetic
            int a = 10, b = 3;
            Console.WriteLine(a + b);
            Console.WriteLine(a % b);

            // Comparison
            Console.WriteLine(a > b);   // true

            // Logical
            Console.WriteLine(age > 18 && isStudent);

            // Bitwise
            int x = 5, y = 3;
            Console.WriteLine(x & y);

            // Assignment
            a += 5;

            // -------------------------------
            // 4️⃣ Conditional Statements
            // -------------------------------
            if (age >= 18)
            {
                Console.WriteLine("Adult");
            }
            else
            {
                Console.WriteLine("Minor");
            }

            // switch
            switch (grade)
            {
                case 'A':
                    Console.WriteLine("Excellent");
                    break;
                case 'B':
                    Console.WriteLine("Good");
                    break;
                default:
                    Console.WriteLine("Average");
                    break;
            }

            // -------------------------------
            // 5️⃣ Loops
            // -------------------------------
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine("For loop: " + i);
            }

            int k = 1;
            while (k <= 2)
            {
                Console.WriteLine("While loop");
                k++;
            }

            do
            {
                Console.WriteLine("Do While loop");
            } while (false);

            string[] fruits = { "Apple", "Banana", "Mango" };
            foreach (string fruit in fruits)
            {
                Console.WriteLine(fruit);
            }

            // -------------------------------
            // 6️⃣ Methods (Function Call)
            // -------------------------------
            int sum = Add(5, 10);
            Console.WriteLine("Sum: " + sum);

            double sum2 = Add(2.5, 3.5);
            Console.WriteLine("Sum Double: " + sum2);

            // -------------------------------
            // 7️⃣ String Methods
            // -------------------------------
            string text = "Hello World";

            Console.WriteLine(text.Substring(0, 5));
            Console.WriteLine(text.IndexOf("World"));
            Console.WriteLine(text.Replace("World", "C#"));

            string[] parts = text.Split(' ');
            Console.WriteLine(parts[0]);

            // -------------------------------
            // 8️⃣ String Formatting
            // -------------------------------
            Console.WriteLine($"Name: {name}, Balance: {balance}");
            Console.WriteLine(String.Format("Age: {0}", age));

            // -------------------------------
            // 9️⃣ Character Methods
            // -------------------------------
            char ch = '9';
            Console.WriteLine(char.IsDigit(ch));
            Console.WriteLine(char.IsLetter(ch));
        }

        // -------------------------------
        // 🔟 Method Overloading
        // -------------------------------
        static int Add(int a, int b)
        {
            return a + b;
        }

        static double Add(double a, double b)
        {
            return a + b;
        }
    }

}

