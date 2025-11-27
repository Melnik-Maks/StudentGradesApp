using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentGradesApp;
using System.Collections.Generic;

namespace StudentGradesApp.Tests
{
    [TestClass]
    public class StudentCourseComparerTests
    {
        [TestMethod]
        public void Compare_LowerCourseComesFirst()
        {
            var comparer = new StudentCourseComparer();
            var s1 = new Student("Петров", "ФІТ", 2, "КН-31", new List<int>());
            var s2 = new Student("Іваненко", "ФІТ", 3, "КН-31", new List<int>());
            var result = comparer.Compare(s1, s2);
            Assert.IsTrue(result < 0);
        }

        [TestMethod]
        public void Compare_SameCourse_ByLastName()
        {
            var comparer = new StudentCourseComparer();
            var s1 = new Student("Андрійчук", "ФІТ", 2, "КН-31", new List<int>());
            var s2 = new Student("Петров", "ФІТ", 2, "КН-31", new List<int>());
            var result = comparer.Compare(s1, s2);
            Assert.IsTrue(result < 0);
        }

        [TestMethod]
        public void Compare_SameCourseAndLastName_IgnoresCase()
        {
            var comparer = new StudentCourseComparer();
            var s1 = new Student("петров", "ФІТ", 2, "КН-31", new List<int>());
            var s2 = new Student("ПЕТРОВ", "ФІТ", 2, "КН-31", new List<int>());
            var result = comparer.Compare(s1, s2);
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void Compare_NullXBeforeNotNull()
        {
            var comparer = new StudentCourseComparer();
            Student s1 = null;
            var s2 = new Student("Петров", "ФІТ", 2, "КН-31", new List<int>());
            var result = comparer.Compare(s1, s2);
            Assert.IsTrue(result < 0);
        }

        [TestMethod]
        public void Compare_NullYAfterNotNull()
        {
            var comparer = new StudentCourseComparer();
            var s1 = new Student("Петров", "ФІТ", 2, "КН-31", new List<int>());
            Student s2 = null;
            var result = comparer.Compare(s1, s2);
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public void Compare_BothNullEqual()
        {
            var comparer = new StudentCourseComparer();
            var result = comparer.Compare(null, null);
            Assert.AreEqual(0, result);
        }
    }
}
