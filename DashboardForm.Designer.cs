namespace StudentEnrollmentSystem
{
    partial class DashboardForm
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
            btnStudents = new Button();
            button2 = new Button();
            button3 = new Button();
            btnCourses = new Button();
            btnEnrollmentRecords = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnStudents
            // 
            btnStudents.BackColor = SystemColors.ActiveCaption;
            btnStudents.Location = new Point(26, 66);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new Size(223, 115);
            btnStudents.TabIndex = 0;
            btnStudents.Text = "STUDENTS";
            btnStudents.UseVisualStyleBackColor = false;
            btnStudents.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkSeaGreen;
            button2.Location = new Point(264, 199);
            button2.Name = "button2";
            button2.Size = new Size(223, 115);
            button2.TabIndex = 1;
            button2.Text = "ENROLLMENT";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.PeachPuff;
            button3.Location = new Point(26, 199);
            button3.Name = "button3";
            button3.Size = new Size(223, 115);
            button3.TabIndex = 2;
            button3.Text = "SUBJECTS";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // btnCourses
            // 
            btnCourses.BackColor = Color.RosyBrown;
            btnCourses.Location = new Point(264, 66);
            btnCourses.Name = "btnCourses";
            btnCourses.Size = new Size(223, 115);
            btnCourses.TabIndex = 3;
            btnCourses.Text = "COURSE";
            btnCourses.UseVisualStyleBackColor = false;
            btnCourses.Click += btnCourses_Click;
            // 
            // btnEnrollmentRecords
            // 
            btnEnrollmentRecords.BackColor = Color.PaleTurquoise;
            btnEnrollmentRecords.Location = new Point(264, 331);
            btnEnrollmentRecords.Name = "btnEnrollmentRecords";
            btnEnrollmentRecords.Size = new Size(223, 30);
            btnEnrollmentRecords.TabIndex = 4;
            btnEnrollmentRecords.Text = "ENROLLMENT RECORDS";
            btnEnrollmentRecords.UseVisualStyleBackColor = false;
            btnEnrollmentRecords.Click += btnEnrollmentRecords_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(26, 22);
            label1.Name = "label1";
            label1.Size = new Size(104, 25);
            label1.TabIndex = 5;
            label1.Text = "Dashboard";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 5.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(223, 420);
            label2.Name = "label2";
            label2.Size = new Size(65, 10);
            label2.TabIndex = 6;
            label2.Text = "Karl Cablinda 2025";
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnEnrollmentRecords);
            Controls.Add(btnCourses);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(btnStudents);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DashboardForm";
            Load += DashboardForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStudents;
        private Button button2;
        private Button button3;
        private Button btnCourses;
        private Button btnEnrollmentRecords;
        private Label label1;
        private Label label2;
    }
}