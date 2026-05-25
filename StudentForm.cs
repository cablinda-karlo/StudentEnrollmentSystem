using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using StudentEnrollmentSystem.Database;

namespace StudentEnrollmentSystem
{
    public partial class StudentForm : Form
    {
        DBConnection db = new DBConnection();
        int selectedStudentID = 0;
        public StudentForm()
        {
            InitializeComponent();
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            cbGender.Items.Add("Male");
            cbGender.Items.Add("Female");

            cbYear.Items.Add("1");
            cbYear.Items.Add("2");
            cbYear.Items.Add("3");
            cbYear.Items.Add("4");

            LoadCourses();
            LoadStudents();
        }

        private void LoadCourses()
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                conn.Open();

                string query = "SELECT * FROM courses";

                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cbCourse.DataSource = dt;
                cbCourse.DisplayMember = "crs_name";
                cbCourse.ValueMember = "crs_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void LoadStudents()
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                conn.Open();

                string query =
                "SELECT students.std_id, students.std_number, " +
                "students.std_firstname, students.std_lastname, " +
                "students.std_gender, students.std_contact, " +
                "courses.crs_name, students.std_year " +
                "FROM students " +
                "INNER JOIN courses ON students.std_course = courses.crs_id";

                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvStudents.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                conn.Open();

                string query =
                "INSERT INTO students " +
                "(std_number, std_firstname, std_lastname, " +
                "std_gender, std_address, std_contact, " +
                "std_course, std_year) " +
                "VALUES " +
                "(@number, @fname, @lname, @gender, " +
                "@address, @contact, @course, @year)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@number", txtStudentNo.Text);
                cmd.Parameters.AddWithValue("@fname", txtFirstname.Text);
                cmd.Parameters.AddWithValue("@lname", txtLastname.Text);
                cmd.Parameters.AddWithValue("@gender", cbGender.Text);
                cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@contact", txtContact.Text);
                cmd.Parameters.AddWithValue("@course", cbCourse.SelectedValue);
                cmd.Parameters.AddWithValue("@year", cbYear.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Student Added Successfully!");

                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void ClearFields()
        {
            txtStudentNo.Clear();
            txtFirstname.Clear();
            txtLastname.Clear();
            txtAddress.Clear();
            txtContact.Clear();

            cbGender.SelectedIndex = -1;
            cbCourse.SelectedIndex = -1;
            cbYear.SelectedIndex = -1;
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

                selectedStudentID = Convert.ToInt32(row.Cells["std_id"].Value);

                txtStudentNo.Text = row.Cells["std_number"].Value.ToString();
                txtFirstname.Text = row.Cells["std_firstname"].Value.ToString();
                txtLastname.Text = row.Cells["std_lastname"].Value.ToString();
                cbGender.Text = row.Cells["std_gender"].Value.ToString();
                txtContact.Text = row.Cells["std_contact"].Value.ToString();

                cbCourse.Text = row.Cells["crs_name"].Value.ToString();
                cbYear.Text = row.Cells["std_year"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                conn.Open();

                string query =
                "UPDATE students SET " +
                "std_number=@number, " +
                "std_firstname=@fname, " +
                "std_lastname=@lname, " +
                "std_gender=@gender, " +
                "std_address=@address, " +
                "std_contact=@contact, " +
                "std_course=@course, " +
                "std_year=@year " +
                "WHERE std_id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", selectedStudentID);
                cmd.Parameters.AddWithValue("@number", txtStudentNo.Text);
                cmd.Parameters.AddWithValue("@fname", txtFirstname.Text);
                cmd.Parameters.AddWithValue("@lname", txtLastname.Text);
                cmd.Parameters.AddWithValue("@gender", cbGender.Text);
                cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@contact", txtContact.Text);
                cmd.Parameters.AddWithValue("@course", cbCourse.SelectedValue);
                cmd.Parameters.AddWithValue("@year", cbYear.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Student Updated Successfully!");

                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this student?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    conn.Open();

                    string query = "DELETE FROM students WHERE std_id=@id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", selectedStudentID);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Student Deleted Successfully!");

                    LoadStudents();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                conn.Open();

                string query =
                "SELECT students.std_id, students.std_number, " +
                "students.std_firstname, students.std_lastname, " +
                "students.std_gender, students.std_contact, " +
                "courses.crs_name, students.std_year " +
                "FROM students " +
                "INNER JOIN courses ON students.std_course = courses.crs_id " +
                "WHERE students.std_firstname LIKE @search " +
                "OR students.std_lastname LIKE @search " +
                "OR students.std_number LIKE @search";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvStudents.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
