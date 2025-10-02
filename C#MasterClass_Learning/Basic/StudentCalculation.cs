using System;

namespace C_MasterClass_Learning.Basic
{
    public static class StudentCalculation
    {
        public static double CalculateAverage(Student student)
        {
            double total = 0;
            foreach (var mark in student.Marks)
                total += mark;
            return total / student.Marks.Length;
        }

        public static char GetGrade(double avg)
        {
            switch ((int)avg / 10)
            {
                case 10: case 9: return 'A';
                case 8: return 'B';
                case 7: return 'C';
                case 6: return 'D';
                default: return 'F';
            }
        }
    }
}
