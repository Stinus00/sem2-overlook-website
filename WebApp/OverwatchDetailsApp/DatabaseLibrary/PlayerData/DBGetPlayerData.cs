using DatabaseInsertLibrary;
using PlayerDataLibrary.Hero_Data;
using RanksLibrary.Heroes;
using SharedLibrary.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DatabaseInsertLibrary.PlayerData
{
    public class DBGetPlayerData : IDBGetPlayerData
    {
        string con = DBString.connString;
        public List<HeroStat> GetHeroDataPlayer(string battleTag)
        {
            HeroStat matchingHero;
            List<HeroStat> heroes = new List<HeroStat>();
            using (SqlConnection myConnection = new SqlConnection(con))
            {
                myConnection.Open();
                string oString = $"SELECT" +
                    $"[heroName]" +
                    $",[heroGamesPlayed]" +
                    $",[heroWins]" +
                    $",[heroTimePlayed]" +
                    $"FROM [dbi530385].[dbo].[HeroData]" +
                    $"WHERE [battleTag] = @battleTag";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                oCmd.Parameters.Add("@battleTag", SqlDbType.VarChar).Value = battleTag;
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        matchingHero = new HeroStat(
                            oReader["heroName"].ToString()!,
                            Convert.ToInt32(oReader["heroGamesPlayed"]),
                            Convert.ToInt32(oReader["heroWins"]),
                            Convert.ToInt32(oReader["heroTimePlayed"]));
                        heroes.Add(matchingHero);
                    }
                    myConnection.Close();
                }
            }
            return heroes;
        }

        public int GetMaxTimePlayed()
        {
            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = $"SELECT SUM(heroTimePlayed) AS TimePlayedTotal " +
                                    "FROM dbo.HeroData";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        return Convert.ToInt32(oReader["TimePlayedTotal"]);
                    }
                    myConnection.Close();
                }
            }
            return 0;
        }

        public bool GetPlayerDataBattletag(string battleTag) 
        {

            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = $"SELECT" +
                    $"[battleTag] " +
                    $"FROM [dbi530385].[dbo].[HeroData]" +
                    $"WHERE [battleTag] = @battleTag";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                oCmd.Parameters.Add("@battleTag", SqlDbType.VarChar).Value = battleTag;
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        return true;
                    }
                    myConnection.Close();
                }
            }
            return false;
        }
        public DateTime GetPlayerDateChanged(string battleTag)
        {
            DateTime date = DateTime.Now;

            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = $"SELECT" +
                    $"[DateChanged] " +
                    $"FROM [dbi530385].[dbo].[HeroData]" +
                    $"WHERE [battleTag] = @battleTag";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                oCmd.Parameters.Add("@battleTag", SqlDbType.VarChar).Value = battleTag;
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        return Convert.ToDateTime(oReader["DateChanged"]);
                    }
                    myConnection.Close();
                }
            }
            return date;
        }

        public int GetTimePlayed(string name)
        {
            name = name.Replace('-', '_');

            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = $"SELECT SUM(heroTimePlayed) AS TimePlayedHero " +
                                    "FROM dbo.HeroData " +
                                    "WHERE heroName = @name";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                oCmd.Parameters.Add("@name", SqlDbType.VarChar).Value = name;
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        return Convert.ToInt32(oReader["TimePlayedHero"]);
                    }
                    myConnection.Close();
                }
            }
            return 0;
        }

        public Dictionary<string, int> GetPlayerTimePlayed()
        {
            Dictionary<string, int> dic = new Dictionary<string, int>();
            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = $"SELECT [battleTag]," +
                                    "SUM(heroTimePlayed) AS timePlayedTotal " +
                                    "FROM[dbi530385].[dbo].[HeroData] " +
                                    "GROUP BY battleTag";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        dic.Add(oReader["battleTag"].ToString()!, Convert.ToInt32(oReader["timePlayedTotal"]));
                    }
                    myConnection.Close();
                }
            }
            return dic;
        }

        public Dictionary<string, double> GetWinrate()
        {
            Dictionary<string, double> winrates = new Dictionary<string, double>();

            using (SqlConnection myConnection = new SqlConnection(con))
            {
                string oString = $"SELECT heroName, " +
                    $"SUM(heroWins) AS sumHeroWins, " +
                    $"SUM(heroGamesPlayed) AS sumHeroGamesPlayed " +
                    $"FROM[dbi530385].[dbo].[HeroData] " +
                    $"GROUP BY heroName";
                SqlCommand oCmd = new SqlCommand(oString, myConnection);
                myConnection.Open();
                using (SqlDataReader oReader = oCmd.ExecuteReader())
                {
                    while (oReader.Read())
                    {
                        double heroWins = Convert.ToDouble(oReader["sumHeroWins"]);
                        double heroGamesPlayed = Convert.ToDouble(oReader["sumHeroGamesPlayed"]);

                        double winrate = heroWins / heroGamesPlayed * 100;

                        winrates.Add(oReader["heroName"].ToString()!, winrate);
                    }
                    myConnection.Close();
                }
            }
            return winrates;
        }
    }
}
