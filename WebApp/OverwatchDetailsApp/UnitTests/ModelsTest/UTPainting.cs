using ClassesLibrary;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace UnitTests.ModelsTest
{
    [TestClass]
    public class UTPainting
    {

        [TestMethod]
        public void TestGetInfoPainting()
        {
            int id = 1;
            string name = "TestName";
            string description = "TestDescription";
            double price = 5.60;
            double discount = 0;
            string size = "M";
            string type = "Poster";
            string[] expected = { id.ToString(), name, description, price.ToString("0.00"), discount.ToString("0.00%"), type, size};
            Painting painting = new Painting(id, name, description, price, discount, size);

            string[] actual = painting.GetInfo();

            for(int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], actual[i], "Painting doesn't return the same GetInfo");
            }
        }

        [TestMethod]
        public void PaintingChangeSize_To_L()
        {
            string name = "TestName";
            string description = "TestDescription";
            double price = 5.6;
            double discount = 0;
            string size = "M";
            string expected = "L";
            Painting painting = new Painting(1, name, description, price, discount, size);

            string actual = painting.ChangeSize();

            Assert.AreEqual(expected, actual, "Size Not Changed Correctly.");
        }
    }
}
