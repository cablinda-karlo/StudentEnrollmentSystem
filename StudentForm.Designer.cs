namespace StudentEnrollmentSystem
{
    partial class StudentForm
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
            txtStudentNo = new TextBox();
            txtFirstname = new TextBox();
            txtLastname = new TextBox();
            cbGender = new ComboBox();
            txtAddress = new TextBox();
            txtContact = new TextBox();
            cbCourse = new ComboBox();
            cbYear = new ComboBox();
            btnSave = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            txtSearch = new TextBox();
            dgvStudents = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // txtStudentNo
            // 
            txtStudentNo.Location = new Point(17, 88);
            txtStudentNo.Name = "txtStudentNo";
            txtStudentNo.PlaceholderText = " Enter Student No.";
            txtStudentNo.Size = new Size(277, 23);
            txtStudentNo.TabIndex = 0;
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(17, 120);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.PlaceholderText = " Enter First Name";
            txtFirstname.Size = new Size(277, 23);
            txtFirstname.TabIndex = 1;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(17, 152);
            txtLastname.Name = "txtLastname";
            txtLastname.PlaceholderText = " Enter Last Name";
            txtLastname.Size = new Size(277, 23);
            txtLastname.TabIndex = 2;
            // 
            // cbGender
            // 
            cbGender.FormattingEnabled = true;
            cbGender.Location = new Point(17, 184);
            cbGender.Name = "cbGender";
            cbGender.Size = new Size(277, 23);
            cbGender.TabIndex = 3;
            cbGender.Text = "Select Gender...";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(17, 216);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = " Enter Address";
            txtAddress.Size = new Size(277, 23);
            txtAddress.TabIndex = 4;
            // 
            // txtContact
            // 
            txtContact.Location = new Point(17, 248);
            txtContact.Name = "txtContact";
            txtContact.PlaceholderText = " Enter Contact No.";
            txtContact.Size = new Size(277, 23);
            txtContact.TabIndex = 5;
            // 
            // cbCourse
            // 
            cbCourse.FormattingEnabled = true;
            cbCourse.Location = new Point(17, 280);
            cbCourse.Name = "cbCourse";
            cbCourse.Size = new Size(277, 23);
            cbCourse.TabIndex = 6;
            cbCourse.Text = "Select Course...";
            // 
            // cbYear
            // 
            cbYear.FormattingEnabled = true;
            cbYear.Location = new Point(17, 312);
            cbYear.Name = "cbYear";
            cbYear.Size = new Size(277, 23);
            cbYear.TabIndex = 7;
            cbYear.Text = " Select Year Level...";
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.ActiveCaption;
            btnSave.Location = new Point(17, 352);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(121, 45);
            btnSave.TabIndex = 8;
            btnSave.Text = "SAVE";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.PeachPuff;
            btnClear.Location = new Point(161, 403);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(133, 45);
            btnClear.TabIndex = 9;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.IndianRed;
            btnDelete.Location = new Point(17, 403);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(121, 45);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.LightSalmon;
            btnUpdate.Location = new Point(161, 352);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(133, 45);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(17, 56);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = " Search...";
            txtSearch.Size = new Size(277, 23);
            txtSearch.TabIndex = 12;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvStudents
            // 
            dgvStudents.BackgroundColor = SystemColors.Control;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.GridColor = SystemColors.InactiveBorder;
            dgvStudents.Location = new Point(315, 55);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(797, 365);
            dgvStudents.TabIndex = 13;
            dgvStudents.CellClick += dgvStudents_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(17, 14);
            label1.Name = "label1";
            label1.Size = new Size(124, 25);
            label1.TabIndex = 14;
            label1.Text = "Student Form";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 5.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(1047, 435);
            label2.Name = "label2";
            label2.Size = new Size(65, 10);
            label2.TabIndex = 15;
            label2.Text = "Karl Cablinda 2025";
            // 
            // StudentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1123, 460);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvStudents);
            Controls.Add(txtSearch);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(cbYear);
            Controls.Add(cbCourse);
            Controls.Add(txtContact);
            Controls.Add(txtAddress);
            Controls.Add(cbGender);
            Controls.Add(txtLastname);
            Controls.Add(txtFirstname);
            Controls.Add(txtStudentNo);
            Name = "StudentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StudentForm";
            Load += StudentForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtStudentNo;
        private TextBox txtFirstname;
        private TextBox txtLastname;
        private ComboBox cbGender;
        private TextBox txtAddress;
        private TextBox txtContact;
        private ComboBox cbCourse;
        private ComboBox cbYear;
        private Button btnSave;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private TextBox txtSearch;
        private DataGridView dgvStudents;
        private Label label1;
        private Label label2;
    }
}