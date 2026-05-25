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
    public partial class CourseForm : Form
    {
        DBConnection db = new DBConnection();
        int selectedCourseID = 0;
        public CourseForm()
        {
            InitializeComponent();
        }

        private void CourseForm_Load(object sender, EventArgs e)
        {
            LoadCourses();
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

                dgvCourses.DataSource = dt;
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
                "INSERT INTO courses(crs_code, crs_name) " +
                "VALUES(@code, @name)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@code", txtCourseCode.Text);
                cmd.Parameters.AddWithValue("@name", txtCourseName.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Course Added Successfully!");

                LoadCourses();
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
            txtCourseCode.Clear();
            txtCourseName.Clear();
        }

        private void dgvCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCourses.Rows[e.RowIndex];

                selectedCourseID = Convert.ToInt32(row.Cells["crs_id"].Value);

                txtCourseCode.Text = row.Cells["crs_code"].Value.ToString();
                txtCourseName.Text = row.Cells["crs_name"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                conn.Open();

                string query =
                "UPDATE courses SET " +
                "crs_code=@code, " +
                "crs_name=@name " +
                "WHERE crs_id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", selectedCourseID);
                cmd.Parameters.AddWithValue("@code", txtCourseCode.Text);
                cmd.Parameters.AddWithValue("@name", txtCourseName.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Course Updated Successfully!");

                LoadCourses();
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
                    "Delete this course?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    conn.Open();

                    string query =
                    "DELETE FROM courses WHERE crs_id=@id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", selectedCourseID);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Course Deleted Successfully!");

                    LoadCourses();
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

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                conn.Open();

                string query =
                "SELECT * FROM courses " +
                "WHERE crs_code LIKE @search " +
                "OR crs_name LIKE @search";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@search",
                    "%" + txtSearch.Text + "%");

                MySqlDataAdapter da =
                    new MySqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvCourses.DataSource = dt;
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
    }

}
