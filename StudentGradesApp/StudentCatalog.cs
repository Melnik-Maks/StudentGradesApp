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
            _allStudents.Sort(new StudentCourseComparer());
            UpdateVisibleCollection(_allStudents);
        }

        public void FilterWithFails()
        {
            List<Student> filtered = _allStudents
                .Where(s => s.HasFail())
                .OrderBy(s => s.Course)
                .ThenBy(s => s.LastName)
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
    }
}
