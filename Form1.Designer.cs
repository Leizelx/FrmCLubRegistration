namespace FrmClubRegistration
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtStudentID = new TextBox();
            label2 = new Label();
            txtLastName = new TextBox();
            label3 = new Label();
            txtAge = new TextBox();
            label4 = new Label();
            txtFirstName = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtMiddleName = new TextBox();
            cmbProgram = new ComboBox();
            label8 = new Label();
            btnRegister = new Button();
            btnUpdate = new Button();
            btnRefresh = new Button();
            cmbGender = new ComboBox();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 19);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 0;
            label1.Text = "Student ID:";
            // 
            // txtStudentID
            // 
            txtStudentID.Location = new Point(12, 37);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(167, 23);
            txtStudentID.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 81);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 2;
            label2.Text = "Last Name:";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(12, 99);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(178, 23);
            txtLastName.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 146);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 4;
            label3.Text = "Age:";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(12, 164);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(97, 23);
            txtAge.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(206, 81);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 6;
            label4.Text = "First Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(206, 99);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(178, 23);
            txtFirstName.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(206, 146);
            label5.Name = "label5";
            label5.Size = new Size(48, 15);
            label5.TabIndex = 8;
            label5.Text = "Gender:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(394, 19);
            label6.Name = "label6";
            label6.Size = new Size(56, 15);
            label6.TabIndex = 10;
            label6.Text = "Program:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(394, 81);
            label7.Name = "label7";
            label7.Size = new Size(82, 15);
            label7.TabIndex = 11;
            label7.Text = "Middle Name:";
            // 
            // txtMiddleName
            // 
            txtMiddleName.Location = new Point(394, 99);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(178, 23);
            txtMiddleName.TabIndex = 12;
            // 
            // cmbProgram
            // 
            cmbProgram.FormattingEnabled = true;
            cmbProgram.Location = new Point(394, 37);
            cmbProgram.Name = "cmbProgram";
            cmbProgram.Size = new Size(209, 23);
            cmbProgram.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 215);
            label8.Name = "label8";
            label8.Size = new Size(125, 15);
            label8.TabIndex = 15;
            label8.Text = "List Of Club Members:";
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(646, 20);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(89, 41);
            btnRegister.TabIndex = 16;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(646, 67);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(89, 43);
            btnUpdate.TabIndex = 17;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(648, 233);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(87, 35);
            btnRefresh.TabIndex = 18;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(206, 164);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(99, 23);
            cmbGender.TabIndex = 19;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 233);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(591, 205);
            dataGridView1.TabIndex = 20;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(cmbGender);
            Controls.Add(btnRefresh);
            Controls.Add(btnUpdate);
            Controls.Add(btnRegister);
            Controls.Add(label8);
            Controls.Add(cmbProgram);
            Controls.Add(txtMiddleName);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtFirstName);
            Controls.Add(label4);
            Controls.Add(txtAge);
            Controls.Add(label3);
            Controls.Add(txtLastName);
            Controls.Add(label2);
            Controls.Add(txtStudentID);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtStudentID;
        private Label label2;
        private TextBox txtLastName;
        private Label label3;
        private TextBox txtAge;
        private Label label4;
        private TextBox txtFirstName;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtMiddleName;
        private ComboBox cmbProgram;
        private Label label8;
        private Button btnRegister;
        private Button btnUpdate;
        private Button btnRefresh;
        private ComboBox cmbGender;
        private DataGridView dataGridView1;
    }
}
