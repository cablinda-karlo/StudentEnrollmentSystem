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
    public partial class SubjectForm : Form
    {
        DBConnection db = new DBConnection();
        int selectedSubjectID = 0;
        public SubjectForm()
        {
            InitializeComponent();
        }

        private void SubjectForm_Load(object sender, EventArgs e)
        {
            LoadSubjects();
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                conn.Open();

                string query =
                "INSERT INTO subjects " +
                "(sub_code, sub_name, sub_units) " +
                "VALUES(@code, @name, @units)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@code",
                    txtSubjectCode.Text);

                cmd.Parameters.AddWithValue("@name",
                    txtSubjectName.Text);

                cmd.Parameters.AddWithValue("@units",
                    nudUnits.Value);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Subject Added Successfully!");

                LoadSubjects();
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
            txtSubjectCode.Clear();
            txtSubjectName.Clear();
            nudUnits.Value = 1;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgvSubjects.Rows[e.RowIndex];

                selectedSubjectID =
                    Convert.ToInt32(row.Cells["sub_id"].Value);

                txtSubjectCode.Text =
                    row.Cells["sub_code"].Value.ToString();

                txtSubjectName.Text =
                    row.Cells["sub_name"].Value.ToString();

                nudUnits.Value =
                    Convert.ToDecimal(row.Cells["sub_units"].Value);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = db.GetConnection();

            try
            {
                conn.Open();

                string query =
                "UPDATE subjects SET " +
                "sub_code=@code, " +
                "sub_name=@name, " +
                "sub_units=@units " +
                "WHERE sub_id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id",
                    selectedSubjectID);

                cmd.Parameters.AddWithValue("@code",
                    txtSubjectCode.Text);

                cmd.Parameters.AddWithValue("@name",
                    txtSubjectName.Text);

                cmd.Parameters.AddWithValue("@units",
                    nudUnits.Value);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Subject Updated Successfully!");

                LoadSubjects();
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
                    "Delete this subject?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    conn.Open();

                    string query =
                    "DELETE FROM subjects WHERE sub_id=@id";

                    MySqlCommand cmd =
                        new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id",
                        selectedSubjectID);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Subject Deleted Successfully!");

                    LoadSubjects();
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
                "SELECT * FROM subjects " +
                "WHERE sub_code LIKE @search " +
                "OR sub_name LIKE @search";

                MySqlCommand cmd =
                    new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@search",
                    "%" + txtSearch.Text + "%");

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

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
