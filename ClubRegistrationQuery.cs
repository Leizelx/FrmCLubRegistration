using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FrmClubRegistration
{
    class ClubRegistrationQuery
    {
        private SqlConnection sqlConnect;
        private SqlCommand sqlCommand;
        private SqlDataAdapter sqlAdapter;
        private SqlDataReader sqlReader;

        public DataTable dataTable;
        public BindingSource bindingSource;

        private string connectionString;

        public string _FirstName, _MiddleName, _LastName, _Gender, _Program;
        public int _Age;

        public ClubRegistrationQuery()
        {
            connectionString = @"Server=DESKTOP-BSB4I07;Database=ClubDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";
            sqlConnect = new SqlConnection(connectionString);

            dataTable = new DataTable();
            bindingSource = new BindingSource();
        }

        public bool DisplayList()
        {
            try
            {
                string ViewClubMembers = "SELECT StudentId, FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers";

                sqlAdapter = new SqlDataAdapter(ViewClubMembers, sqlConnect);

                dataTable.Clear();
                sqlConnect.Open();
                sqlAdapter.Fill(dataTable);
            }
            finally
            {
                sqlConnect.Close();
            }

            bindingSource.DataSource = dataTable;
            return true;
        }

        public bool RegisterStudent(int ID, long StudentId, string FirstName, string MiddleName, string LastName, int Age, string Gender, string Program)
        {
            string insertQuery = "INSERT INTO ClubMembers (StudentId, FirstName, MiddleName, LastName, Age, Gender, Program) " +
                                 "VALUES ( @StudentId, @FirstName, @MiddleName, @LastName, @Age, @Gender, @Program)";

            sqlCommand = new SqlCommand(insertQuery, sqlConnect);

            
            sqlCommand.Parameters.Add("@StudentId", SqlDbType.BigInt).Value = StudentId;
            sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
            sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
            sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
            sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
            sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
            sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;

            try
            {
                sqlConnect.Open();
                sqlCommand.ExecuteNonQuery();
            }
            finally
            {
                sqlConnect.Close();
            }

            return true;
        }

        // ✅ Fixed: reader variable name corrected + connection safety
        public DataRow GetMemberByStudentId(long studentId)
        {
            DataTable tempTable = new DataTable();
            string query = "SELECT * FROM ClubMembers WHERE StudentId = @StudentId";

            sqlCommand = new SqlCommand(query, sqlConnect);
            sqlCommand.Parameters.AddWithValue("@StudentId", studentId);

            try
            {
                sqlAdapter = new SqlDataAdapter(sqlCommand);
                sqlConnect.Open();
                sqlAdapter.Fill(tempTable);
            }
            finally
            {
                sqlConnect.Close();
            }

            return tempTable.Rows.Count > 0 ? tempTable.Rows[0] : null;
        }

        public DataTable GetAllStudentIds()
        {
            DataTable tempTable = new DataTable();
            string query = "SELECT StudentId FROM ClubMembers";

            sqlCommand = new SqlCommand(query, sqlConnect);

            try
            {
                sqlAdapter = new SqlDataAdapter(sqlCommand);
                sqlConnect.Open();
                sqlAdapter.Fill(tempTable);
            }
            finally
            {
                sqlConnect.Close();
            }

            return tempTable;
        }

        public bool UpdateMember(long StudentID, string FirstName, string MiddleName, string LastName, int Age, string Gender, string Program)
        {
            string updateQuery = "UPDATE ClubMembers " +
                                 "SET FirstName=@FirstName, MiddleName=@MiddleName, LastName=@LastName, Age=@Age, Gender=@Gender, Program=@Program " +
                                 "WHERE StudentId=@StudentId";

            sqlCommand = new SqlCommand(updateQuery, sqlConnect);

            sqlCommand.Parameters.Add("@StudentId", SqlDbType.BigInt).Value = StudentID;
            sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
            sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
            sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
            sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
            sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
            sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;

            try
            {
                sqlConnect.Open();
                sqlCommand.ExecuteNonQuery();
            }
            finally
            {
                sqlConnect.Close();
            }

            return true;
        }
    }
}