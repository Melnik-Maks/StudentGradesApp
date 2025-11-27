using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentGradesApp;
using System.Collections.Generic;

namespace StudentGradesApp.Tests
{
    [TestClass]
    public class StudentCatalogLinqTests
    {
        private StudentCatalog CreateCatalog()
        {
            return new StudentCatalog(null, null, "dummy.json");
        }

        private void FillSampleStudents(StudentCatalog catalog)
        {
            catalog.AddStudent(new Student("Петров", "ФІТ", 3, "КН-31", new List<int> { 5, 4, 3, 5, 5 }));
            catalog.AddStudent(new Student("Іваненко", "ФІТ", 2, "КН-32", new List<int> { 2, 3, 4, 5, 5 }));
            catalog.AddStudent(new Student("Сидоренко", "ФП", 2, "АНД-31", new List<int> { 2, 2, 3, 4, 5 }));
            catalog.AddStudent(new Student("Андрійчук", "ФКНУК", 1, "КН-31", new List<int> { 5, 5, 5, 4, 4 }));
        }

        [TestMethod]
        public void SortByCourse_UsesLinqOrder()
        {
            var catalog = CreateCatalog();
            FillSampleStudents(catalog);

            catalog.SortByCourse();

            Assert.AreEqual(4, catalog.VisibleStudents.Count);
            Assert.AreEqual(1, catalog.VisibleStudents[0].Course);
            Assert.AreEqual(2, catalog.VisibleStudents[1].Course);
            Assert.AreEqual(2, catalog.VisibleStudents[2].Course);
            Assert.AreEqual(3, catalog.VisibleStudents[3].Course);
        }

        [TestMethod]
        public void FilterWithFails_ShowsOnlyStudentsWithTwo()
        {
            var catalog = CreateCatalog();
            FillSampleStudents(catalog);

            catalog.FilterWithFails();

            Assert.AreEqual(2, catalog.VisibleStudents.Count);
            Assert.IsTrue(catalog.VisibleStudents[0].HasFail());
            Assert.IsTrue(catalog.VisibleStudents[1].HasFail());
        }

        [TestMethod]
        public void GetLastNames_ReturnsAllLastNames()
        {
            var catalog = CreateCatalog();
            FillSampleStudents(catalog);

            var lastNames = catalog.GetLastNames();

            CollectionAssert.AreEquivalent(
                new List<string> { "Петров", "Іваненко", "Сидоренко", "Андрійчук" },
                lastNames
            );
        }

        [TestMethod]
        public void GetGroupsByCourse_ReturnsDistinctGroups()
        {
            var catalog = CreateCatalog();
            FillSampleStudents(catalog);

            var groupsForCourse2 = catalog.GetGroupsByCourse(2);

            CollectionAssert.AreEquivalent(
                new List<string> { "КН-32", "АНД-31" },
                groupsForCourse2
            );
        }

        [TestMethod]
        public void GetOverallAverageGrade_CalculatesCorrectly()
        {
            var catalog = CreateCatalog();
            FillSampleStudents(catalog);

            double avg = catalog.GetOverallAverageGrade();

            Assert.IsTrue(avg > 0);
            Assert.IsTrue(avg <= 5);
        }

        [TestMethod]
        public void GetAverageGradeByCourse_ReturnsValuesForEachCourse()
        {
            var catalog = CreateCatalog();
            FillSampleStudents(catalog);

            var dict = catalog.GetAverageGradeByCourse();

            Assert.AreEqual(3, dict.Count);
            Assert.IsTrue(dict.ContainsKey(1));
            Assert.IsTrue(dict.ContainsKey(2));
            Assert.IsTrue(dict.ContainsKey(3));

            Assert.IsTrue(dict[1] > 0 && dict[1] <= 5);
            Assert.IsTrue(dict[2] > 0 && dict[2] <= 5);
            Assert.IsTrue(dict[3] > 0 && dict[3] <= 5);
        }

        [TestMethod]
        public void CountStudentsWithFails_ReturnsCorrectNumber()
        {
            var catalog = CreateCatalog();
            FillSampleStudents(catalog);

            int count = catalog.CountStudentsWithFails();

            Assert.AreEqual(2, count);
        }
    }
}
