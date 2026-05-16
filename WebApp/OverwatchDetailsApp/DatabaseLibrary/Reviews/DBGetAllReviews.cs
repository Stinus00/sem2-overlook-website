using ClassesLibrary;
using DatabaseInsertLibrary;
using SharedLibrary.Interface;
using SharedLibrary.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DatabaseAccessLayers.Reviews
{
    public class DBGetAllReviews : IDBGetAllReviews
    {
        public List<Review> GetAllReviews()
        {
            string con = DBString.connString;
            Review matchingReview;
            List<Review> reviews = new List<Review>();
            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = "SELECT [ReviewData].[ID],[Title],[Description],[PostedBy],[location],[DatePosted],[UserData].[UserName] FROM [dbi530385].[dbo].[ReviewData] LEFT JOIN UserData ON ReviewData.PostedBy = UserData.ID";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        matchingReview = new Review(
                            Convert.ToInt32(oReader["ID"]),
                            oReader["Title"].ToString()!,
                            oReader["Description"].ToString()!,
                            oReader["Username"].ToString()!,
                            Convert.ToInt32(oReader["PostedBy"]),
                            oReader["location"].ToString()!,
                            Convert.ToDateTime(oReader["DatePosted"]));
                        reviews.Add(matchingReview);
                    }
                    myConnection.Close();
                }
            }
            return reviews;
        }

        public Review GetReview(int id)
        {
            throw new NotImplementedException();
        }

        public List<Review> GetReviewsPage(string location)
        {
            string con = DBString.connString;
            Review matchingReview;
            List<Review> reviews = new List<Review>();
            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = "SELECT [ReviewData].[ID],[Title],[Description],[PostedBy],[location],[DatePosted],[UserData].[UserName],[pfp].[data], [pfp].[fileName], [pfp].[fileContentType] FROM [dbi530385].[dbo].[ReviewData] LEFT JOIN UserData ON ReviewData.PostedBy = UserData.ID LEFT JOIN pfp ON ReviewData.PostedBy = userID WHERE location=@location";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                oCmd.Parameters.Add("@location", SqlDbType.VarChar).Value = location;
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        matchingReview = new Review(
                            Convert.ToInt32(oReader["ID"]),
                            oReader["Title"].ToString()!,
                            oReader["Description"].ToString()!,
                            oReader["Username"].ToString()!,
                            Convert.ToInt32(oReader["PostedBy"]),
                            oReader["location"].ToString()!,
                            Convert.ToDateTime(oReader["DatePosted"]));
                        TempFileContent newTempFile;
                        if (!string.IsNullOrEmpty(oReader["fileName"].ToString()))
                        {
                            newTempFile = new TempFileContent(
                            oReader["data"] as byte[] ?? [0],
                            oReader["fileName"].ToString()!,
                            oReader["fileContentType"].ToString()!
                            );
                        }
                        else
                        {
                            newTempFile = GetDefaultPFP()!;
                        }
                        matchingReview.AddTempFileContent(newTempFile);
                        reviews.Add(matchingReview);
                    }
                    myConnection.Close();
                }
            }
            return reviews;

        }

        public List<Review> GetReviewsPerson(int userID)
        {
            string con = DBString.connString;
            Review matchingReview;
            List<Review> reviews = new List<Review>();
            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = "SELECT [ReviewData].[ID],[Title],[Description],[PostedBy],[DatePosted],[location],[UserData].[UserName] FROM [dbi530385].[dbo].[ReviewData] LEFT JOIN UserData ON [ReviewData].[PostedBy] = UserData.ID WHERE PostedBy=@PostedBy";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                oCmd.Parameters.Add("@PostedBy", SqlDbType.Int).Value = userID;
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        matchingReview = new Review(
                            Convert.ToInt32(oReader["ID"]),
                            oReader["Title"].ToString()!,
                            oReader["Description"].ToString()!,
                            oReader["UserName"].ToString()!,
                            Convert.ToInt32(oReader["PostedBy"]),
                            oReader["location"].ToString()!,
                            Convert.ToDateTime(oReader["DatePosted"]));
                        reviews.Add(matchingReview);
                    }
                    myConnection.Close();
                }
            }
            return reviews;
        }

        private TempFileContent? GetDefaultPFP()
        {
            string connString = DBString.connString;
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
    }
}
