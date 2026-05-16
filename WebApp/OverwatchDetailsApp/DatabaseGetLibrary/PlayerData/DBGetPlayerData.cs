using DatabaseInsertLibrary;
using PlayerDataLibrary.Hero_Data;
using RanksLibrary.Heroes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DatabaseGetLibrary.PlayerData
{
    public class DBGetPlayerData
    {
        public List<HeroStat> GetHeroDataPlayer(string battleTag)
        {
            string con = DBString.connString;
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
                            oReader["heroName"].ToString(),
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
            string con = DBString.connString;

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
            string con = DBString.connString;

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
            string con = DBString.connString;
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
            string con = DBString.connString;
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
    }
}
