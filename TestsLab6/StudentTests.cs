using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentGradesApp;
using System.Collections.Generic;

namespace StudentGradesApp.Tests
{
    [TestClass]
    public class StudentTests
    {
        [TestMethod]
        public void Validate_ValidStudent_ReturnsTrue()
        {
            var s = new Student("Іваненко", "ФІТ", 2, "КН-31", new List<int> { 5, 4, 3, 5, 5 });
            Assert.IsTrue(s.Validate());
        }

        [TestMethod]
        public void Validate_EmptyLastName_ReturnsFalse()
        {
            var s = new Student("", "ФІТ", 2, "КН-31", new List<int> { 5, 4, 3 });
            Assert.IsFalse(s.Validate());
        }

        [TestMethod]
        public void Validate_EmptyFaculty_ReturnsFalse()
        {
            var s = new Student("Іваненко", "", 2, "КН-31", new List<int> { 5, 4, 3 });
            Assert.IsFalse(s.Validate());
        }

        [TestMethod]
        public void Validate_EmptyGroup_ReturnsFalse()
        {
            var s = new Student("Іваненко", "ФІТ", 2, "", new List<int> { 5, 4, 3 });
            Assert.IsFalse(s.Validate());
        }

        [TestMethod]
        public void Validate_CourseTooLow_ReturnsFalse()
        {
            var s = new Student("Іваненко", "ФІТ", 0, "КН-31", new List<int> { 5, 4, 3 });
            Assert.IsFalse(s.Validate());
        }

        [TestMethod]
        public void Validate_CourseTooHigh_ReturnsFalse()
        {
            var s = new Student("Іваненко", "ФІТ", 10, "КН-31", new List<int> { 5, 4, 3 });
            Assert.IsFalse(s.Validate());
        }

        [TestMethod]
        public void Validate_InvalidGrade_ReturnsFalse()
        {
            var s = new Student("Іваненко", "ФІТ", 2, "КН-31", new List<int> { 5, 6, 3 });
            Assert.IsFalse(s.Validate());
        }

        [TestMethod]
        public void HasFail_ContainsTwo_ReturnsTrue()
        {
            var s = new Student("Іваненко", "ФІТ", 2, "КН-31", new List<int> { 5, 2, 3, 5, 5 });
            Assert.IsTrue(s.HasFail());
        }

        [TestMethod]
        public void HasFail_NoTwo_ReturnsFalse()
        {
            var s = new Student("Іваненко", "ФІТ", 2, "КН-31", new List<int> { 5, 4, 3, 5, 5 });
            Assert.IsFalse(s.HasFail());
        }

        [TestMethod]
        public void CompareTo_ByCourse_LowerCourseFirst()
        {
            var s1 = new Student("Петров", "ФІТ", 2, "КН-31", new List<int>());
            var s2 = new Student("Сидоренко", "ФІТ", 3, "КН-31", new List<int>());
            var result = s1.CompareTo(s2);
            Assert.IsTrue(result < 0);
        }

        [TestMethod]
        public void CompareTo_SameCourse_ByLastName()
        {
            var s1 = new Student("Андрійчук", "ФІТ", 2, "КН-31", new List<int>());
            var s2 = new Student("Петров", "ФІТ", 2, "КН-31", new List<int>());
            var result = s1.CompareTo(s2);
            Assert.IsTrue(result < 0);
        }

        [TestMethod]
        public void CompareTo_SameCourseAndLastName_IgnoresCase()
        {
            var s1 = new Student("петров", "ФІТ", 2, "КН-31", new List<int>());
            var s2 = new Student("ПЕТРОВ", "ФІТ", 2, "КН-31", new List<int>());
            var result = s1.CompareTo(s2);
            Assert.AreEqual(0, result);
        }
    }
}
