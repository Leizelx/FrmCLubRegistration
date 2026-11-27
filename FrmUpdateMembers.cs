using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FrmClubRegistration
{
    public partial class FrmUpdateMember : Form
    {
        private ClubRegistrationQuery clubQuery;
        public FrmUpdateMember()
        {
            InitializeComponent();
            clubQuery = new ClubRegistrationQuery();
        }

        private void FrmUpdateMember_Load(object sender, EventArgs e)
        {
            FillStudentIdDropdown();
        }
        private void FillStudentIdDropdown()
        {
            DataTable ids = clubQuery.GetAllStudentIds();
            cmbStudentID.Items.Clear();

            foreach (DataRow row in ids.Rows)
            {
                cmbStudentID.Items.Add(row["StudentId"].ToString());
            }
        }

        private void cmbStudentID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStudentID.SelectedIndex == -1) return;

            try
            {
                long studentId = long.Parse(cmbStudentID.Text);
                DataRow row = clubQuery.GetMemberByStudentId(studentId);

                if (row != null)
                {
                    txtFirstName.Text = row["FirstName"].ToString();
                    txtMiddleName.Text = row["MiddleName"].ToString();
                    txtLastName.Text = row["LastName"].ToString();
                    txtAge.Text = row["Age"].ToString();
                    cmbGender.Text = row["Gender"].ToString();
                    cmbProgram.Text = row["Program"].ToString();
                }
                else
                {
                    MessageBox.Show("No member found with this Student ID.", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid Student ID format.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (cmbStudentID.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Student ID first.", "Update Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                long studentId = long.Parse(cmbStudentID.Text);
                int age = int.Parse(txtAge.Text);
                string gender = cmbGender.Text;
                string program = cmbProgram.Text;

                bool updated = clubQuery.UpdateMember(
                    studentId,
                    txtFirstName.Text,
                    txtMiddleName.Text,
                    txtLastName.Text,
                    age,
                    gender,
                    program
                );

                if (updated)
                {
                    MessageBox.Show("Member updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Age must be numeric.", "Format Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}