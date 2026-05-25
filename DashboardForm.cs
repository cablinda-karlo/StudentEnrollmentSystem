using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace StudentEnrollmentSystem
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentForm frm = new StudentForm();
            frm.ShowDialog();
        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            CourseForm frm = new CourseForm();
            frm.ShowDialog();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            SubjectForm frm = new SubjectForm();
            frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            EnrollmentForm frm = new EnrollmentForm();
            frm.ShowDialog();
        }

        private void btnEnrollmentRecords_Click(object sender, EventArgs e)
        {
            EnrollmentRecordsForm frm =
       new EnrollmentRecordsForm();

            frm.ShowDialog();
        }
    }
}
