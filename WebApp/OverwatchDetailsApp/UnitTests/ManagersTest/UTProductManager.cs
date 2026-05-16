using ClassesLibrary;
using ManagersLibrary;
using Moq;
using PlayerDataLibrary.Hero_Data;
using SharedLibrary.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.ManagersTest
{
    [TestClass]
    public class UTProductManager
    {
        private Mock<IDBGetAllProducts>? mockGetAllProducts;
        private Mock<IDBInsertProduct>? mockInsertProduct;
        private ProductManager? productManager;
        [TestInitialize]
        public void Setup()
        {
            mockGetAllProducts = new Mock<IDBGetAllProducts>();
            mockInsertProduct = new Mock<IDBInsertProduct>();

            List<Product> products = new List<Product> { new FunkoPop(1, "Funko", "Desc", 1234.12, 0), new Painting(2, "Poster", "Desc2", 987.34, 0, "L") };
            mockGetAllProducts.Setup(repo => repo.GetProducts()).Returns(products);

            productManager = new ProductManager(mockInsertProduct.Object, mockGetAllProducts.Object);
        }

        [TestMethod]
        public void GetAllProducts()
        {
            List<Product> expected = new List<Product> { new FunkoPop(1, "Funko", "Desc", 1234.12, 0), new Painting(2, "Poster", "Desc2", 987.34, 0, "L") };

            List<Product> actual = productManager!.GetProducts();

            for(int i = 0; i < 2; i++)
                CollectionAssert.AreEqual(expected[i].GetInfo(), actual[i].GetInfo());
        }
    }
}
