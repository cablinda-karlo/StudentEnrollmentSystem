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
    public partial class EnrollmentForm : Form
    {
        DBConnection db = new DBConnection();
        DataTable enrollmentTable = new DataTable();
        public EnrollmentForm()
        {
            InitializeComponent();
        }

        private void EnrollmentForm_Load(object sender, EventArgs e)
        {
            cbSemester.Items.Add("1st Semester");
            cbSemester.Items.Add("2nd Semester");

            LoadStudents();
            LoadSubjects();

            SetupEnrollmentTable();
        }

        private void LoadStudents()
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                conn.Open();

                string query =
                    "SELECT std_id, CONCAT(std_firstname, ' ', std_lastname) AS fullname " +
                    "FROM students";

                MySqlDataAdapter da =
                    new MySqlDataAdapter(query, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cbStudent.DataSource = dt;
                cbStudent.DisplayMember = "fullname";
                cbStudent.ValueMember = "std_id";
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

        private void LoadSubjects()
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                conn.Open();

                string query = "SELECT * FROM subjects";

                MySqlDataAdapter da =
                    new MySqlDataAdapter(query, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                cbSubjects.DataSource = dt;
                cbSubjects.DisplayMember = "sub_name";
                cbSubjects.ValueMember = "sub_id";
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

        private void SetupEnrollmentTable()
        {
            enrollmentTable.Columns.Add("SubjectID");
            enrollmentTable.Columns.Add("SubjectCode");
            enrollmentTable.Columns.Add("SubjectName");
            enrollmentTable.Columns.Add("Units");

            dgvEnrollmentSubjects.DataSource = enrollmentTable;
        }

        private void btnAddSubject_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                conn.Open();

                string query =
                    "SELECT * FROM subjects WHERE sub_id=@id";

                MySqlCommand cmd =
                    new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id",
                    cbSubjects.SelectedValue);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    enrollmentTable.Rows.Add(
                        reader["sub_id"].ToString(),
                        reader["sub_code"].ToString(),
                        reader["sub_name"].ToString(),
                        reader["sub_units"].ToString()
                    );

                    ComputeTotalUnits();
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

        private void ComputeTotalUnits()
        {
            int total = 0;

            foreach (DataRow row in enrollmentTable.Rows)
            {
                total += Convert.ToInt32(row["Units"]);
            }

            lblTotalUnits.Text = total.ToString();
        }

        private void btnRemoveSubject_Click(object sender, EventArgs e)
        {
            if (dgvEnrollmentSubjects.SelectedRows.Count > 0)
            {
                dgvEnrollmentSubjects.Rows.RemoveAt(
                    dgvEnrollmentSubjects.SelectedRows[0].Index
                );

                ComputeTotalUnits();
            }
        }

        private void btnSaveEnrollment_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                conn.Open();

                string enrollmentQuery =
                    "INSERT INTO enrollments " +
                    "(std_id, enr_schoolyear, enr_semester, enr_date) " +
                    "VALUES (@student, @sy, @semester, @date)";

                MySqlCommand enrollmentCmd =
                    new MySqlCommand(enrollmentQuery, conn);

                enrollmentCmd.Parameters.AddWithValue("@student",
                    cbStudent.SelectedValue);

                enrollmentCmd.Parameters.AddWithValue("@sy",
                    txtSchoolYear.Text);

                enrollmentCmd.Parameters.AddWithValue("@semester",
                    cbSemester.Text);

                enrollmentCmd.Parameters.AddWithValue("@date",
                    DateTime.Now);

                enrollmentCmd.ExecuteNonQuery();

                int enrollmentID =
                    Convert.ToInt32(enrollmentCmd.LastInsertedId);

                foreach (DataRow row in enrollmentTable.Rows)
                {
                    string subjectQuery =
                        "INSERT INTO enrollment_subjects " +
                        "(enr_id, sub_id) " +
                        "VALUES (@enrollment, @subject)";

                    MySqlCommand subjectCmd =
                        new MySqlCommand(subjectQuery, conn);

                    subjectCmd.Parameters.AddWithValue("@enrollment",
                        enrollmentID);

                    subjectCmd.Parameters.AddWithValue("@subject",
                        row["SubjectID"]);

                    subjectCmd.ExecuteNonQuery();
                }

                MessageBox.Show("Enrollment Saved Successfully!");

                enrollmentTable.Rows.Clear();

                ComputeTotalUnits();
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
