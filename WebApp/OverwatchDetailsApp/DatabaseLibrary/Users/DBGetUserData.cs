using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using DatabaseInsertLibrary;
using DatabaseInsertLibrary.Users;
using SharedLibrary.Models;
using SharedLibrary.Interface;
using System.Data.Common;

namespace DatabaseInsertLibrary.Users
{
    public class DBGetUserData : IDBGetUserData
    {
        User? matchingPerson;
        string connString = DBString.connString;

        public User GetUserByEmail(string email)
        {
            string con = DBString.connString;


            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = "Select * from dbo.UserData where Email = @email";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                oCmd.Parameters.AddWithValue("@email", email);
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        if (!string.IsNullOrEmpty(oReader["BattleTag"].ToString()))
                        {
                            matchingPerson = new User(
                                Convert.ToInt32(oReader["ID"]),
                                oReader["UserName"].ToString()!,
                                oReader["Email"].ToString()!,
                                oReader["BattleTag"].ToString()!);
                        }
                        else
                        {
                            matchingPerson = new User(
                                Convert.ToInt32(oReader["ID"]),
                                oReader["UserName"].ToString()!,
                                oReader["Email"].ToString()!);
                        }

                    }
                    myConnection.Close();
                }
            }
            return matchingPerson!;
        }

        public User GetUserByEmail(string email, string password)
        {
            DBHashPassword dBHashPassword = new DBHashPassword();
            string con = DBString.connString;


            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = "Select * from dbo.UserData where Email = @email";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                oCmd.Parameters.AddWithValue("@email", email);
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        if (oReader["Password"].ToString() == dBHashPassword.Hashing(password, oReader["salt"].ToString()!))
                            if (!string.IsNullOrEmpty(oReader["BattleTag"].ToString()))
                            {
                                matchingPerson = new User(
                                    Convert.ToInt32(oReader["ID"]),
                                    oReader["UserName"].ToString()!,
                                    oReader["Email"].ToString()!,
                                    oReader["BattleTag"].ToString()!);
                            }
                            else
                            {
                                matchingPerson = new User(
                                    Convert.ToInt32(oReader["ID"]),
                                    oReader["UserName"].ToString()!,
                                    oReader["Email"].ToString()!);
                            }
                        else
                        {
                            throw new Exception("Password Incorrect");
                        }
                    }
                    myConnection.Close();
                }
            }
            return matchingPerson!;
        }

        public List<User> GetAllUsers()
        {
            string con = DBString.connString;
            User matchingPerson;
            List<User> users = new List<User>();
            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = "SELECT [ID],[UserName],[Email],[Password],[salt],[BattleTag] FROM [dbi530385].[dbo].[UserData]";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        if (!string.IsNullOrEmpty(oReader["BattleTag"].ToString()))
                        {
                            matchingPerson = new User(
                                Convert.ToInt32(oReader["ID"]),
                                oReader["UserName"].ToString()!,
                                oReader["Email"].ToString()!,
                                oReader["BattleTag"].ToString()!);
                        }
                        else
                        {
                            matchingPerson = new User(
                                Convert.ToInt32(oReader["ID"]),
                                oReader["UserName"].ToString()!,
                                oReader["Email"].ToString()!);
                        }
                        users.Add(matchingPerson);
                    }
                    myConnection.Close();
                }
            }
            return users;
        }

        public TempFileContent? GetUserPFP(string email)
        {
            int id = -1;
            using(SqlConnection connection = new SqlConnection(connString))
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

                oString = "Select * from dbo.pfp where userID = @id";
                oCmd = new SqlCommand(oString, connection);
                oCmd.Parameters.AddWithValue("@id", id);

                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while(oReader.Read())
                    {
                        byte[] data = oReader["data"] as byte[] ?? [0];
                        string fileName = oReader["fileName"].ToString()!;
                        string fileContentType = oReader["fileContentType"].ToString()!;

                        TempFileContent fileResult = new TempFileContent(data, fileName ,fileContentType);
                        return fileResult;
                    }
                }
                connection.Close();
            }
            return null;
        }

        public TempFileContent? GetDefaultPFP()
        {
            using (SqlConnection connection = new SqlConnection(connString))
            {
                connection.Open();

                string oString = "Select * from dbo.pfp where userID = -1";
                SqlCommand oCmd = new SqlCommand(oString, connection);

                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        byte[] data = oReader["data"] as byte[] ?? [0];
                        string fileName = oReader["fileName"].ToString()!;
                        string fileContentType = oReader["fileContentType"].ToString()!;

                        TempFileContent fileResult = new TempFileContent(data, fileName, fileContentType);
                        return fileResult;
                    }
                }
                connection.Close();
            }
            return null;
        }

        public List<Groups> GetGroups(int v)
        {
            string con = DBString.connString;
            Groups matchingGroup;
            List<Groups> groups = new List<Groups>();
            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = "SELECT [GROUP].* " +
                    "FROM [dbi530385].[dbo].[Group_UserData] " +
                    "INNER JOIN [UserData] ON [Group_UserData].UserID = [UserData].ID " +
                    "INNER JOIN [GROUP] ON [Group_UserData].GroupID = [Group].ID " +
                    "WHERE [UserData].[ID] = @id";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                oCmd.Parameters.AddWithValue("@id", v);
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        matchingGroup = new Groups(
                            Convert.ToInt32(oReader["ID"]),
                            oReader["Name"].ToString()!);
                        groups.Add(matchingGroup);
                    }
                    myConnection.Close();
                }
            }
            return groups;
        }

        public bool GetPlayerDataBattletag(string battleTag)
        {
            bool exists = false;
            using (SqlConnection connection = new SqlConnection(connString))
            {
                string oString = "Select * from dbo.UserData where BattleTag=@battleTag";
                SqlCommand oCmd = new SqlCommand(oString, connection);
                oCmd.Parameters.AddWithValue("@battleTag", battleTag);
                connection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        exists = true;
                        break;
                    }
                }
            }
            return exists;
        }
    }
}
