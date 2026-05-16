using DatabaseInsertLibrary;
using DatabaseInsertLibrary.Users;
using SharedLibrary.Interface;
using SharedLibrary.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DatabaseAccessLayers.Users
{
    public class DBGroups : IDBGroups
    {
        public void AddUserToGroup(int userID, int groupID)
        {
            string connString = DBString.connString;

            string sql = "INSERT INTO dbo.Group_UserData ([UserID],[GroupID]) VALUES (@userID, @groupID)";
            using (SqlConnection connection = new SqlConnection(connString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.Add("@userID", SqlDbType.Int).Value = userID;
                    cmd.Parameters.Add("@groupID", SqlDbType.Int).Value = groupID;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }
                connection.Close();
            }
        }

        public void DeleteGroup(int groupID)
        {
            string con = DBString.connString;

            using (SqlConnection myConnection = new SqlConnection(con))
            using (var cmd = myConnection.CreateCommand())
            {
                myConnection.Open();
                cmd.CommandText = "DELETE FROM dbo.[Group_UserData] WHERE GroupID = @id";
                cmd.Parameters.AddWithValue("@id", groupID);
                cmd.ExecuteNonQuery();

                cmd.CommandText = "DELETE FROM dbo.[Group] WHERE ID = @id";
                cmd.ExecuteNonQuery();
                myConnection.Close();
            }
        }

        public List<Groups> GetAllGroups()
        {
            string con = DBString.connString;
            Groups matchingGroup;
            List<Groups> groups = new List<Groups>();
            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = "SELECT [ID],[Name] FROM [dbi530385].[dbo].[Group]";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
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

        public void InsertGroup(string name)
        {
            string connString = DBString.connString;

            string sql = "INSERT INTO dbo.[Group] ([Name]) VALUES (@name)";
            using (SqlConnection connection = new SqlConnection(connString))
            {
                connection.Open();
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar).Value = name;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }
                connection.Close();
            }
        }

        public List<User> GetUsersInGroup(int v)
        {
            string con = DBString.connString;
            User matchingUser;
            List<User> users = new List<User>();
            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = "SELECT TOP (1000) [UserData].* " +
                    "FROM [dbi530385].[dbo].[Group_UserData] " +
                    "INNER JOIN [UserData] ON [Group_UserData].UserID = [UserData].ID " +
                    "INNER JOIN [GROUP] ON [Group_UserData].GroupID = [Group].ID " +
                    "WHERE [Group].[ID] = @id";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                oCmd.Parameters.AddWithValue("@id", v);
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        if (oReader["BattleTag"]!= null)
                        {
                            matchingUser = new User(
                                Convert.ToInt32(oReader["ID"]),
                                oReader["UserName"].ToString()!,
                                oReader["Email"].ToString()!,
                                oReader["BattleTag"].ToString()!);
                        }
                        else
                        {
                            matchingUser = new User(
                                Convert.ToInt32(oReader["ID"]),
                                oReader["UserName"].ToString()!,
                                oReader["Email"].ToString()!);
                        }
                        users.Add(matchingUser);

                    }
                    myConnection.Close();
                }
            }
            return users;
        }
    }
}
