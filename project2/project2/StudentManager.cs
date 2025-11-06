using System.Collections.Generic;
using System.Linq;

namespace StudentGradeManager
{
    public class StudentManager
    {
        private List<Student> students = new List<Student>();

        public void AddStudent(Student s)
        {
            students.Add(s);
        }

        public void RemoveStudent(string id)
        {
            students.RemoveAll(s => s.StudentID == id);
        }

        public List<Student> GetAllStudents()
        {
            return students.ToList();
        }
    }
}
