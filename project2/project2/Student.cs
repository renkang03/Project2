using System;
using System.Linq;

namespace StudentGradeManager
{
    public class Student : Person
    {
        public string StudentID { get; set; }
        private double[] Grades;  // Encapsulation

        public Student(string name, int age, string id, double[] grades)
            : base(name, age)
        {
            StudentID = id;
            Grades = grades;
        }

        public double CalculateAverage()
        {
            if (Grades.Length == 0) return 0;
            return Grades.Average();
        }

        public string GetLetterGrade()
        {
            double avg = CalculateAverage();
            if (avg >= 90) return "A";
            else if (avg >= 80) return "B";
            else if (avg >= 70) return "C";
            else if (avg >= 60) return "D";
            else return "F";
        }

        public override string GetRole()
        {
            return "Student";  // Polymorphism example
        }
    }
}
