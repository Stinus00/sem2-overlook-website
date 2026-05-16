using ManagersLibrary;
using Moq;
using PlayerDataLibrary.Hero_Data;
using RanksLibrary.Heroes;
using SharedLibrary.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace UnitTests.ManagersTest
{
    [TestClass]
    public class UTPlayerManager
    {
        private Mock<IDBGetPlayerData>? mockGetAllPlayers;
        private Mock<IDBInsertPlayerData>? mockInsertPlayer;
        private PlayerManager? playerManager;
        [TestInitialize]
        public void Setup()
        {
            mockGetAllPlayers = new Mock<IDBGetPlayerData>();
            mockInsertPlayer = new Mock<IDBInsertPlayerData>();

            Dictionary<string, double> WinRate = new Dictionary<string, double> { { "Ana", 5 },{"Bap", 20 },{"Cassidy", 60 },{"Ashe", 50 },{"Mauga", 100 } };
            mockGetAllPlayers.Setup(repo => repo.GetWinrate()).Returns(WinRate);

            mockGetAllPlayers.Setup(repo => repo.GetMaxTimePlayed()).Returns(80);

            Dictionary<string, int> TimePlayed = new Dictionary<string, int> { { "Stin", 50000 }, { "Test", 2000 }, { "Orange", 600 } };
            mockGetAllPlayers.Setup(repo => repo.GetPlayerTimePlayed()).Returns(TimePlayed);

            List<HeroStat> heroStats = new List<HeroStat> { new HeroStat("AAA", 5, 4, 3), new HeroStat("BBB", 7, 8, 9) };
            mockGetAllPlayers.Setup(repo => repo.GetHeroDataPlayer("Orange")).Returns(heroStats);

            List<HeroStat> heroStats2 = new List<HeroStat> { new HeroStat("ZZZ", 3, 4, 5), new HeroStat("YYY", 9, 8, 7) };
            mockGetAllPlayers.Setup(repo => repo.GetHeroDataPlayer("Apple")).Returns(heroStats2);

            mockGetAllPlayers.Setup(repo => repo.GetTimePlayed("ana")).Returns(437);
            mockGetAllPlayers.Setup(repo => repo.GetTimePlayed("bap")).Returns(403);
            mockGetAllPlayers.Setup(repo => repo.GetTimePlayed("lucio")).Returns(667);

            mockGetAllPlayers.Setup(repo => repo.GetPlayerDateChanged("Stin#1234")).Returns(DateTime.Today);

            mockGetAllPlayers.Setup(repo => repo.GetPlayerDataBattletag("Stin#1234")).Returns(true);

            playerManager = new PlayerManager(mockInsertPlayer.Object, mockGetAllPlayers.Object);
        }

        [TestMethod]
        public void TestWinrateAlgorithm()
        {
            Dictionary<string, double> expected = new Dictionary<string, double> { { "Ana", 5 }, { "Bap", 20 }, { "Cassidy", 60 }, { "Ashe", 50 }, { "Mauga", 100 } };

            Dictionary<string, double> actual = playerManager!.GetWinrate();

            CollectionAssert.AreEqual(expected, actual, "Winrate Dictionary =/= Expected winrate dictionary");
        }

        [TestMethod]
        public void TestMaxPlayTime()
        {
            int expected = 80;
            int actual = playerManager!.GetMaxTimePlayed();

            Assert.AreEqual(expected, actual, "Max Playtime Actual isn't the same as Max Playtime Expected");
        }

        [TestMethod]
        public void TestGetPlayerTimePlayed()
        {
            Dictionary<string, int> expected = new Dictionary<string, int> { { "Stin", 50000 }, { "Test", 2000 }, { "Orange", 600 } };

            Dictionary<string, int> actual = playerManager!.GetPlayerMaxTime();

            CollectionAssert.AreEqual(expected, actual, "Expected value isn't the same as Actual value");
        }

        [TestMethod]
        public void TestGetHeroDataPlayer()
        {
            List<HeroStat> expected = new List<HeroStat> { new HeroStat("AAA", 5, 4, 3), new HeroStat("BBB", 7, 8, 9) };
            
            List<HeroStat> actual = playerManager!.GetPlayerData("Orange");

            CollectionAssert.AreEqual(expected[0].GetInfoTest(), actual[0].GetInfoTest(), "The lists don't have the same data in them");
            CollectionAssert.AreEqual(expected[1].GetInfoTest(), actual[1].GetInfoTest(), "The lists don't have the same data in them");
        }

        [TestMethod]
        public void TestGetHeroDataPlayer2WrongOrder()
        {
            List<HeroStat> expected = new List<HeroStat> { new HeroStat("YYY", 9, 8, 7), new HeroStat("ZZZ", 3, 4, 5) };

            List<HeroStat> actual = playerManager!.GetPlayerData("Apple");

            CollectionAssert.AreNotEqual(expected[0].GetInfoTest(), actual[0].GetInfoTest(), "The lists don't have the same data in them");
            CollectionAssert.AreNotEqual(expected[1].GetInfoTest(), actual[1].GetInfoTest(), "The lists don't have the same data in them");
        }
        
        [TestMethod]
        public void TestGetHeroDataPlayer2()
        {
            List<HeroStat> expected = new List<HeroStat> { new HeroStat("ZZZ", 3, 4, 5), new HeroStat("YYY", 9, 8, 7) };

            List<HeroStat> actual = playerManager!.GetPlayerData("Apple");

            CollectionAssert.AreEqual(expected[0].GetInfoTest(), actual[0].GetInfoTest(), "The lists don't have the same data in them");
            CollectionAssert.AreEqual(expected[1].GetInfoTest(), actual[1].GetInfoTest(), "The lists don't have the same data in them");
        }

        [TestMethod]
        public void GetSortedListWinrate()
        {
            List<string[]> expected = new List<string[]> { new string[2] { "Mauga", "100" }, new string[2] { "Cassidy", "60" }, new string[2] { "Ashe", "50" }, new string[2] { "Bap", "20" }, new string[2] { "Ana", "5" } };
            List<string[]> actual = playerManager!.OrderByWinrate();

            for(int i = 0; i < 5; i++)
            {
                CollectionAssert.AreEqual(expected[i], actual[i]);
            }
        }

        [TestMethod]
        public void GetSortedListTimePlayer()
        {
            List<string[]> expected = new List<string[]> { new string[2] { "lucio", "667" }, new string[2] { "ana", "437" }, new string[2] { "bap", "403" }, };
            List<string[]> actual = playerManager!.OrderByPlayTime(GetHeroList());
            
            for (int i = 0; i < 3; i++)
            {
                CollectionAssert.AreEqual(expected[i], actual[i]);
            }
        }

        private List<HeroDetails> GetHeroList()
        {
            return new List<HeroDetails> { new HeroDetails("ana", "ana", "this is Ana", "portrait", "supp", "location2", "11/12/2023"), new HeroDetails("lucio", "lucio", "this is Lucio", "portrait", "supp", "location2", "11/12/2023"), new HeroDetails("bap", "bap", "this is Bap", "portrait", "supp", "location2", "11/12/2023") };
        }

        [TestMethod]
        public void TestGetDateChangedPlayer()
        {
            string battleTag = "Stin#1234";
            DateTime expected = DateTime.Today;
            DateTime actual =  playerManager!.GetDateChangedPlayer(battleTag);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void TestCheckBattleTag()
        {
            bool expected = true;
            bool actual = playerManager!.CheckBattleTag("Stin#1234");

            Assert.AreEqual(expected, actual);
        }
    }
}
