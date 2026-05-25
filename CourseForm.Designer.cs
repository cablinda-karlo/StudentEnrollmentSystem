namespace StudentEnrollmentSystem
{
    partial class CourseForm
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
            txtCourseCode = new TextBox();
            txtCourseName = new TextBox();
            btnSave = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            dgvCourses = new DataGridView();
            txtSearch = new TextBox();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
            SuspendLayout();
            // 
            // txtCourseCode
            // 
            txtCourseCode.Location = new Point(24, 104);
            txtCourseCode.Name = "txtCourseCode";
            txtCourseCode.PlaceholderText = "Course Code";
            txtCourseCode.Size = new Size(209, 23);
            txtCourseCode.TabIndex = 0;
            // 
            // txtCourseName
            // 
            txtCourseName.Location = new Point(24, 143);
            txtCourseName.Name = "txtCourseName";
            txtCourseName.PlaceholderText = "Course Name";
            txtCourseName.Size = new Size(209, 23);
            txtCourseName.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.DarkSeaGreen;
            btnSave.Location = new Point(24, 183);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(209, 44);
            btnSave.TabIndex = 2;
            btnSave.Text = "SAVE";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.DarkSalmon;
            btnClear.Location = new Point(24, 360);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(209, 44);
            btnClear.TabIndex = 3;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.IndianRed;
            btnDelete.Location = new Point(24, 301);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(209, 44);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.PeachPuff;
            btnUpdate.Location = new Point(24, 242);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(209, 44);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // dgvCourses
            // 
            dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCourses.BackgroundColor = SystemColors.Control;
            dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCourses.GridColor = SystemColors.InactiveBorder;
            dgvCourses.Location = new Point(253, 65);
            dgvCourses.Name = "dgvCourses";
            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.Size = new Size(466, 339);
            dgvCourses.TabIndex = 7;
            dgvCourses.CellClick += dgvCourses_CellClick;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(24, 65);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = " Search...";
            txtSearch.Size = new Size(209, 23);
            txtSearch.TabIndex = 8;
            txtSearch.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(22, 30);
            label1.Name = "label1";
            label1.Size = new Size(119, 25);
            label1.TabIndex = 9;
            label1.Text = "Course Form";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 5.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(654, 422);
            label2.Name = "label2";
            label2.Size = new Size(65, 10);
            label2.TabIndex = 10;
            label2.Text = "Karl Cablinda 2025";
            // 
            // CourseForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(745, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtSearch);
            Controls.Add(dgvCourses);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(txtCourseName);
            Controls.Add(txtCourseCode);
            Name = "CourseForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CourseForm";
            Load += CourseForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCourseCode;
        private TextBox txtCourseName;
        private Button btnSave;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private DataGridView dgvCourses;
        private TextBox txtSearch;
        private Label label1;
        private Label label2;
    }
}