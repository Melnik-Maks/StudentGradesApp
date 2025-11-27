using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentGradesApp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace StudentGradesApp.Tests
{
    [TestClass]
    public class StudentCatalogTests
    {
        private string _filePath;

        [TestInitialize]
        public void Init()
        {
            _filePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".json");
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (File.Exists(_filePath))
            {
                File.Delete(_filePath);
            }
        }

        private StudentCatalog CreateCatalog()
        {
            IFileSaver saver = new JsonFileWriter();
            IFileLoader loader = new JsonFileReader();
            return new StudentCatalog(saver, loader, _filePath);
        }

        [TestMethod]
        public void AddStudent_Valid_AddsToVisible()
        {
            var catalog = CreateCatalog();
            var student = new Student("Петров", "ФІТ", 2, "КН-31", new List<int> { 5, 4, 3, 5, 5 });

            catalog.AddStudent(student);

            Assert.AreEqual(1, catalog.VisibleStudents.Count);
            Assert.AreEqual("Петров", catalog.VisibleStudents[0].LastName);
        }

        [TestMethod]
        public void AddStudent_Invalid_NotAdded()
        {
            var catalog = CreateCatalog();
            var student = new Student("", "ФІТ", 2, "КН-31", new List<int> { 5, 4, 3 });

            catalog.AddStudent(student);

            Assert.AreEqual(0, catalog.VisibleStudents.Count);
        }

        [TestMethod]
        public void DeleteStudent_RemovesFromVisible()
        {
            var catalog = CreateCatalog();
            var student = new Student("Петров", "ФІТ", 2, "КН-31", new List<int> { 5, 4, 3, 2, 5});

            catalog.AddStudent(student);
            Assert.AreEqual(1, catalog.VisibleStudents.Count);

            catalog.DeleteStudent(student);

            Assert.AreEqual(0, catalog.VisibleStudents.Count);
        }

        [TestMethod]
        public void SortByCourse_SortsVisibleStudents()
        {
            var catalog = CreateCatalog();
            var s1 = new Student("Петров", "ФІТ", 3, "КН-31", new List<int> { 5, 5, 5, 5, 5 });
            var s2 = new Student("Андрійчук", "ФІТ", 1, "КН-31", new List<int> { 5, 5, 5, 5, 5 });
            var s3 = new Student("Бондар", "ФІТ", 2, "КН-31", new List<int> { 5, 5, 5, 5, 5 });

            catalog.AddStudent(s1);
            catalog.AddStudent(s2);
            catalog.AddStudent(s3);

            catalog.SortByCourse();

            Assert.AreEqual(3, catalog.VisibleStudents.Count);
            Assert.AreEqual("Андрійчук", catalog.VisibleStudents[0].LastName);
            Assert.AreEqual("Бондар", catalog.VisibleStudents[1].LastName);
            Assert.AreEqual("Петров", catalog.VisibleStudents[2].LastName);
        }

        [TestMethod]
        public void FilterWithFails_LeavesOnlyWithFail()
        {
            var catalog = CreateCatalog();
            var s1 = new Student("Петров", "ФІТ", 3, "КН-31", new List<int> { 5, 4, 3, 4, 5 });
            var s2 = new Student("Сидоренко", "ФІТ", 2, "КН-31", new List<int> { 2, 3, 5, 5, 4 });
            var s3 = new Student("Андрійчук", "ФІТ", 1, "КН-31", new List<int> { 2, 2, 5, 4, 3 });

            catalog.AddStudent(s1);
            catalog.AddStudent(s2);
            catalog.AddStudent(s3);

            catalog.FilterWithFails();

            Assert.AreEqual(2, catalog.VisibleStudents.Count);
            Assert.AreEqual("Андрійчук", catalog.VisibleStudents[0].LastName);
            Assert.AreEqual("Сидоренко", catalog.VisibleStudents[1].LastName);
        }

        [TestMethod]
        public void ResetFilter_RestoresAll()
        {
            var catalog = CreateCatalog();
            var s1 = new Student("Петров", "ФІТ", 3, "КН-31", new List<int> { 5, 4, 3, 5, 3 });
            var s2 = new Student("Сидоренко", "ФІТ", 2, "КН-31", new List<int> { 2, 3, 5, 4, 3 });

            catalog.AddStudent(s1);
            catalog.AddStudent(s2);

            catalog.FilterWithFails();
            Assert.AreEqual(1, catalog.VisibleStudents.Count);

            catalog.ResetFilter();

            Assert.AreEqual(2, catalog.VisibleStudents.Count);
        }

        [TestMethod]
        public async Task SaveAsync_CreatesFile()
        {
            var catalog = CreateCatalog();
            var s1 = new Student("Петров", "ФІТ", 3, "КН-31", new List<int> { 5 });
            var s2 = new Student("Сидоренко", "ФІТ", 2, "КН-31", new List<int> { 2 });

            catalog.AddStudent(s1);
            catalog.AddStudent(s2);

            await catalog.SaveAsync();

            Assert.IsTrue(File.Exists(_filePath));
            var text = await File.ReadAllTextAsync(_filePath);
            Assert.IsFalse(string.IsNullOrWhiteSpace(text));
        }

        [TestMethod]
        public async Task SaveAndLoadAsync_RestoresStudents()
        {
            var catalog = CreateCatalog();
            var s1 = new Student("Петров", "ФІТ", 3, "КН-31", new List<int> { 5, 4, 3, 5, 5 });
            var s2 = new Student("Сидоренко", "ФІТ", 2, "КН-31", new List<int> { 2, 3, 5, 4, 5 });

            catalog.AddStudent(s1);
            catalog.AddStudent(s2);

            await catalog.SaveAsync();

            var catalog2 = CreateCatalog();
            await catalog2.LoadAsync();

            Assert.AreEqual(2, catalog2.VisibleStudents.Count);
            Assert.AreEqual("Петров", catalog2.VisibleStudents[0].LastName);
            Assert.AreEqual("Сидоренко", catalog2.VisibleStudents[1].LastName);
        }

        [TestMethod]
        public async Task LoadAsync_EmptyArray_MakesEmptyVisible()
        {
            await File.WriteAllTextAsync(_filePath, "[]");

            var catalog = CreateCatalog();
            await catalog.LoadAsync();

            Assert.AreEqual(0, catalog.VisibleStudents.Count);
        }
    }
}
