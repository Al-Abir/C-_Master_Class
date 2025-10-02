using System;
using System.Collections.Generic;
namespace C_MasterClass_Learning.Basic
{
    public static class StudentInput
    {
        public static void AddStudent(List<Student> students)
        {
            Console.Write("Enter Name: "); string name = Console.ReadLine();
            Console.Write("Enter Age: "); int age = int.Parse(Console.ReadLine());
            Console.Write("Enter Fee: "); decimal fee = decimal.Parse(Console.ReadLine());
            Console.Write("Enter number of subjects: "); int subjectCount = int.Parse(Console.ReadLine());

            Student student = new Student(name, age, subjectCount, fee);

            for (int i = 0; i < subjectCount; i++)
            {
                Console.Write($"Enter mark for subject {i + 1}: ");
                student.Marks[i] = double.Parse(Console.ReadLine());
            }

            double avg = StudentCalculation.CalculateAverage(student);
            student.IsPassed = (avg >= Student.PASS_MARK);
            student.Grade = StudentCalculation.GetGrade(avg);

            students.Add(student);
            Console.WriteLine("✅ Student added successfully!");
        }
    }
}
