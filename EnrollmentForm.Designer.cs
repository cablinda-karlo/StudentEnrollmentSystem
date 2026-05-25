namespace StudentEnrollmentSystem
{
    partial class EnrollmentForm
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
            cbStudent = new ComboBox();
            cbSemester = new ComboBox();
            txtSchoolYear = new TextBox();
            cbSubjects = new ComboBox();
            btnAddSubject = new Button();
            dgvEnrollmentSubjects = new DataGridView();
            lblTotalUnits = new Label();
            btnSaveEnrollment = new Button();
            btnRemoveSubject = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEnrollmentSubjects).BeginInit();
            SuspendLayout();
            // 
            // cbStudent
            // 
            cbStudent.FormattingEnabled = true;
            cbStudent.Location = new Point(21, 64);
            cbStudent.Name = "cbStudent";
            cbStudent.Size = new Size(182, 23);
            cbStudent.TabIndex = 0;
            cbStudent.Text = " Select Student...";
            // 
            // cbSemester
            // 
            cbSemester.FormattingEnabled = true;
            cbSemester.Location = new Point(21, 95);
            cbSemester.Name = "cbSemester";
            cbSemester.Size = new Size(182, 23);
            cbSemester.TabIndex = 1;
            cbSemester.Text = " Select Semester...";
            // 
            // txtSchoolYear
            // 
            txtSchoolYear.Location = new Point(21, 126);
            txtSchoolYear.Name = "txtSchoolYear";
            txtSchoolYear.PlaceholderText = " Enter School Year";
            txtSchoolYear.Size = new Size(182, 23);
            txtSchoolYear.TabIndex = 2;
            // 
            // cbSubjects
            // 
            cbSubjects.FormattingEnabled = true;
            cbSubjects.Location = new Point(21, 157);
            cbSubjects.Name = "cbSubjects";
            cbSubjects.Size = new Size(182, 23);
            cbSubjects.TabIndex = 3;
            cbSubjects.Text = " Select Subjects...";
            // 
            // btnAddSubject
            // 
            btnAddSubject.BackColor = Color.DarkSeaGreen;
            btnAddSubject.Location = new Point(21, 213);
            btnAddSubject.Name = "btnAddSubject";
            btnAddSubject.Size = new Size(87, 39);
            btnAddSubject.TabIndex = 4;
            btnAddSubject.Text = "SUBJECTS +";
            btnAddSubject.UseVisualStyleBackColor = false;
            btnAddSubject.Click += btnAddSubject_Click;
            // 
            // dgvEnrollmentSubjects
            // 
            dgvEnrollmentSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEnrollmentSubjects.BackgroundColor = SystemColors.Control;
            dgvEnrollmentSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEnrollmentSubjects.GridColor = SystemColors.InactiveBorder;
            dgvEnrollmentSubjects.Location = new Point(224, 64);
            dgvEnrollmentSubjects.Name = "dgvEnrollmentSubjects";
            dgvEnrollmentSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEnrollmentSubjects.Size = new Size(547, 226);
            dgvEnrollmentSubjects.TabIndex = 5;
            // 
            // lblTotalUnits
            // 
            lblTotalUnits.AutoSize = true;
            lblTotalUnits.Location = new Point(61, 188);
            lblTotalUnits.Name = "lblTotalUnits";
            lblTotalUnits.Size = new Size(38, 15);
            lblTotalUnits.TabIndex = 6;
            lblTotalUnits.Text = "label1";
            // 
            // btnSaveEnrollment
            // 
            btnSaveEnrollment.BackColor = SystemColors.MenuHighlight;
            btnSaveEnrollment.Location = new Point(21, 258);
            btnSaveEnrollment.Name = "btnSaveEnrollment";
            btnSaveEnrollment.Size = new Size(182, 32);
            btnSaveEnrollment.TabIndex = 7;
            btnSaveEnrollment.Text = "Save Enrollment";
            btnSaveEnrollment.UseVisualStyleBackColor = false;
            btnSaveEnrollment.Click += btnSaveEnrollment_Click;
            // 
            // btnRemoveSubject
            // 
            btnRemoveSubject.BackColor = Color.IndianRed;
            btnRemoveSubject.Location = new Point(116, 213);
            btnRemoveSubject.Name = "btnRemoveSubject";
            btnRemoveSubject.Size = new Size(87, 39);
            btnRemoveSubject.TabIndex = 8;
            btnRemoveSubject.Text = "SUBJECTS -";
            btnRemoveSubject.UseVisualStyleBackColor = false;
            btnRemoveSubject.Click += btnRemoveSubject_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 26);
            label1.Name = "label1";
            label1.Size = new Size(152, 25);
            label1.TabIndex = 9;
            label1.Text = "Enrollment Form";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 188);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 10;
            label2.Text = "Units";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 5.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(706, 302);
            label3.Name = "label3";
            label3.Size = new Size(65, 10);
            label3.TabIndex = 11;
            label3.Text = "Karl Cablinda 2025";
            // 
            // EnrollmentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 327);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnRemoveSubject);
            Controls.Add(btnSaveEnrollment);
            Controls.Add(lblTotalUnits);
            Controls.Add(dgvEnrollmentSubjects);
            Controls.Add(btnAddSubject);
            Controls.Add(cbSubjects);
            Controls.Add(txtSchoolYear);
            Controls.Add(cbSemester);
            Controls.Add(cbStudent);
            Name = "EnrollmentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EnrollmentForm";
            Load += EnrollmentForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEnrollmentSubjects).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbStudent;
        private ComboBox cbSemester;
        private TextBox txtSchoolYear;
        private ComboBox cbSubjects;
        private Button btnAddSubject;
        private DataGridView dgvEnrollmentSubjects;
        private Label lblTotalUnits;
        private Button btnSaveEnrollment;
        private Button btnRemoveSubject;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}