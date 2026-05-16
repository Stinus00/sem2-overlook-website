using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SharedLibrary.Interface
{
    public interface IDBInsertProduct
    {
        public void InsertProduct(string productname, string productdesc, double price, double discount, string type, string? size);
        public void EditProduct(string? oldname, string productname, string productdesc, double price, double discount, string type, string? size);
        public void RemoveProduct(int ID);
    }
}
