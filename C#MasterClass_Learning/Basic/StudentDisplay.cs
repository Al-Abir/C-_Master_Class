using System;

namespace C_MasterClass_Learning.Basic
{
    public static class StudentDisplay
    {
        public static void ShowStudentInfo(Student student)
        {
            double avg = StudentCalculation.CalculateAverage(student);
            
            Console.WriteLine($"\n--- Student Info ---");
            Console.WriteLine($"ID: {student.Id}");
            Console.WriteLine($"Name: {student.Name}");
            Console.WriteLine($"Age: {student.Age}");
            Console.WriteLine($"Institute: {Student.InstituteName}");

            Console.Write("Marks: ");
            foreach (var m in student.Marks)
                Console.Write(m + " ");

            Console.WriteLine($"\nAverage: {avg:F2}");
            Console.WriteLine($"Grade: {student.Grade}");
            Console.WriteLine($"Pass: {student.IsPassed}");
            Console.WriteLine($"Fee: {student.Fee:C}");
        }

        public static void ShowAllStudents(System.Collections.Generic.List<Student> students)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students available.");
                return;
            }

            foreach (var student in students)
            {
                ShowStudentInfo(student);
            }
        }
    }
}
