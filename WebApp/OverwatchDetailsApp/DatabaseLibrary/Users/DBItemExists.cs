using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseInsertLibrary.Users
{
    public class DBItemExists
    {
        public void EmailExists(string email)
        {
            string connString = DBString.connString;

            string oString = "SELECT COUNT(Email) AS CountEmail FROM dbo.UserData WHERE Email = @email";
            using (SqlConnection connection = new SqlConnection(connString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand(oString, connection))
                {
                    cmd.Parameters.Add("@email", SqlDbType.NVarChar).Value = email;

                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        throw new Exception("Email already exists");
                    }
                }
                connection.Close();
            }
        }

        public void UsernameExists(string uname)
        {
            string connString = DBString.connString;

            string oString = "SELECT COUNT(UserName) AS CountUserName FROM dbo.UserData WHERE UserName = @username";
            using (SqlConnection connection = new SqlConnection(connString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand(oString, connection))
                {
                    cmd.Parameters.Add("@username", SqlDbType.NVarChar).Value = uname;

                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        throw new Exception("Username already exists");
                    }
                }
                connection.Close();
            }
        }
    }
}
