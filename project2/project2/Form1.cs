using System;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace StudentGradeManager
{
    public partial class Form1 : Form
    {
        private StudentManager manager = new StudentManager();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text;
                int age = int.Parse(txtAge.Text);
                string id = txtID.Text;

                double[] grades = Array.ConvertAll(txtGrades.Text.Split(','), double.Parse);

                Student s = new Student(name, age, id, grades);
                manager.AddStudent(s);

                UpdateGrid();
                ClearInputs();
            }
            catch
            {
                MessageBox.Show("Please check your input values.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            string id = txtID.Text;
            manager.RemoveStudent(id);
            UpdateGrid();
            ClearInputs();
        }

        private void UpdateGrid()
        {
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = manager.GetAllStudents()
                .Select(st => new
                {
                    st.StudentID,
                    st.Name,
                    st.Age,
                    Average = st.CalculateAverage().ToString("F2"),
                    LetterGrade = st.GetLetterGrade()
                }).ToList();
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtAge.Clear();
            txtID.Clear();
            txtGrades.Clear();
        }

        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       
    }
}
