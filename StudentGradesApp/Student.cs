using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace StudentGradesApp
{
    public class Student : IComparable<Student>
    {
        public string LastName { get; set; }
        public string Faculty { get; set; }
        public int Course { get; set; }
        public string Group { get; set; }
        public List<int> Grades { get; set; }
        public string GradesString
        {
            get
            {
                return Grades == null ? "" : string.Join(", ", Grades);
            }
        }

        public Student()
        {
            Grades = new List<int>();
        }

        public Student(string lastName, string faculty, int course, string group, List<int> grades)
        {
            LastName = lastName;
            Faculty = faculty;
            Course = course;
            Group = group;
            Grades = grades ?? new List<int>();
        }

        public int CompareTo(Student other)
        {
            if (other == null) return 1;

            int byCourse = Course.CompareTo(other.Course);
            if (byCourse != 0)
                return byCourse;

            return string.Compare(LastName, other.LastName, StringComparison.OrdinalIgnoreCase);
        }

        public bool HasFail()
        {
            if (Grades == null) return false;
            return Grades.Contains(2);
        }

        public bool Validate()
        {
            if (string.IsNullOrWhiteSpace(LastName)) return false;
            if (string.IsNullOrWhiteSpace(Faculty)) return false;
            if (string.IsNullOrWhiteSpace(Group)) return false;
            if (Course < 1 || Course > 6) return false;

            if (Grades == null || Grades.Count != 5) return false;

            foreach (int g in Grades)
            {
                if (g < 1 || g > 5) return false;
            }

            return true;
        }

        public override string ToString()
        {
            return LastName + " (" + Faculty + ", " + Course + " курс, " + Group + ")";
        }
    }
}
