using ManagersLibrary;
using Moq;
using RanksLibrary.Heroes;
using SharedLibrary.Interface;
using SharedLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.ManagersTest
{
    [TestClass]
    public class UTGroupManager
    {
        private Mock<IDBGroups>? mockDBGroups;
        private GroupManager? groupManager;
        [TestInitialize]
        public void Setup()
        {
            mockDBGroups = new Mock<IDBGroups>();

            List<User> users = new List<User> { new User(5, "User", "User@Email.com") };
            mockDBGroups.Setup(repo => repo.GetUsersInGroup(4)).Returns(users);            
            List<User> users2 = new List<User> { new User(6, "User2", "User2@Email.com"), new User(4, "User", "User@Email.com") };
            mockDBGroups.Setup(repo => repo.GetUsersInGroup(2)).Returns(users2);

            List<Groups> groups = new List<Groups> { new Groups(1, "Group1"), new Groups(2, "Group2"), new Groups(3, "Group3"), new Groups(4, "Group4") };
            mockDBGroups.Setup(repo => repo.GetAllGroups()).Returns(groups);

            groupManager = new GroupManager(mockDBGroups.Object);
        }

        [TestMethod]
        public void TestGetUsersInGroup4()
        {
            List<User> expected = new List<User> { new User(5, "User", "User@Email.com") };
            List<User> actual = groupManager!.GetUsersInGroup(4);

            CollectionAssert.AreEqual(expected[0].GetInfo(), actual[0].GetInfo());
        }
        
        [TestMethod]
        public void TestGetUsersInGroup2()
        {
            List<User> expected = new List<User> { new User(6, "User2", "User2@Email.com"), new User(4, "User", "User@Email.com") };
            List<User> actual = groupManager!.GetUsersInGroup(2);

            CollectionAssert.AreEqual(expected[0].GetInfo(), actual[0].GetInfo());
            CollectionAssert.AreEqual(expected[1].GetInfo(), actual[1].GetInfo());
        }

        [TestMethod]
        public void GetAllGroups() 
        {
            List<Groups> expected = new List<Groups> { new Groups(1, "Group1"), new Groups(2, "Group2"), new Groups(3, "Group3"), new Groups(4, "Group4") };
            List<Groups> actual = groupManager!.GetAllGroups();
            
            for(int i = 0; i < expected.Count; i++)
            {
                CollectionAssert.AreEqual(expected[i].GetInfo(), actual[i].GetInfo());
            }
        }
    }
}
