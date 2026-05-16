using SharedLibrary.Interface;
using SharedLibrary.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseInsertLibrary.Users
{
    public class DBChangeUserData : IDBChangeUserData
    {
        string? email;
        string connString = DBString.connString;

        public void InsertUser(string username, string password, string email)
        {
            string connString = DBString.connString;

            DBHashPassword saltGenerator = new DBHashPassword();
            string salt = saltGenerator.GenerateSalt();

            DBItemExists itemExists = new DBItemExists();

            password = saltGenerator.Hashing(password, salt);


            itemExists.UsernameExists(username);
            itemExists.EmailExists(email);
            string sql = "INSERT INTO dbo.UserData ([UserName], [Email], [Password], [salt]) VALUES (@username, @email, @password, @salt)";
            using (SqlConnection connection = new SqlConnection(connString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.Add("@username", SqlDbType.NVarChar).Value = username;
                    cmd.Parameters.Add("@email", SqlDbType.NVarChar).Value = email;
                    cmd.Parameters.Add("@password", SqlDbType.NVarChar).Value = password;
                    cmd.Parameters.Add("@salt", SqlDbType.NVarChar).Value = salt;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }
                connection.Close();
            }
        }

        public void ChangeEmail(string email, string password, string newemail)
        {
            DBHashPassword dBHashPassword = new DBHashPassword();
            string con = DBString.connString;

            DBItemExists dBItemExists = new DBItemExists();
            dBItemExists.EmailExists(newemail);

            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = "Select * from dbo.UserData where Email=@email";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                oCmd.Parameters.AddWithValue("@email", email);
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        if (oReader["Password"].ToString() == dBHashPassword.Hashing(password, oReader["salt"].ToString()!))
                        {
                            this.email = oReader["Email"].ToString();
                        }                       
                        else
                        {
                            throw new Exception("Password Incorrect");
                        }
                    }
                }
                string sql = "UPDATE dbi530385.dbo.UserData SET Email = @newemail WHERE Email = @oldemail";
                using (SqlCommand cmd = new SqlCommand(sql, myConnection))
                {
                    cmd.Parameters.Add("@oldemail", SqlDbType.NVarChar).Value = this.email;
                    cmd.Parameters.Add("@newemail", SqlDbType.NVarChar).Value = newemail;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }
                myConnection.Close();
            }
        }      
        public void ChangePassword(string email, string password, string newpassword)
        {
            DBHashPassword dBHashPassword = new DBHashPassword();
            string con = DBString.connString;

            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = "Select * from dbo.UserData where Email=@email";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                oCmd.Parameters.AddWithValue("@email", email);
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        if (oReader["Password"].ToString() == dBHashPassword.Hashing(password, oReader["salt"].ToString()!))
                        {
                            this.email = oReader["Email"].ToString();
                        }                       
                        else
                        {
                            throw new Exception("Password Incorrect");
                        }
                    }
                }
                string sql = "UPDATE dbi530385.dbo.UserData SET Password = @newpassword, salt = @newsalt WHERE Email = @email";
                string salt = dBHashPassword.GenerateSalt();
                using (SqlCommand cmd = new SqlCommand(sql, myConnection))
                {
                    cmd.Parameters.Add("@email", SqlDbType.NVarChar).Value = this.email;
                    cmd.Parameters.Add("@newpassword", SqlDbType.NVarChar).Value = dBHashPassword.Hashing(newpassword, salt);
                    cmd.Parameters.Add("@newsalt", SqlDbType.NVarChar).Value = salt;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }
                myConnection.Close();
            }
        }

        public void EditUser(string uname, string email, string oldeemail)
        {
            string con = DBString.connString;

            DBItemExists dBItemExists = new DBItemExists();

            if(email != oldeemail)
            {
                dBItemExists.EmailExists(email);
            }

            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = "Select * from dbo.UserData where Email=@email";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                oCmd.Parameters.AddWithValue("@email", oldeemail);
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        this.email = oReader["Email"].ToString();
                    }
                }
                string sql = "UPDATE dbi530385.dbo.UserData SET UserName = @newusername, Email = @newemail WHERE Email = @oldemail";
                using (SqlCommand cmd = new SqlCommand(sql, myConnection))
                {
                    cmd.Parameters.Add("@oldemail", SqlDbType.NVarChar).Value = this.email;
                    cmd.Parameters.Add("@newemail", SqlDbType.NVarChar).Value = email;
                    cmd.Parameters.Add("@newusername", SqlDbType.NVarChar).Value = uname;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }
                myConnection.Close();
            }
        }

        public void DeleteUser(string email)
        {
            string con = DBString.connString;

            using (SqlConnection myConnection = new SqlConnection(con))
            using (var cmd = myConnection.CreateCommand())
            {
                myConnection.Open();
                cmd.CommandText = "DELETE FROM dbo.UserData WHERE Email LIKE @email";
                cmd.Parameters.AddWithValue("@email", email);
                cmd.ExecuteNonQuery();
                myConnection.Close();
            }
        }
        
        public void AddBattleTag(string email, string battleTag)
        {
            string con = DBString.connString;
            battleTag = battleTag.Replace('#', '-');

            string sql = "UPDATE dbo.UserData SET BattleTag = @battletag WHERE Email = @email";
            using (SqlConnection connection = new SqlConnection(con))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.Add("@battletag", SqlDbType.NVarChar).Value = battleTag;
                    cmd.Parameters.Add("@email", SqlDbType.NVarChar).Value = email;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }
                connection.Close();
            }
        }

        public void AddProfilePicture(MemoryStream ms, string email, string name, string contentType)
        {
            int id = -1;
            using (SqlConnection connection = new SqlConnection(connString))
            {
                string oString = "Select * from dbo.UserData where Email=@email";
                SqlCommand oCmd = new SqlCommand(oString, connection);
                oCmd.Parameters.AddWithValue("@email", email);
                connection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        id = Convert.ToInt32(oReader["ID"]);
                        break;
                    }
                }

                if (id == -1)
                {
                    throw new Exception("User not found");
                }

                string sql = "INSERT INTO dbo.pfp ([userID], [data], [fileName], [fileContentType]) VALUES (@userID, @data, @fileName, @fileContentType); SELECT SCOPE_IDENTITY();";
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {

                    cmd.Parameters.Add("@userID", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@data", SqlDbType.VarBinary).Value = ms.ToArray();
                    cmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = name;
                    cmd.Parameters.Add("@fileContentType", SqlDbType.NVarChar).Value = contentType;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }
                connection.Close();
            }
        }

        public void ChangeProfilePicture(MemoryStream ms, string email, string name, string contentType)
        {
            int id = -1;
            using (SqlConnection myConnection = new SqlConnection(connString))
            {
                string oString = "Select * from dbo.UserData where Email=@email";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                oCmd.Parameters.AddWithValue("@email", email);
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        id = Convert.ToInt32(oReader["ID"]);
                    }
                }

                if (id == -1)
                {
                    throw new Exception("User not found");
                }

                string sql = "UPDATE dbi530385.dbo.pfp " +
                                "SET fileName = @fileName, data = @data, fileContentType = @fileContentType " +
                                "WHERE userID = @userId";
                using (SqlCommand cmd = new SqlCommand(sql, myConnection))
                {
                    cmd.Parameters.Add("@userID", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = name;
                    cmd.Parameters.Add("@data", SqlDbType.VarBinary).Value = ms.ToArray();
                    cmd.Parameters.Add("@fileContentType", SqlDbType.NVarChar).Value = contentType;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }
                myConnection.Close();
            }
        }
    }
}
