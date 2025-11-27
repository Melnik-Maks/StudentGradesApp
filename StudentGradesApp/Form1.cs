using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentGradesApp;
using System.IO;

namespace StudentGradesApp
{
    public partial class Form1 : Form
    {
        private readonly StudentCatalog _catalog;

        public Form1()
        {
            InitializeComponent();

            var saver = new JsonFileWriter();
            var loader = new JsonFileReader();
            string filePath = Path.Combine(AppContext.BaseDirectory, "students.json");

            _catalog = new StudentCatalog(saver, loader, filePath);

            dataGridViewStudents.AutoGenerateColumns = true;
            DataGridViewTextBoxColumn lastNameColumn = new DataGridViewTextBoxColumn();
            lastNameColumn.DataPropertyName = "LastName";
            lastNameColumn.HeaderText = "Прізвище";
            dataGridViewStudents.Columns.Add(lastNameColumn);

            DataGridViewTextBoxColumn facultyColumn = new DataGridViewTextBoxColumn();
            facultyColumn.DataPropertyName = "Faculty";
            facultyColumn.HeaderText = "Факультет";
            dataGridViewStudents.Columns.Add(facultyColumn);

            DataGridViewTextBoxColumn courseColumn = new DataGridViewTextBoxColumn();
            courseColumn.DataPropertyName = "Course";
            courseColumn.HeaderText = "Курс";
            dataGridViewStudents.Columns.Add(courseColumn);

            DataGridViewTextBoxColumn groupColumn = new DataGridViewTextBoxColumn();
            groupColumn.DataPropertyName = "Group";
            groupColumn.HeaderText = "Група";
            dataGridViewStudents.Columns.Add(groupColumn);

            DataGridViewTextBoxColumn gradesColumn = new DataGridViewTextBoxColumn();
            gradesColumn.DataPropertyName = "GradesString";
            gradesColumn.HeaderText = "Оцінки";
            dataGridViewStudents.Columns.Add(gradesColumn);
            dataGridViewStudents.DataSource = _catalog.VisibleStudents;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string lastName = textBoxLastName.Text.Trim();
                string faculty = textBoxFaculty.Text.Trim();
                string group = textBoxGroup.Text.Trim();

                int course = int.Parse(textBoxCourse.Text);

                List<int> grades = new List<int>
                {
                    int.Parse(textBoxGrade1.Text),
                    int.Parse(textBoxGrade2.Text),
                    int.Parse(textBoxGrade3.Text),
                    int.Parse(textBoxGrade4.Text),
                    int.Parse(textBoxGrade5.Text)
                };

                Student student = new Student(lastName, faculty, course, group, grades);

                if (!student.Validate())
                {
                    MessageBox.Show("Дані студента некоректні", "Помилка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _catalog.AddStudent(student);
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка введення: " + ex.Message);
            }
        }

        private void ClearInput()
        {
            textBoxLastName.Clear();
            textBoxFaculty.Clear();
            textBoxGroup.Clear();
            textBoxCourse.Clear();
            textBoxGrade1.Clear();
            textBoxGrade2.Clear();
            textBoxGrade3.Clear();
            textBoxGrade4.Clear();
            textBoxGrade5.Clear();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewStudents.CurrentRow == null) return;

            Student student = dataGridViewStudents.CurrentRow.DataBoundItem as Student;
            if (student != null)
            {
                _catalog.DeleteStudent(student);
            }
        }

        private void buttonSortCourse_Click(object sender, EventArgs e)
        {
            _catalog.SortByCourse();
        }

        private void buttonFilterFails_Click(object sender, EventArgs e)
        {
            _catalog.FilterWithFails();
        }

        private void buttonResetFilter_Click(object sender, EventArgs e)
        {
            _catalog.ResetFilter();
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            await _catalog.SaveAsync();
            MessageBox.Show("Дані збережено");
        }

        private async void buttonLoad_Click(object sender, EventArgs e)
        {
            await _catalog.LoadAsync();
            MessageBox.Show("Дані завантажено");
        }
    }
}
