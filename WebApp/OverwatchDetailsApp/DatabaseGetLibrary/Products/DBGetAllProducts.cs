using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassesLibrary;
using DatabaseInsertLibrary;
using SharedLibrary.Models;

namespace DatabaseGetLibrary.Products
{
    public class DBGetAllProducts
    {
        public List<Product> GetProducts() 
        {
            string con = DBString.connString;
            Product matchingProduct;
            List<Product> products = new List<Product>();
            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = "SELECT [ID],[Name],[Description],[Price],[Discount],[Type],[Size] FROM [dbi530385].[dbo].[ProductData]";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        if (oReader["Type"].ToString() == "Poster")
                        {
                            matchingProduct = new Painting(
                                oReader["Name"].ToString(),
                                oReader["Description"].ToString(),
                                Convert.ToDouble(oReader["Price"]),
                                Convert.ToDouble(oReader["Discount"]),
                                oReader["Size"].ToString());
                        }
                        else
                        {
                            matchingProduct = new FunkoPop(
                                oReader["Name"].ToString(),
                                oReader["Description"].ToString(),
                                Convert.ToDouble(oReader["Price"]),
                                Convert.ToDouble(oReader["Discount"]));
                        }
                        products.Add(matchingProduct);
                    }
                    myConnection.Close();
                }
            }
            return products;
        }
    }
}
