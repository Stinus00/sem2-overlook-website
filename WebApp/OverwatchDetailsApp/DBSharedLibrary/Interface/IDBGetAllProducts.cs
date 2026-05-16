using ClassesLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SharedLibrary.Interface
{
    public interface IDBGetAllProducts
    {
        public List<Product> GetProducts();
    }
}
