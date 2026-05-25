namespace StudentEnrollmentSystem
{
    partial class EnrollmentRecordsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtSearch = new TextBox();
            dgvEnrollments = new DataGridView();
            dgvSubjects = new DataGridView();
            btnDelete = new Button();
            txtSchoolYear = new TextBox();
            cbSemester = new ComboBox();
            btnUpdate = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEnrollments).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSubjects).BeginInit();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(30, 23);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "search...";
            txtSearch.Size = new Size(100, 23);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvEnrollments
            // 
            dgvEnrollments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEnrollments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEnrollments.Location = new Point(26, 79);
            dgvEnrollments.Name = "dgvEnrollments";
            dgvEnrollments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEnrollments.Size = new Size(732, 162);
            dgvEnrollments.TabIndex = 1;
            dgvEnrollments.CellClick += dgvEnrollments_CellClick;
            // 
            // dgvSubjects
            // 
            dgvSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSubjects.Location = new Point(30, 291);
            dgvSubjects.Name = "dgvSubjects";
            dgvSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSubjects.Size = new Size(732, 109);
            dgvSubjects.TabIndex = 2;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(145, 23);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtSchoolYear
            // 
            txtSchoolYear.Location = new Point(239, 24);
            txtSchoolYear.Name = "txtSchoolYear";
            txtSchoolYear.PlaceholderText = "School Year";
            txtSchoolYear.Size = new Size(100, 23);
            txtSchoolYear.TabIndex = 4;
            // 
            // cbSemester
            // 
            cbSemester.FormattingEnabled = true;
            cbSemester.Location = new Point(345, 24);
            cbSemester.Name = "cbSemester";
            cbSemester.Size = new Size(121, 23);
            cbSemester.TabIndex = 5;
            cbSemester.Text = "semester";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(482, 22);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // EnrollmentRecordsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnUpdate);
            Controls.Add(cbSemester);
            Controls.Add(txtSchoolYear);
            Controls.Add(btnDelete);
            Controls.Add(dgvSubjects);
            Controls.Add(dgvEnrollments);
            Controls.Add(txtSearch);
            Name = "EnrollmentRecordsForm";
            Text = "EnrollmentRecordsForm";
            Load += EnrollmentRecordsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEnrollments).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSubjects).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearch;
        private DataGridView dgvEnrollments;
        private DataGridView dgvSubjects;
        private Button btnDelete;
        private TextBox txtSchoolYear;
        private ComboBox cbSemester;
        private Button btnUpdate;
    }
}