using SharedLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.ModelsTest
{
    [TestClass]
    public class UTUser
    {
        [TestMethod]
        public void TestGetInfoUser()
        {
            int id = 1;
            string username = "TestUName";
            string email = "TestMail";
            string[] expected = [id.ToString(), username, email, "none"];

            User user = new User(id, username, email);

            string[] actual = user.GetInfo();

            for(int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], actual[i], "User doesn't return the same GetInfo");
            }
        }
        [TestMethod]
        public void TestGetInfoBattleTagUser()
        {
            int id = 1;
            string username = "TestUName";
            string email = "TestMail";
            string battleTag = "aaa#123";
            string[] expected = [id.ToString(), username, email, battleTag];

            User user = new User(id, username, email, battleTag);

            string[] actual = user.GetInfo();

            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], actual[i], "User doesn't return the same GetInfo Battletag");
            }
        }
        [TestMethod]
        public void TestGetEmail()
        {
            int id = 1;
            string username = "TestUName";
            string email = "TestMail";
            string battleTag = "aaa#123";
            string expected = email;

            User user = new User(id, username, email, battleTag);

            string actual = user.GetEmail();

            Assert.AreEqual(expected, actual, "User doesn't return the same Email");
        }
        [TestMethod]
        public void TestGetName()
        {
            int id = 1;
            string username = "TestUName";
            string email = "TestMail";
            string battleTag = "aaa#123";
            string expected = username;

            User user = new User(id, username, email, battleTag);

            string actual = user.GetName();

            Assert.AreEqual(expected, actual, "User doesn't return the same Username");
        }
        [TestMethod]
        public void TestGetBattleTag()
        {
            int id = 1;
            string username = "TestUName";
            string email = "TestMail";
            string expected = "none";

            User user = new User(id, username, email);

            string actual = user.GetBattleTag();

            Assert.AreEqual(expected, actual, "User doesn't return the same Battletag");
        }
        [TestMethod]
        public void TestGetBattleTagGiven()
        {
            int id = 1;
            string username = "TestUName";
            string email = "TestMail";
            string battleTag = "aaa#123";
            string expected = battleTag;

            User user = new User(id, username, email, battleTag);

            string actual = user.GetBattleTag();

            Assert.AreEqual(expected, actual, "User doesn't return the same Battletag Given");
        }
        [TestMethod]
        public void TestGetID()
        {
            int id = 1;
            string username = "TestUName";
            string email = "TestMail";
            int expected = id;

            User user = new User(id, username, email);

            int actual = user.GetID();

            Assert.AreEqual(expected, actual, "User doesn't return the same Battletag Given");
        }
    }
}
