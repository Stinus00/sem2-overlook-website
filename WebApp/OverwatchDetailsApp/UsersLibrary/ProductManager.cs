using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using DatabaseGetLibrary.Products;
using DatabaseInsertLibrary;
using DatabaseInsertLibrary.Products;
using SharedLibrary.Models;

namespace ClassesLibrary
{

    public class ProductManager
    {
        DBInsertProduct DBInsertProduct = new DBInsertProduct();
        DBChangeProductData DBChangeProduct = new DBChangeProductData();
        DBGetAllProducts DBAllProducts = new DBGetAllProducts();
        public ProductManager() 
        { 
            //Painting paint = new Painting("Painting", "This is a painting, it's very cool", 25);
            //FunkoPop fPop = new FunkoPop("FunkoPop", "This is a Funkopop, it's less cool", 25);

            //paint.ChangeSize();
            //fPop.AddDiscount(0.25);
        }

        public List<Product> GetProducts()
        {
            return DBAllProducts.GetProducts();
        }

        public void EditProduct(string oldname, string productname, string productdesc, double price, string type, string size)
        {
            DBChangeProduct.EditProduct(oldname, productname, productdesc, price, 1, type, size);
        }

        public void AddProduct(string productname, string productdesc, double price, string type, string size)
        {
            DBInsertProduct.InsertProduct(productname, productdesc, price, 1, type, size);
        }
    }
}
