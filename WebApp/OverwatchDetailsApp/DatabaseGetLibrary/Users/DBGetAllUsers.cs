using DatabaseInsertLibrary;
using SharedLibrary.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseGetLibrary.Users
{
    public class DBGetAllUsers
    {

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
                                oReader["UserName"].ToString(),
                                oReader["Email"].ToString(),
                                oReader["BattleTag"].ToString());
                        }
                        else
                        {
                            matchingPerson = new User(
                                oReader["UserName"].ToString(),
                                oReader["Email"].ToString());
                        }
                        users.Add(matchingPerson);
                    }
                    myConnection.Close();
                }
            }
            return users;
        }
    }
}
