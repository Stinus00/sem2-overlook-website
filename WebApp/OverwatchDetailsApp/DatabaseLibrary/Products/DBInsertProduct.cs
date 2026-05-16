using DatabaseInsertLibrary.Users;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedLibrary.Interface;

namespace DatabaseInsertLibrary.Products
{
    public class DBInsertProduct : IDBInsertProduct
    {
        public void InsertProduct(string productname, string productdesc, double price, double discount, string type, string? size)
        {
            string connString = DBString.connString;
            if (size == null) 
            {

                string sql = "INSERT INTO dbo.ProductData ([Name],[Description],[Price],[Discount],[Type]) VALUES (@productname, @productdesc, @price, @discount, @type)";
                using (SqlConnection connection = new SqlConnection(connString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.Add("@productname", SqlDbType.VarChar).Value = productname;
                        cmd.Parameters.Add("@productdesc", SqlDbType.VarChar).Value = productdesc;
                        cmd.Parameters.Add("@price", SqlDbType.Float).Value = price;
                        cmd.Parameters.Add("@discount", SqlDbType.Float).Value = discount;
                        cmd.Parameters.Add("@type", SqlDbType.VarChar).Value = type;

                        int rowsAdded = cmd.ExecuteNonQuery();
                    }
                    connection.Close();
                }
            }
            else
            {
                string sql = "INSERT INTO dbo.ProductData ([Name],[Description],[Price],[Discount],[Type],[Size]) VALUES (@productname, @productdesc, @price, @discount, @type, @size)";
                using (SqlConnection connection = new SqlConnection(connString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.Add("@productname", SqlDbType.VarChar).Value = productname;
                        cmd.Parameters.Add("@productdesc", SqlDbType.VarChar).Value = productdesc;
                        cmd.Parameters.Add("@price", SqlDbType.Float).Value = price;
                        cmd.Parameters.Add("@discount", SqlDbType.Float).Value = discount;
                        cmd.Parameters.Add("@type", SqlDbType.VarChar).Value = type;
                        cmd.Parameters.Add("@size", SqlDbType.VarChar).Value = size;

                        int rowsAdded = cmd.ExecuteNonQuery();
                    }
                    connection.Close();
                }
            }
            
        }

        public void EditProduct(string? oldname, string productname, string productdesc, double price, double discount, string type, string? size)
        {
            string con = DBString.connString;

            using (SqlConnection myConnection = new SqlConnection(con))
            {
                myConnection.Open();
                if (size == null)
                {
                    string sql = "UPDATE dbi530385.dbo.ProductData SET Name = @newpname, Description = @newdesc, Price = @newprice, Type = @newtype, Size = null WHERE Name = @oldpname";
                    using (SqlCommand cmd = new SqlCommand(sql, myConnection))
                    {
                        cmd.Parameters.Add("@oldpname", SqlDbType.VarChar).Value = oldname;
                        cmd.Parameters.Add("@newpname", SqlDbType.VarChar).Value = productname;
                        cmd.Parameters.Add("@newdesc", SqlDbType.VarChar).Value = productdesc;
                        cmd.Parameters.Add("@newprice", SqlDbType.Float).Value = price;
                        cmd.Parameters.Add("@newtype", SqlDbType.VarChar).Value = type;

                        int rowsAdded = cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    string sql = "UPDATE dbi530385.dbo.ProductData SET Name = @newpname, Description = @newdesc, Price = @newprice, Type = @newtype, Size = @newsize WHERE Name = @oldpname";
                    using (SqlCommand cmd = new SqlCommand(sql, myConnection))
                    {
                        cmd.Parameters.Add("@oldpname", SqlDbType.VarChar).Value = oldname;
                        cmd.Parameters.Add("@newpname", SqlDbType.VarChar).Value = productname;
                        cmd.Parameters.Add("@newdesc", SqlDbType.VarChar).Value = productdesc;
                        cmd.Parameters.Add("@newprice", SqlDbType.Float).Value = price;
                        cmd.Parameters.Add("@newtype", SqlDbType.VarChar).Value = type;
                        cmd.Parameters.Add("@newsize", SqlDbType.VarChar).Value = size;

                        int rowsAdded = cmd.ExecuteNonQuery();
                    }
                }
                myConnection.Close();
            }
        }

        public void RemoveProduct(int ID)
        {
            string con = DBString.connString;

            using (SqlConnection myConnection = new SqlConnection(con))
            using (var cmd = myConnection.CreateCommand())
            {
                myConnection.Open();
                cmd.CommandText = "DELETE FROM dbo.ProductData WHERE ID LIKE @id";
                cmd.Parameters.AddWithValue("@id", ID);
                cmd.ExecuteNonQuery();
                myConnection.Close();
            }
        }
    }
}
