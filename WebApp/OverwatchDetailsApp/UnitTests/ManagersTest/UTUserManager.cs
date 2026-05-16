using ClassesLibrary;
using Moq;
using SharedLibrary.Interface;
using SharedLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UsersLibrary;

namespace UnitTests.ManagersTest
{
    [TestClass]
    public class UTUserManager
    {
        private Mock<IDBGetUserData>? mockGetAllUsers;
        private Mock<IDBChangeUserData>? mockChangeUserData;
        private UserManager? userManager;
        [TestInitialize]
        public void Setup()
        {
            mockGetAllUsers = new Mock<IDBGetUserData>();
            mockChangeUserData = new Mock<IDBChangeUserData>();

            List<User> users = new List<User> { new User(1, "User", "User@Email.com")};
            mockGetAllUsers.Setup(repo => repo.GetAllUsers()).Returns(users);

            List<Groups> groups = new List<Groups> { new Groups(1, "Group 1") };
            mockGetAllUsers.Setup(repo => repo.GetGroups(3)).Returns(groups);

            TempFileContent userPFP = new TempFileContent([0, 1, 0, 0, 1, 0, 1, 1], "User", "image/jpeg");
            mockGetAllUsers.Setup(repo => repo.GetUserPFP("User@Email.com")).Returns(userPFP);

            User user = new User(1, "UserName", "UserName@Email.com");
            mockGetAllUsers.Setup(repo => repo.GetUserByEmail("UserName@Email.com")).Returns(user);

            User user2 = new User(2, "UserName", "UserName@Email.com");
            mockGetAllUsers.Setup(repo => repo.GetUserByEmail("UserName@Email.com", "UserPassword")).Returns(user2);

            mockGetAllUsers.Setup(repo => repo.GetPlayerDataBattletag("Stin#1234")).Returns(true);

            TempFileContent defaultPFP = new TempFileContent([0, 1, 0, 0, 1, 0, 1, 1], "Default", "image/jpeg" );
            mockGetAllUsers.Setup(repo => repo.GetDefaultPFP()).Returns(defaultPFP);

            userManager = new UserManager(mockChangeUserData.Object, mockGetAllUsers.Object);
        }

        [TestMethod]
        public void TestGetAllUsers()
        {
            List<User> expected = new List<User> { new User(1, "User", "User@Email.com") };
            List<User> actual = userManager!.GetUsers();

            for (int i = 0; i < expected.Count; i++)
                CollectionAssert.AreEqual(expected[i].GetInfo(), actual[i].GetInfo());

        }

        [TestMethod]
        public void TestGetPFP()
        {
            TempFileContent expected = new TempFileContent([0, 1, 0, 0, 1, 0, 1, 1], "User", "image/jpeg");
            TempFileContent actual = userManager!.GetUserPFP("User@Email.com");

            Assert.AreEqual(expected.FileName, actual.FileName);
            Assert.AreEqual(expected.FileContentType, actual.FileContentType);
            CollectionAssert.AreEqual(expected.Data, actual.Data);
        }

        [TestMethod]
        public void TestGetDefaultPFP()
        {
            TempFileContent expected = new TempFileContent([0, 1, 0, 0, 1, 0, 1, 1], "Default", "image/jpeg");
            TempFileContent actual = userManager!.GetDefaultPFP();

            Assert.AreEqual(expected.FileName, actual.FileName);
            Assert.AreEqual(expected.FileContentType, actual.FileContentType);
            CollectionAssert.AreEqual(expected.Data, actual.Data);
        }

        [TestMethod]
        public void TestGetGroups()
        {
            List<Groups> expected = new List<Groups> { new Groups(1, "Group 1") };
            List<Groups> actual = userManager!.GetGroupsInUser(3);

            for (int i = 0; i < expected.Count; i++)
                CollectionAssert.AreEqual(expected[i].GetInfo(), actual[i].GetInfo());
        }

        [TestMethod]
        public void TestGetUserByEmail()
        {
            User expected = new User(1, "UserName", "UserName@Email.com");
            User actual = userManager!.GetUserByEmail("UserName@Email.com");

            CollectionAssert.AreEqual(expected.GetInfo(), actual.GetInfo());
        }

        [TestMethod]
        public void TestGetUserByEmailPassword()
        {
            User expected = new User(2, "UserName", "UserName@Email.com");
            User actual = userManager!.GetUserByEmail("UserName@Email.com", "UserPassword");

            CollectionAssert.AreEqual(expected.GetInfo(), actual.GetInfo());
        }

        [TestMethod]
        public void TestGetPlayerBattleTag()
        {
            bool actual = userManager!.CheckBattleTag("Stin#1234");
            Assert.IsTrue(actual);
        }
    }
}
