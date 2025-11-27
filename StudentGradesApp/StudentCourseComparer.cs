using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradesApp
{
    public class StudentCourseComparer : IComparer<Student>
    {
        public int Compare(Student x, Student y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            int byCourse = x.Course.CompareTo(y.Course);
            if (byCourse != 0) return byCourse;

            return string.Compare(x.LastName, y.LastName, StringComparison.OrdinalIgnoreCase);
        }
    }
}
