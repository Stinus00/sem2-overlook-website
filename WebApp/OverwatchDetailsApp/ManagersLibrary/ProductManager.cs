using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using DatabaseInsertLibrary;
using DatabaseInsertLibrary.Products;
using SharedLibrary.Interface;
using SharedLibrary.Models;

namespace ClassesLibrary
{

    public class ProductManager
    {
        private IDBInsertProduct DBInsertProduct;
        private IDBGetAllProducts DBAllProducts;

        public ProductManager(IDBInsertProduct insertProduct, IDBGetAllProducts getAllProducts) 
        { 
            DBInsertProduct = insertProduct;
            DBAllProducts = getAllProducts;
        }

        public List<Product> GetProducts()
        {
            return DBAllProducts.GetProducts();
        }

        public void EditProduct(string? oldname, string productname, string productdesc, double price, string type, string? size)
        {
            DBInsertProduct.EditProduct(oldname, productname, productdesc, price, 1, type, size);
        }

        public void AddProduct(string productname, string productdesc, double price, string type, string? size)
        {
            DBInsertProduct.InsertProduct(productname, productdesc, price, 1, type, size);
        }

        public void RemoveProduct(int ID)
        {
            DBInsertProduct.RemoveProduct(ID);
        }
    }
}
