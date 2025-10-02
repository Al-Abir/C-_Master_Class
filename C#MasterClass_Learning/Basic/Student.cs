using System;

namespace C_MasterClass_Learning.Basic
{
    public class Student
    {
        public string Name;
        public int Age;
        public double[] Marks;
        public bool IsPassed;
        public char Grade;
        public decimal Fee;

        public const int PASS_MARK = 40;
        public static readonly string InstituteName = "ABC Institute .....";

        private static int nextId = 1;
        public int Id { get; private set; }

        public Student(string name, int age, int subjectCount, decimal fee)
        {
            Name = name;
            Age = age;
            Marks = new double[subjectCount];
            Fee = fee;

            Id = nextId;
            nextId = nextId << 1;
        }
    }
}
