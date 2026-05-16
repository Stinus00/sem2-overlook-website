using ManagersLibrary;
using Moq;
using RanksLibrary.Heroes;
using SharedLibrary.Interface;
using SharedLibrary.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Xml.Linq;

namespace UnitTests.ManagersTest
{
    [TestClass]
    public class UTHeroManager
    {
        private Mock<IDBGetAllHeroes>? mockGetAllHeroes;
        private Mock<IDBInsertHeroInfo>? mockInsertHero;
        private HeroManager? heroManager;
        [TestInitialize]
        public void Setup()
        {
            mockGetAllHeroes = new Mock<IDBGetAllHeroes>();
            mockInsertHero = new Mock<IDBInsertHeroInfo>();

            List<HeroDetails> heroes = new List<HeroDetails> { new HeroDetails("ana", "Ana", "This is ana", "randomLink", "support", "here", "06/06/2024") };
            mockGetAllHeroes.Setup(repo => repo.GetAllHeroes()).Returns(heroes);

            HeroDetails hero = new HeroDetails("ana", "Ana", "This is ana", "randomLink", "support", "here", "06/06/2024");
            mockGetAllHeroes.Setup(repo => repo.GetHero("test")).Returns(hero);

            HeroDetails hero2 = new HeroDetails("bap", "Bap", "This is bap", "randomLink2", "dps", "there", "08/06/2024");
            mockGetAllHeroes.Setup(repo => repo.GetHero("test2")).Returns(hero2);

            DateTime heroDateChanged = Convert.ToDateTime("06/06/2024");
            mockGetAllHeroes.Setup(repo => repo.GetDateChanged()).Returns(heroDateChanged);

            heroManager = new HeroManager(mockInsertHero.Object, mockGetAllHeroes.Object);
        }

        [TestMethod]
        public void TestGetAllHeroes()
        {
            string key = "ana";
            string name = "Ana";
            string desc = "This is ana";
            string link = "randomLink";
            string role = "support";
            string location = "here";
            string date = "06/06/2024";

            List<HeroDetails> expected = new List<HeroDetails> { new HeroDetails(key, name, desc, link, role, location, date) };

            List<HeroDetails> actual = heroManager!.GetAllHeroes();

            Assert.AreEqual(expected[0].name, actual[0].name, "Heromanager doesn't return the same HeroDetailsList");
            Assert.AreEqual(expected[0].portrait, actual[0].portrait, "Heromanager doesn't return the same HeroDetailsList");
            Assert.AreEqual(expected[0].Key, actual[0].Key, "Heromanager doesn't return the same HeroDetailsList");
            Assert.AreEqual(expected[0].description, actual[0].description, "Heromanager doesn't return the same HeroDetailsList");
            Assert.AreEqual(expected[0].role, actual[0].role, "Heromanager doesn't return the same HeroDetailsList");
            Assert.AreEqual(expected[0].location, actual[0].location, "Heromanager doesn't return the same HeroDetailsList");
            Assert.AreEqual(expected[0].DateChanged, actual[0].DateChanged, "Heromanager doesn't return the same HeroDetailsList");
        }
        [TestMethod]
        public void CollectionAssertTest()
        {
            string key = "ana";
            string name = "Ana";
            string desc = "This is ana";
            string link = "randomLink";
            string role = "support";
            string location = "here";
            string date = "06/06/2024";

            List<HeroDetails> expected = new List<HeroDetails> { new HeroDetails(key, name, desc, link, role, location, date) };

            List<HeroDetails> actual = heroManager!.GetAllHeroes();
            CollectionAssert.AreEquivalent(expected[0].GetInfo(), actual[0].GetInfo());
        }

        [TestMethod]
        public void TestGetHeroAna()
        {
            string key = "ana";
            string name = "Ana";
            string desc = "This is ana";
            string link = "randomLink";
            string role = "support";
            string location = "here";
            string date = "06/06/2024";

            HeroDetails expected = new HeroDetails(key, name, desc, link, role, location, date);

            HeroDetails actual = heroManager!.GetHero("test");

            Assert.AreEqual(expected.name, actual.name, "Heromanager doesn't return the same HeroDetailsAna");
            Assert.AreEqual(expected.description, actual.description, "Heromanager doesn't return the same HeroDetailsAna");
            Assert.AreEqual(expected.portrait, actual.portrait, "Heromanager doesn't return the same HeroDetailsAna");
            Assert.AreEqual(expected.role, actual.role, "Heromanager doesn't return the same HeroDetailsAna");
            Assert.AreEqual(expected.location, actual.location, "Heromanager doesn't return the same HeroDetailsAna");
            Assert.AreEqual(expected.DateChanged, actual.DateChanged, "Heromanager doesn't return the same HeroDetailsAna");
            Assert.AreEqual(expected.Key, actual.Key, "Heromanager doesn't return the same HeroDetailsAna");
        }

        [TestMethod]
        public void TestGetHeroBap()
        {
            string key = "bap";
            string name = "Bap";
            string desc = "This is bap";
            string link = "randomLink2";
            string role = "dps";
            string location = "there";
            string date = "08/06/2024";

            HeroDetails expected = new HeroDetails(key, name, desc, link, role, location, date);

            HeroDetails actual = heroManager!.GetHero("test2");

            Assert.AreEqual(expected.name, actual.name, "Heromanager doesn't return the same HeroDetailsBap");
            Assert.AreEqual(expected.description, actual.description, "Heromanager doesn't return the same HeroDetailsBap");
            Assert.AreEqual(expected.portrait, actual.portrait, "Heromanager doesn't return the same HeroDetailsBap");
            Assert.AreEqual(expected.role, actual.role, "Heromanager doesn't return the same HeroDetailsBap");
            Assert.AreEqual(expected.location, actual.location, "Heromanager doesn't return the same HeroDetailsBap");
            Assert.AreEqual(expected.DateChanged, actual.DateChanged, "Heromanager doesn't return the same HeroDetailsBap");
            Assert.AreEqual(expected.Key, actual.Key, "Heromanager doesn't return the same HeroDetailsBap");
        }

        [TestMethod]
        public void TestGetHeroBapWrong()
        {
            string key = "bap";
            string name = "Bap";
            string desc = "This is bap";
            string link = "randomLink2";
            string role = "dps";
            string location = "there";
            string date = "08/06/2024";

            HeroDetails expected = new HeroDetails(key, name, desc, link, role, location, date);

            expected.name = "ana";
            expected.role = "support";

            HeroDetails actual = heroManager!.GetHero("test2");

            Assert.AreNotEqual(expected.name, actual.name, "Heromanager returns the same HeroDetailsBap");
            Assert.AreEqual(expected.description, actual.description, "Heromanager doesn't return the same HeroDetailsBap");
            Assert.AreEqual(expected.portrait, actual.portrait, "Heromanager doesn't return the same HeroDetailsBap");
            Assert.AreNotEqual(expected.role, actual.role, "Heromanager return the same HeroDetailsBap");
            Assert.AreEqual(expected.location, actual.location, "Heromanager doesn't return the same HeroDetailsBap");
            Assert.AreEqual(expected.DateChanged, actual.DateChanged, "Heromanager doesn't return the same HeroDetailsBap");
            Assert.AreEqual(expected.Key, actual.Key, "Heromanager doesn't return the same HeroDetailsBap");
        }

        [TestMethod]
        public void TestGetDateChanged()
        {
            bool expected = true;

            bool actual = heroManager!.GetDateChanged(-1);

            Assert.AreEqual(expected, actual, "Heromanager doesn't return the same DateTime");
        }
    }
}