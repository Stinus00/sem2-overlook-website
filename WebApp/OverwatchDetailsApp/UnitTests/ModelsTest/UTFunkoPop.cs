using ClassesLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.ModelsTest
{
    [TestClass]
    public class UTFunkoPop
    {
        [TestMethod]
        public void TestGetInfoFunkoPop()
        {
            int id = 1;
            string name = "TestName";
            string description = "TestDescription";
            double price = 5.6;
            double discount = 0;
            string type = "FunkoPop";
            string[] expected = { id.ToString(), name, description, price.ToString("0.00"), discount.ToString("0.00%"), type};
            FunkoPop funkoPop = new FunkoPop(id, name, description, price, discount);

            string[] actual = funkoPop.GetInfo();

            for(int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], actual[i], "FunkoPop doesn't return the same GetInfo");
            }
            
        }
    }
}
