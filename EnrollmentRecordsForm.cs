using MySql.Data.MySqlClient;
using StudentEnrollmentSystem.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace StudentEnrollmentSystem
{
    public partial class EnrollmentRecordsForm : Form
    {
        DBConnection db = new DBConnection();
        int selectedEnrollmentID = 0;
        public EnrollmentRecordsForm()
        {
            InitializeComponent();
        }

        private void EnrollmentRecordsForm_Load(object sender, EventArgs e)
        {
            cbSemester.Items.Add("1st Semester");
            cbSemester.Items.Add("2nd Semester");

            LoadEnrollments();
        }

        private void LoadEnrollments()
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                conn.Open();

                string query =
                    "SELECT enrollments.enr_id, " +
                    "students.std_number, " +
                    "CONCAT(students.std_firstname, ' ', students.std_lastname) AS fullname, " +
                    "enrollments.enr_schoolyear, " +
                    "enrollments.enr_semester, " +
                    "enrollments.enr_date " +
                    "FROM enrollments " +
                    "INNER JOIN students ON enrollments.std_id = students.std_id";

                MySqlDataAdapter da =
                    new MySqlDataAdapter(query, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvEnrollments.DataSource = dt;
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

        private void dgvEnrollments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgvEnrollments.Rows[e.RowIndex];

                selectedEnrollmentID =
                    Convert.ToInt32(row.Cells["enr_id"].Value);

                txtSchoolYear.Text =
                    row.Cells["enr_schoolyear"].Value.ToString();

                cbSemester.Text =
                    row.Cells["enr_semester"].Value.ToString();

                LoadEnrollmentSubjects(selectedEnrollmentID);
            }
        }

        private void LoadEnrollmentSubjects(int enrollmentID)
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                conn.Open();

                string query =
                    "SELECT subjects.sub_code, " +
                    "subjects.sub_name, " +
                    "subjects.sub_units " +
                    "FROM enrollment_subjects " +
                    "INNER JOIN subjects " +
                    "ON enrollment_subjects.sub_id = subjects.sub_id " +
                    "WHERE enrollment_subjects.enr_id = @id";

                MySqlCommand cmd =
                    new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", enrollmentID);

                MySqlDataAdapter da =
                    new MySqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvSubjects.DataSource = dt;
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
                    "SELECT enrollments.enr_id, " +
                    "students.std_number, " +
                    "CONCAT(students.std_firstname, ' ', students.std_lastname) AS fullname, " +
                    "enrollments.enr_schoolyear, " +
                    "enrollments.enr_semester, " +
                    "enrollments.enr_date " +
                    "FROM enrollments " +
                    "INNER JOIN students ON enrollments.std_id = students.std_id " +
                    "WHERE students.std_firstname LIKE @search " +
                    "OR students.std_lastname LIKE @search " +
                    "OR students.std_number LIKE @search";

                MySqlCommand cmd =
                    new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@search",
                    "%" + txtSearch.Text + "%");

                MySqlDataAdapter da =
                    new MySqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvEnrollments.DataSource = dt;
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
                    "Delete this enrollment record?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    conn.Open();

                    // DELETE SUBJECTS FIRST
                    string deleteSubjects =
                        "DELETE FROM enrollment_subjects " +
                        "WHERE enr_id=@id";

                    MySqlCommand cmdSubjects =
                        new MySqlCommand(deleteSubjects, conn);

                    cmdSubjects.Parameters.AddWithValue("@id",
                        selectedEnrollmentID);

                    cmdSubjects.ExecuteNonQuery();

                    // DELETE ENROLLMENT
                    string deleteEnrollment =
                        "DELETE FROM enrollments " +
                        "WHERE enr_id=@id";

                    MySqlCommand cmdEnrollment =
                        new MySqlCommand(deleteEnrollment, conn);

                    cmdEnrollment.Parameters.AddWithValue("@id",
                        selectedEnrollmentID);

                    cmdEnrollment.ExecuteNonQuery();

                    MessageBox.Show(
                        "Enrollment Deleted Successfully!"
                    );

                    LoadEnrollments();

                    dgvSubjects.DataSource = null;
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

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                conn.Open();

                string query =
                    "UPDATE enrollments SET " +
                    "enr_schoolyear=@sy, " +
                    "enr_semester=@semester " +
                    "WHERE enr_id=@id";

                MySqlCommand cmd =
                    new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id",
                    selectedEnrollmentID);

                cmd.Parameters.AddWithValue("@sy",
                    txtSchoolYear.Text);

                cmd.Parameters.AddWithValue("@semester",
                    cbSemester.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Enrollment Updated Successfully!"
                );

                LoadEnrollments();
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
