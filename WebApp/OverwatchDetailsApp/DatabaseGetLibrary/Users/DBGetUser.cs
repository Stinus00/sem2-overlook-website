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

namespace DatabaseGetLibrary.Users
{
    public class DBGetUser
    {
        User matchingPerson;

        public User GetUserByEmail(string email)
        {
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

                    }
                    myConnection.Close();
                }
            }
            return matchingPerson;
        }

        public User GetUserByEmail(string email, string password)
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
                        if (oReader["Password"].ToString() == dBHashPassword.Hashing(password, oReader["salt"].ToString()))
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
                        else
                        {
                            throw new Exception("Password Incorrect");
                        }
                    }
                    myConnection.Close();
                }
            }
            return matchingPerson;
        }
    }
}
