using RanksLibrary.Heroes;
using SharedLibrary.Interface;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseInsertLibrary;
using DatabaseInsertLibrary.Users;

namespace DatabaseAccessLayers.Reviews
{
    public class DBInsertReview : IDBInsertReview
    {
        string connString = DBString.connString;
        public void AddReview(string Title, string Description, int UserID, string Location)
        {
            DateTime datePosted = DateTime.Now;
            using (SqlConnection connection = new SqlConnection(connString))
            {
                connection.Open();

                string sql =
                    $"INSERT INTO dbo.ReviewData ([Title], [Description], [PostedBy], [Location], [DatePosted]) VALUES (@Title, @Description, @PostedBy, @Location, @DatePosted)";
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.Add("@Title", SqlDbType.VarChar).Value = Title;
                    cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = Description;
                    cmd.Parameters.Add("@PostedBy", SqlDbType.Int).Value = UserID;
                    cmd.Parameters.Add("@Location", SqlDbType.VarChar).Value = Location;
                    cmd.Parameters.Add("@DatePosted", SqlDbType.DateTime).Value = datePosted;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }
                connection.Close();
            }
        }

        public void EditReview(int id, string Title, string Description, int UserID, string Location)
        {
            using (SqlConnection myConnection = new SqlConnection(connString))
            {
                myConnection.Open();
                string sql = "UPDATE dbi530385.dbo.ReviewData SET Title = @Title, Description = @Description, PostedBy = @PostedBy, Location = @Location WHERE ID = @id";
                using (SqlCommand cmd = new SqlCommand(sql, myConnection))
                {
                    cmd.Parameters.Add("@id", SqlDbType.NVarChar).Value = id;
                    cmd.Parameters.Add("@Title", SqlDbType.NVarChar).Value = Title;
                    cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = Description;
                    cmd.Parameters.Add("@PostedBy", SqlDbType.Int).Value = UserID;
                    cmd.Parameters.Add("@Location", SqlDbType.NVarChar).Value = Location;

                    int rowsAdded = cmd.ExecuteNonQuery();
                }
                myConnection.Close();
            }
        }

        public void RemoveReview(int id)
        {
            string con = DBString.connString;

            using (SqlConnection myConnection = new SqlConnection(con))
            using (var cmd = myConnection.CreateCommand())
            {
                myConnection.Open();
                cmd.CommandText = "DELETE FROM dbo.ReviewData WHERE ID LIKE @id";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                myConnection.Close();
            }
        }
    }
}
