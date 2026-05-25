namespace StudentEnrollmentSystem
{
    partial class SubjectForm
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
            txtSubjectCode = new TextBox();
            txtSubjectName = new TextBox();
            nudUnits = new NumericUpDown();
            btnSave = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            txtSearch = new TextBox();
            dgvSubjects = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudUnits).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSubjects).BeginInit();
            SuspendLayout();
            // 
            // txtSubjectCode
            // 
            txtSubjectCode.Location = new Point(18, 93);
            txtSubjectCode.Name = "txtSubjectCode";
            txtSubjectCode.PlaceholderText = " Enter Subject Code";
            txtSubjectCode.Size = new Size(269, 23);
            txtSubjectCode.TabIndex = 0;
            // 
            // txtSubjectName
            // 
            txtSubjectName.Location = new Point(19, 131);
            txtSubjectName.Name = "txtSubjectName";
            txtSubjectName.PlaceholderText = " Enter Subject Title";
            txtSubjectName.Size = new Size(268, 23);
            txtSubjectName.TabIndex = 1;
            // 
            // nudUnits
            // 
            nudUnits.Location = new Point(18, 169);
            nudUnits.Name = "nudUnits";
            nudUnits.Size = new Size(269, 23);
            nudUnits.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.ActiveCaption;
            btnSave.Location = new Point(18, 210);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(124, 40);
            btnSave.TabIndex = 3;
            btnSave.Text = "SAVE";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.PeachPuff;
            btnClear.Location = new Point(164, 268);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(123, 40);
            btnClear.TabIndex = 4;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.IndianRed;
            btnDelete.Location = new Point(19, 268);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(123, 40);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.LightSalmon;
            btnUpdate.Location = new Point(164, 210);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(123, 40);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(18, 55);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = " Search...";
            txtSearch.Size = new Size(269, 23);
            txtSearch.TabIndex = 7;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvSubjects
            // 
            dgvSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSubjects.BackgroundColor = SystemColors.Control;
            dgvSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSubjects.GridColor = SystemColors.InactiveBorder;
            dgvSubjects.Location = new Point(316, 55);
            dgvSubjects.Name = "dgvSubjects";
            dgvSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSubjects.Size = new Size(657, 253);
            dgvSubjects.TabIndex = 8;
            dgvSubjects.CellClick += dataGridView1_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(18, 19);
            label1.Name = "label1";
            label1.Size = new Size(124, 25);
            label1.TabIndex = 15;
            label1.Text = "Student Form";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 5.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(908, 324);
            label2.Name = "label2";
            label2.Size = new Size(65, 10);
            label2.TabIndex = 16;
            label2.Text = "Karl Cablinda 2025";
            // 
            // SubjectForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(995, 347);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvSubjects);
            Controls.Add(txtSearch);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(nudUnits);
            Controls.Add(txtSubjectName);
            Controls.Add(txtSubjectCode);
            Name = "SubjectForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SubjectForm";
            Load += SubjectForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudUnits).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSubjects).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSubjectCode;
        private TextBox txtSubjectName;
        private NumericUpDown nudUnits;
        private Button btnSave;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private TextBox txtSearch;
        private DataGridView dgvSubjects;
        private Label label1;
        private Label label2;
    }
}