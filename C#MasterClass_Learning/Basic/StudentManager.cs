using System;
using System.Collections.Generic;
namespace C_MasterClass_Learning.Basic
{
    public class StudentManager
    {
        private List<Student> students = new List<Student>();

        public void Run()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===== Student Management System =====");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Show All Students");
                Console.WriteLine("3. Exit");
                Console.Write("Enter choice: ");

                string input = Console.ReadLine();
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("Invalid input!");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        StudentInput.AddStudent(students);
                        break;
                    case 2:
                        StudentDisplay.ShowAllStudents(students);
                        break;
                    case 3:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }
    }
}
