using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradesApp
{
    public class StudentCatalog
    {
        private readonly IFileSaver _fileSaver;
        private readonly IFileLoader _fileLoader;
        private readonly string _filePath;

        private List<Student> _allStudents;

        //колекція яку привязали до datagridview
        public BindingList<Student> VisibleStudents { get; private set; }

        public StudentCatalog(IFileSaver fileSaver, IFileLoader fileLoader, string filePath)
        {
            _fileSaver = fileSaver;
            _fileLoader = fileLoader;
            _filePath = filePath;

            _allStudents = new List<Student>();
            VisibleStudents = new BindingList<Student>();
        }

        public void AddStudent(Student student)
        {
            if (student != null && student.Validate())
            {
                _allStudents.Add(student);
                UpdateVisibleCollection(_allStudents);
            }
        }

        public void DeleteStudent(Student student)
        {
            if (student == null) return;

            _allStudents.Remove(student);
            UpdateVisibleCollection(_allStudents);
        }
        public void SortByCourse()
        {
            _allStudents = _allStudents
                .OrderBy(s => s.Course)
                .ThenBy(s => s.LastName, StringComparer.OrdinalIgnoreCase)
                .ToList();
            UpdateVisibleCollection(_allStudents);
        }

        public void FilterWithFails()
        {
            List<Student> filtered = _allStudents
                .Where(s => s.HasFail())
                .OrderBy(s => s.Course)
                .ThenBy(s => s.LastName, StringComparer.OrdinalIgnoreCase)
                .ToList();
            UpdateVisibleCollection(filtered);
        }

        public void ResetFilter()
        {
            UpdateVisibleCollection(_allStudents);
        }

        private void UpdateVisibleCollection(IEnumerable<Student> source)
        {
            VisibleStudents.RaiseListChangedEvents = false;
            VisibleStudents.Clear();

            foreach (Student s in source)
            {
                VisibleStudents.Add(s);
            }

            VisibleStudents.RaiseListChangedEvents = true;
            VisibleStudents.ResetBindings();
        }

        public async Task SaveAsync()
        {
            await _fileSaver.SaveAsync(_filePath, _allStudents);
        }

        public async Task LoadAsync()
        {
            List<Student> loaded = await _fileLoader.LoadAsync<Student>(_filePath);
            
            _allStudents = loaded ?? new List<Student>();
            UpdateVisibleCollection(_allStudents);
        }

        // повертає список прізвищ усіх студентів
        public List<string> GetLastNames()
        {
            return _allStudents
                .Select(s => s.LastName)
                .ToList();
        }


        //иповертає списки груп для заданого курсу
        public List<string> GetGroupsByCourse(int course)
        {
            return _allStudents
                .Where(s => s.Course == course)
                .Select(s => s.Group)
                .Distinct()
                .ToList();
        }

        //загальний середній бал по всіх студентах
        public double GetOverallAverageGrade()
        {
            var allGrades = _allStudents
                .Where(s => s.Grades != null && s.Grades.Count > 0)
                .SelectMany(s => s.Grades);

            if (!allGrades.Any())
                return 0;

            return allGrades.Average();
        }

        //середній бал по кожному курсу
        public Dictionary<int, double> GetAverageGradeByCourse()
        {
            return _allStudents
                .Where(s => s.Grades != null && s.Grades.Count > 0)
                .GroupBy(s => s.Course)
                .ToDictionary(
                    g => g.Key,
                    g => g.SelectMany(s => s.Grades).Average()
                );
        }

        //кількість студентів які мають хоча б одну 2
        public int CountStudentsWithFails()
        {
            return _allStudents.Count(s => s.HasFail());
        }
    }
}
