namespace FrmClubRegistration
{
    partial class FrmUpdateMember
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            cmbStudentID = new ComboBox();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            txtMiddleName = new TextBox();
            txtAge = new TextBox();
            cmbGender = new ComboBox();
            cmbProgram = new ComboBox();
            btnConfirm = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(287, 42);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 0;
            label1.Text = "Student ID:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(286, 86);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 1;
            label2.Text = "Last Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(287, 130);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 2;
            label3.Text = "First Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(287, 174);
            label4.Name = "label4";
            label4.Size = new Size(82, 15);
            label4.TabIndex = 3;
            label4.Text = "Middle Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(286, 306);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 4;
            label5.Text = "Program:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(287, 218);
            label6.Name = "label6";
            label6.Size = new Size(31, 15);
            label6.TabIndex = 5;
            label6.Text = "Age:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(287, 262);
            label7.Name = "label7";
            label7.Size = new Size(48, 15);
            label7.TabIndex = 6;
            label7.Text = "Gender:";
            // 
            // cmbStudentID
            // 
            cmbStudentID.FormattingEnabled = true;
            cmbStudentID.Location = new Point(287, 60);
            cmbStudentID.Name = "cmbStudentID";
            cmbStudentID.Size = new Size(176, 23);
            cmbStudentID.TabIndex = 7;
            cmbStudentID.SelectedIndexChanged += cmbStudentID_SelectedIndexChanged;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(287, 104);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(167, 23);
            txtLastName.TabIndex = 8;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(287, 148);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(167, 23);
            txtFirstName.TabIndex = 9;
            // 
            // txtMiddleName
            // 
            txtMiddleName.Location = new Point(287, 192);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(167, 23);
            txtMiddleName.TabIndex = 10;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(287, 236);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(90, 23);
            txtAge.TabIndex = 11;
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(286, 280);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(119, 23);
            cmbGender.TabIndex = 12;
            // 
            // cmbProgram
            // 
            cmbProgram.FormattingEnabled = true;
            cmbProgram.Location = new Point(286, 324);
            cmbProgram.Name = "cmbProgram";
            cmbProgram.Size = new Size(176, 23);
            cmbProgram.TabIndex = 13;
            // 
            // btnConfirm
            // 
            btnConfirm.Location = new Point(330, 361);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(75, 29);
            btnConfirm.TabIndex = 14;
            btnConfirm.Text = "Confirm";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // FrmUpdateMember
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnConfirm);
            Controls.Add(cmbProgram);
            Controls.Add(cmbGender);
            Controls.Add(txtAge);
            Controls.Add(txtMiddleName);
            Controls.Add(txtFirstName);
            Controls.Add(txtLastName);
            Controls.Add(cmbStudentID);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmUpdateMember";
            Text = "FrmUpdateMember";
            Load += FrmUpdateMember_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private ComboBox cmbStudentID;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private TextBox txtMiddleName;
        private TextBox txtAge;
        private ComboBox cmbGender;
        private ComboBox cmbProgram;
        private Button btnConfirm;
    }
}